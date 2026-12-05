using ExpressionBesoin.Domain.Fiches;

namespace ExpressionBesoin.Domain.Tests.Fiches;

/// <summary>
/// Données d'essai du chantier U : copie de <c>specifications/triage/checklist-U.json</c> (égalité au fichier versionné
/// contrôlée par la réplique de l'assistant, <c>verification\replique_u2.py</c>), combinaisons des faits dans l'ordre de
/// la réplique (impact inconnu, personne, service, tous ; puis bloque, contournement, sécurité : inconnu, oui, non).
/// </summary>
internal static class EssaisIncident
{
    public const string ChecklistUJson = """
        {
          "description": "copie d'essai",
          "faits": [
            {
              "code": "impact",
              "libelle": "Personnes touchées",
              "question": "Qui est touché par l'incident : vous seul, votre service, ou plusieurs services ?",
              "valeurs": ["personne", "service", "tous"]
            },
            {
              "code": "bloque",
              "libelle": "Travail bloqué",
              "question": "L'incident vous empêche-t-il, vous ou vos collègues, de faire votre travail ?",
              "valeurs": ["oui", "non"]
            },
            {
              "code": "contournement",
              "libelle": "Solution de remplacement",
              "question": "Avez-vous un autre moyen de faire ce travail en attendant la réparation ?",
              "valeurs": ["oui", "non"]
            },
            {
              "code": "securite",
              "libelle": "Sécurité",
              "question": "Soupçonnez-vous une attaque, un piratage, une fraude ou un virus ?",
              "valeurs": ["oui", "non"]
            }
          ]
        }
        """;

    public static ChecklistIncident ChecklistU { get; } = Essais.Valeur(ChecklistIncident.Lire(ChecklistUJson));

    private static readonly Impact?[] Impacts = [null, Impact.Personne, Impact.Service, Impact.Tous];

    private static readonly bool?[] OuiNon = [null, true, false];

    /// <summary>Les 27 combinaisons bloque × contournement × sécurité, impact inconnu.</summary>
    public static IEnumerable<Faits> CombinaisonsUrgence()
    {
        foreach (var bloque in OuiNon)
        {
            foreach (var contournement in OuiNon)
            {
                foreach (var securite in OuiNon)
                {
                    yield return new Faits(null, bloque, contournement, securite);
                }
            }
        }
    }

    /// <summary>Les 108 combinaisons des quatre faits.</summary>
    public static IEnumerable<Faits> Combinaisons()
    {
        foreach (var impact in Impacts)
        {
            foreach (var urgence in CombinaisonsUrgence())
            {
                yield return urgence with { Impact = impact };
            }
        }
    }

    /// <summary>Brouillon d'incident aux faits donnés.</summary>
    public static FicheBesoin Incident(Faits faits, FaitsDemandes demandes = FaitsDemandes.Aucun) =>
        Essais.Brouillon() with { Qualification = new Qualification(faits, demandes) };
}
