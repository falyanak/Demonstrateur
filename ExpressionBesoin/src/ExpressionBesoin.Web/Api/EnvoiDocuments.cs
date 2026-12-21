using ExpressionBesoin.Application.Documents;
using ExpressionBesoin.Domain;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Primitives;
using Microsoft.Net.Http.Headers;

namespace ExpressionBesoin.Web.Api;

/// <summary>
/// Lecture d'un envoi de documents (<c>POST api/fiches/{id}/documents</c>, lot PJ2, DEB-Q397, DEB-Q398) : coquille mince,
/// sans paquet. Requête annoncée au-delà de <see cref="LimitesDocuments.OctetsMaxEnvoi"/> → refus avant toute lecture ;
/// sinon corps lu jusqu'à un octet au-delà du plafond (envoi sans taille annoncée compris), puis forme multipart analysée
/// en mémoire par <see cref="MultipartReader"/> (<see cref="Analyser"/>). Les sections de fichier sont rendues dans l'ordre
/// reçu, nom donné par le navigateur compris (non fiable : <see cref="DecisionsDocuments.NomAffiche"/> le juge) ; les
/// champs ordinaires sont ignorés. Aucune liaison de formulaire : la route n'attend pas de jeton anti-falsification.
/// </summary>
public static class EnvoiDocuments
{
    /// <summary>Type de contenu attendu (insensible à la casse, RFC 7578).</summary>
    public const string TypeMultipart = "multipart/form-data";

    public static async Task<Resultat<IReadOnlyList<FichierRecu>>> Lire(HttpRequest requete, LimitesDocuments limites, CancellationToken annulation)
    {
        if (requete.ContentLength is { } annonces && annonces > limites.OctetsMaxEnvoi)
        {
            return DecisionsDocuments.EnvoiTropLourd(annonces, limites);
        }

        var corps = await PointsFiches.LireCorps(requete.Body, requete.ContentLength, checked((int)(limites.OctetsMaxEnvoi + 1)), annulation);
        if (corps.Length > limites.OctetsMaxEnvoi)
        {
            return DecisionsDocuments.EnvoiTropLourd(null, limites);
        }

        return await Analyser(requete.ContentType, corps, annulation);
    }

    /// <summary>
    /// Fichiers d'un corps multipart déjà lu : type <see cref="TypeMultipart"/> avec délimiteur exigé ; section de fichier
    /// (<c>Content-Disposition: form-data</c> avec <c>filename</c> ou <c>filename*</c>, ce dernier préféré) → un
    /// <see cref="FichierRecu"/> ; autre section ignorée ; forme mal formée (fin manquante, en-têtes au-delà des limites du
    /// lecteur) → <see cref="DecisionsDocuments.EnvoiInvalide"/>.
    /// </summary>
    internal static async Task<Resultat<IReadOnlyList<FichierRecu>>> Analyser(string? typeContenu, byte[] corps, CancellationToken annulation)
    {
        if (!MediaTypeHeaderValue.TryParse(typeContenu, out var type)
            || !type.MediaType.Equals(TypeMultipart, StringComparison.OrdinalIgnoreCase))
        {
            return DecisionsDocuments.EnvoiInvalide($"type {TypeMultipart} attendu");
        }

        var delimiteur = HeaderUtilities.RemoveQuotes(type.Boundary);
        if (StringSegment.IsNullOrEmpty(delimiteur))
        {
            return DecisionsDocuments.EnvoiInvalide("délimiteur multipart absent");
        }

        var fichiers = new List<FichierRecu>();
        try
        {
            var lecteur = new MultipartReader(delimiteur.Value!, new MemoryStream(corps, writable: false));
            while (await lecteur.ReadNextSectionAsync(annulation) is { } section)
            {
                if (!ContentDispositionHeaderValue.TryParse(section.ContentDisposition, out var disposition) || !disposition.IsFileDisposition())
                {
                    continue;
                }

                using var tampon = new MemoryStream();
                await section.Body.CopyToAsync(tampon, annulation);
                fichiers.Add(new FichierRecu(NomDe(disposition), tampon.ToArray()));
            }
        }
        catch (Exception exception) when (exception is IOException or InvalidDataException)
        {
            return DecisionsDocuments.EnvoiInvalide("forme multipart mal formée");
        }

        return Resultat.Succes<IReadOnlyList<FichierRecu>>(fichiers);
    }

    /// <summary>Nom donné par le navigateur : <c>filename*</c> (RFC 5987, déjà décodé) s'il est présent, sinon <c>filename</c> sans guillemets.</summary>
    internal static string? NomDe(ContentDispositionHeaderValue disposition) =>
        StringSegment.IsNullOrEmpty(disposition.FileNameStar)
            ? HeaderUtilities.RemoveQuotes(disposition.FileName).Value
            : disposition.FileNameStar.Value;
}
