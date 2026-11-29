using ExpressionBesoin.Domain.Fiches;

namespace ExpressionBesoin.Domain.Tests.Fiches;

/// <summary>Données d'essai du triage (chantier T) : grille mesurée par T1 (copie des catégories de <c>specifications/triage/grille-T1.json</c>).</summary>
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

    /// <summary>Brouillon classé (net par défaut).</summary>
    public static FicheBesoin Classee(Categorie categorie, bool nette = true) =>
        Essais.Brouillon() with { Classement = new Classement(categorie, nette) };
}
