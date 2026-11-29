using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain.Fiches;

namespace ExpressionBesoin.Application.Tests.Fiches;

/// <summary>
/// Données d'essai du triage (chantier T, lot T2) : grille mesurée par T1 (copie des catégories de
/// <c>specifications/triage/grille-T1.json</c>), réponses de classifieur, brouillon classé.
/// </summary>
internal static class EssaisTriage
{
    /// <summary>Catégories de la grille T1, dans l'ordre du fichier versionné.</summary>
    public const string GrilleT1Json = """
        {
          "description": "copie d'essai",
          "categories": {
            "assistancePoste": ["application", "intitule", "resume", "situationActuelle", "difficultes", "resultatRecherche", "utilisateursConcernes"],
            "reseauTelephonie": ["application", "intitule", "resume", "situationActuelle", "difficultes", "resultatRecherche", "utilisateursConcernes"],
            "comptesAcces": ["application", "intitule", "resume", "situationActuelle", "resultatRecherche", "utilisateursConcernes", "processusMetier"],
            "materiel": ["application", "intitule", "resume", "situationActuelle", "difficultes", "resultatRecherche", "utilisateursConcernes", "processusMetier"],
            "exploitation": ["application", "intitule", "resume", "situationActuelle", "difficultes", "resultatRecherche", "criteresReussite", "utilisateursConcernes"],
            "applications": ["application", "intitule", "resume", "situationActuelle", "difficultes", "resultatRecherche", "criteresReussite", "utilisateursConcernes", "processusMetier", "beneficesAttendus"],
            "developpement": ["application", "intitule", "resume", "situationActuelle", "difficultes", "resultatRecherche", "criteresReussite", "utilisateursConcernes", "processusMetier", "beneficesAttendus"]
          }
        }
        """;

    public static GrilleObligatoires GrilleT1 { get; } = Essais.Valeur(GrilleObligatoires.Lire(GrilleT1Json));

    public const string ClasseMateriel = """{ "categorie": "materiel", "perimetre": "oui", "justification": "« souris »" }""";

    public const string ClasseComptesAcces = """{ "categorie": "comptesAcces", "perimetre": "oui", "justification": "« mot de passe »" }""";

    public const string ClasseHorsPerimetre = """{ "categorie": "aucune", "perimetre": "non", "justification": "« trottinette »" }""";

    public const string ClasseIncertain = """{ "categorie": "reseauTelephonie", "perimetre": "incertain", "justification": "« visioconférence »" }""";

    public const string DemandeVisio = "Pouvez-vous installer la visioconférence dans la salle du conseil ?";

    /// <summary>Historique d'une fiche dont le premier message a reçu la question fixe (issue « incertain »).</summary>
    public static Echange[] QuestionPosee() =>
    [
        new(AuteurEchange.Agent, DemandeVisio, Essais.CreeeLe),
        new(AuteurEchange.IA, Triage.QuestionPerimetre, Essais.CreeeLe),
    ];

    /// <summary>Brouillon classé (net par défaut).</summary>
    public static FicheBesoin Classee(Categorie categorie, bool nette = true) =>
        Essais.Brouillon() with { Classement = new Classement(categorie, nette) };
}
