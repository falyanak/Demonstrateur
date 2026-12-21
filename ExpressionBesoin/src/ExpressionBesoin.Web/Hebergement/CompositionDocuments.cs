using System.Globalization;
using ExpressionBesoin.Application.Documents;
using ExpressionBesoin.Domain;

namespace ExpressionBesoin.Web.Hebergement;

/// <summary>
/// Limites des documents joints (lot PJ1b, DEB-Q378 ; sans PDF, DEB-Q390) : section <see cref="CleSection"/> d'<c>appsettings.json</c>,
/// surchargeable par environnement et par variable (<c>Documents__CaracteresMax</c>…). Lecture PURE et STRICTE
/// (<see cref="Lire"/>, comme DEB-Q251) : clé inconnue, clé absente, valeur non entière, nulle, négative ou hors des
/// entiers, plafond d'un format au-delà de celui de l'envoi → refus ; <see cref="Limites"/> arrête alors le démarrage.
/// </summary>
public static class CompositionDocuments
{
    public const string CleSection = "Documents";

    public const string OctetsMaxEnvoi = "OctetsMaxEnvoi";

    public const string CaracteresMax = "CaracteresMax";

    public const string FichiersMax = "FichiersMax";

    public const string OctetsMaxParFormat = "OctetsMaxParFormat";

    public const string Txt = "txt";

    public const string Md = "md";

    public const string Docx = "docx";

    private static readonly string[] Attendues =
    [
        OctetsMaxEnvoi, CaracteresMax, FichiersMax,
        $"{OctetsMaxParFormat}:{Txt}", $"{OctetsMaxParFormat}:{Md}", $"{OctetsMaxParFormat}:{Docx}",
    ];

    /// <summary>Limites de la configuration finale ; refus → exception, le site ne démarre pas.</summary>
    public static LimitesDocuments Limites(IConfiguration configuration) =>
        Lire(configuration.GetSection(CleSection).AsEnumerable(makePathsRelative: true)).Match(
            limites => limites,
            refus => throw new InvalidOperationException(refus.Message));

    /// <summary>
    /// Lecture PURE : <paramref name="cles"/> = paires (chemin relatif à <see cref="CleSection"/>, valeur), une valeur
    /// nulle étant un nœud intermédiaire ou une clé absente. Casse des clés ignorée ; valeurs en chiffres seuls (espaces de
    /// bord retirées), strictement positives ; les nombres de caractères et de fichiers tiennent dans un entier 32 bits.
    /// </summary>
    public static Resultat<LimitesDocuments> Lire(IEnumerable<KeyValuePair<string, string?>> cles)
    {
        var lues = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
        foreach (var (cle, valeur) in cles)
        {
            if (valeur is null)
            {
                continue;
            }

            if (!Attendues.Contains(cle, StringComparer.OrdinalIgnoreCase))
            {
                return Refuser("documents.cleInconnue", cle, $"clé inconnue ; clés attendues : {string.Join(", ", Attendues)}.");
            }

            var texte = valeur.Trim();
            if (texte.Length == 0 || !texte.All(char.IsAsciiDigit)
                || !long.TryParse(texte, NumberStyles.None, CultureInfo.InvariantCulture, out var nombre) || nombre <= 0)
            {
                return Refuser("documents.valeurInvalide", cle, $"entier strictement positif attendu (reçu « {valeur} »).");
            }

            lues[cle] = nombre;
        }

        foreach (var attendue in Attendues)
        {
            if (!lues.ContainsKey(attendue))
            {
                return Refuser("documents.cleAbsente", attendue, "clé obligatoire absente (voir appsettings.json, DEB-Q378).");
            }
        }

        foreach (var entiere in new[] { CaracteresMax, FichiersMax })
        {
            if (lues[entiere] > int.MaxValue)
            {
                return Refuser("documents.valeurInvalide", entiere, $"entier de {int.MaxValue.ToString(CultureInfo.InvariantCulture)} au plus attendu.");
            }
        }

        var envoi = lues[OctetsMaxEnvoi];
        foreach (var format in new[] { Txt, Md, Docx })
        {
            var cle = $"{OctetsMaxParFormat}:{format}";
            if (lues[cle] > envoi)
            {
                return Refuser("documents.incoherent", cle, $"plafond d'un fichier au-delà de {OctetsMaxEnvoi} : aucun fichier de ce format ne passerait.");
            }
        }

        return Resultat.Succes(new LimitesDocuments(
            envoi,
            (int)lues[CaracteresMax],
            (int)lues[FichiersMax],
            lues[$"{OctetsMaxParFormat}:{Txt}"],
            lues[$"{OctetsMaxParFormat}:{Md}"],
            lues[$"{OctetsMaxParFormat}:{Docx}"]));
    }

    private static Resultat<LimitesDocuments> Refuser(string code, string cle, string attente) =>
        Resultat<LimitesDocuments>.Echec(new Refus(code, $"Configuration {CleSection}:{cle} : {attente}"));
}
