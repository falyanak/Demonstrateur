using ExpressionBesoin.Domain;
using ExpressionBesoin.Infrastructure.Reseau;
using Microsoft.AspNetCore.HostFiltering;

namespace ExpressionBesoin.Web.Hebergement;

/// <summary>Noms d'hôte sous lesquels le site accepte d'être demandé, lus une fois au démarrage (lot AC3b).</summary>
public sealed record HotesAdmis(ListeImmuable<string> Noms);

/// <summary>
/// Hôtes admis (lot AC3b, DEB-A36, DEB-Q440, DEB-Q444) : clé <see cref="Cle"/> d'ASP.NET Core, <c>localhost</c> dans
/// <c>appsettings.json</c> ; sur un serveur, son nom vient du fichier des secrets (<see cref="FichierSecrets"/>), jamais d'un
/// fichier versionné. ASP.NET Core lit une valeur absente ou vide comme « tous les hôtes », sans rien dire : la lecture est
/// donc PURE et STRICTE (<see cref="Lire"/>), et un refus arrête le démarrage. Un hôte étranger reçoit 400 du filtre
/// d'ASP.NET Core, placé avant toute l'application, <c>api/sante</c> comprise : la livraison sonde le site par un nom admis.
/// </summary>
public static class CompositionHotes
{
    public const string Cle = "AllowedHosts";

    /// <summary>Adresse que le filtre d'ASP.NET Core lit comme « tous les hôtes », bien que sa forme soit celle d'un nom.</summary>
    private const string ToutesAdresses = "0.0.0.0";

    /// <summary>
    /// Hôtes de la configuration finale, donnés au filtre d'ASP.NET Core ; sa propre lecture de la clé ne sert que si la liste
    /// est vide, ce que <see cref="Lire"/> exclut.
    /// </summary>
    public static IServiceCollection AjouterHotes(this IServiceCollection services)
    {
        services.AddSingleton(fournisseur => Hotes(fournisseur.GetRequiredService<IConfiguration>()));
        services.AddOptions<HostFilteringOptions>()
            .Configure<HotesAdmis>((options, admis) => options.AllowedHosts = [.. admis.Noms]);
        return services;
    }

    /// <summary>Hôtes de la configuration finale ; refus → exception, le site ne démarre pas.</summary>
    public static HotesAdmis Hotes(IConfiguration configuration)
    {
        var section = configuration.GetSection(Cle);
        return Lire(section.Value, section.GetChildren().Any()).Match(
            admis => admis,
            refus => throw new InvalidOperationException(refus.Message));
    }

    /// <summary>
    /// Lecture PURE : noms séparés par « ; », espaces de bord retirés, minuscules ; un nom suit la grammaire de
    /// <see cref="Contournement.Normaliser"/> (nom exact, ou <c>*.zone.fr</c>), donc ni port, ni schéma, ni <c>*</c>.
    /// <paramref name="liste"/> : la clé porte des éléments numérotés (tableau JSON), que le filtre ignorerait. Un refus ne
    /// cite jamais la valeur : le nom d'un serveur ne va pas dans un journal.
    /// </summary>
    public static Resultat<HotesAdmis> Lire(string? valeur, bool liste)
    {
        if (liste)
        {
            return Refuser("hotes.liste", "texte attendu, noms séparés par « ; », et non un tableau.");
        }

        var lus = (valeur ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (lus.Length == 0)
        {
            return Refuser("hotes.absents", "au moins un nom d'hôte attendu (vide, tous les hôtes seraient admis).");
        }

        var noms = new List<string>(lus.Length);
        foreach (var lu in lus)
        {
            if (Contournement.Normaliser(lu) is not { } nom || nom == ToutesAdresses)
            {
                return Refuser("hotes.nomInvalide", $"nom {noms.Count + 1} invalide (valeur non citée) : nom d'hôte sans schéma ni port attendu, jamais « * » seul.");
            }

            noms.Add(nom);
        }

        return Resultat.Succes(new HotesAdmis(ListeImmuable<string>.De(noms)));
    }

    private static Resultat<HotesAdmis> Refuser(string code, string attente) =>
        Resultat<HotesAdmis>.Echec(new Refus(code, $"Configuration {Cle} : {attente} Serveur : nom du site dans le fichier des secrets ({FichierSecrets.Cle}), DEB-Q440."));
}
