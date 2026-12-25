using System.Globalization;
using ExpressionBesoin.Application.Acces;
using ExpressionBesoin.Domain;

namespace ExpressionBesoin.Web.Hebergement;

/// <summary>
/// Limites de débit par personne (lot AC3, DEB-Q437) : section <see cref="CleSection"/> d'<c>appsettings.json</c>, plus
/// larges sur le poste (<c>appsettings.Localhost.json</c> : une passe de sondes y dépasserait celles des serveurs),
/// surchargeables par variable (<c>Debit__Tours__ParJour</c>…). Lecture PURE et STRICTE (<see cref="Lire"/>, comme
/// <see cref="CompositionDocuments"/>) : clé inconnue, absente, ou valeur qui n'est pas un entier strictement positif →
/// refus ; <see cref="Limites"/> arrête alors le démarrage : une limite mal écrite ne disparaît pas en silence.
/// </summary>
public static class CompositionDebit
{
    public const string CleSection = "Debit";

    public const string ToursParMinute = "Tours:ParMinute";

    public const string ToursParJour = "Tours:ParJour";

    public const string DicteesParMinute = "Dictees:ParMinute";

    private static readonly string[] Attendues = [ToursParMinute, ToursParJour, DicteesParMinute];

    /// <summary>Limites de la configuration finale ; refus → exception, le site ne démarre pas.</summary>
    public static LimitesDebit Limites(IConfiguration configuration) =>
        Lire(configuration.GetSection(CleSection).AsEnumerable(makePathsRelative: true)).Match(
            limites => limites,
            refus => throw new InvalidOperationException(refus.Message));

    /// <summary>
    /// Lecture PURE : <paramref name="cles"/> = paires (chemin relatif à <see cref="CleSection"/>, valeur), une valeur nulle
    /// étant un nœud intermédiaire. Casse des clés ignorée ; valeurs en chiffres seuls, espaces de bord retirées.
    /// </summary>
    public static Resultat<LimitesDebit> Lire(IEnumerable<KeyValuePair<string, string?>> cles)
    {
        var lues = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var (cle, valeur) in cles)
        {
            if (valeur is null)
            {
                continue;
            }

            if (!Attendues.Contains(cle, StringComparer.OrdinalIgnoreCase))
            {
                return Refuser("debit.cleInconnue", cle, $"clé inconnue ; clés attendues : {string.Join(", ", Attendues)}.");
            }

            if (!int.TryParse(valeur.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var nombre) || nombre == 0)
            {
                return Refuser("debit.valeurInvalide", cle, $"entier strictement positif attendu (reçu « {valeur} »).");
            }

            lues[cle] = nombre;
        }

        foreach (var attendue in Attendues)
        {
            if (!lues.ContainsKey(attendue))
            {
                return Refuser("debit.cleAbsente", attendue, "clé obligatoire absente (voir appsettings.json, DEB-Q437).");
            }
        }

        return Resultat.Succes(new LimitesDebit(
            ListeImmuable<FenetreDebit>.De([
                new FenetreDebit(DecisionsDebit.Minute, lues[ToursParMinute]),
                new FenetreDebit(DecisionsDebit.Jour, lues[ToursParJour]),
            ]),
            ListeImmuable<FenetreDebit>.De([new FenetreDebit(DecisionsDebit.Minute, lues[DicteesParMinute])])));
    }

    private static Resultat<LimitesDebit> Refuser(string code, string cle, string attente) =>
        Resultat<LimitesDebit>.Echec(new Refus(code, $"Configuration {CleSection}:{cle} : {attente}"));
}
