using System.Security.Cryptography;
using ExpressionBesoin.Domain.Fiches;
using ExpressionBesoin.Infrastructure.Fiches;

namespace ExpressionBesoin.Infrastructure.Tests.Fiches;

/// <summary>
/// Données du triage embarquées (lot T3, DEB-Q210). Les empreintes sont celles des fichiers MESURÉS par les sondes de T1,
/// relevées sur le poste le 29/11/2026 (<c>Get-FileHash</c> des copies des sondes et du dépôt, identiques) : un écart
/// signifie que les consignes ou la grille ont changé sans nouvelle mesure. Après une mesure conforme, relever
/// l'empreinte ici. Les octets sont ceux du fichier de travail du poste (fins de ligne CRLF de Windows).
/// </summary>
public sealed class RessourcesTriageTests
{
    private const string EmpreinteConsignes = "C609EBB47B391E9C9EA9923CC86F76692746477119E7A086C8CB119CE9317FD9";

    private const string EmpreinteGrille = "9ED8DA510FFE9699223F1D6D72088BE7C05793597F846E3A590661829F9F4693";

    [Fact]
    public void Consignes_embarquees_celles_de_la_mesure() =>
        Assert.Equal(EmpreinteConsignes, Convert.ToHexString(SHA256.HashData(RessourcesTriage.Octets(RessourcesTriage.NomConsignes))));

    [Fact]
    public void Grille_embarquee_celle_de_la_mesure() =>
        Assert.Equal(EmpreinteGrille, Convert.ToHexString(SHA256.HashData(RessourcesTriage.Octets(RessourcesTriage.NomGrille))));

    [Fact]
    public void Consignes_lues_en_texte_mot_pour_mot()
    {
        var consignes = RessourcesTriage.Texte(RessourcesTriage.NomConsignes);

        Assert.StartsWith("Tu tries les demandes que des agents de l'administration adressent au service informatique.", consignes);
        Assert.Contains("« incertain »", consignes);
        Assert.Equal(3631, RessourcesTriage.Octets(RessourcesTriage.NomConsignes).Length);
    }

    /// <summary>
    /// Grille embarquée lue et contrôlée par le Domaine ; nombre de rubriques obligatoires par catégorie compté sur le
    /// fichier par une réplique Python : 7, 7, 8, 10, 7, 8, 10 dans l'ordre des catégories.
    /// </summary>
    [Fact]
    public void Grille_embarquee_valide_et_nombre_d_obligatoires_par_categorie()
    {
        var grille = Essais.Valeur(GrilleObligatoires.Lire(RessourcesTriage.Texte(RessourcesTriage.NomGrille)));

        Assert.Equal(
            new[] { 7, 7, 8, 10, 7, 8, 10 },
            Categories.Toutes
                .Select(definition => Catalogue.Toutes.Count(rubrique => grille.EstObligatoire(new Classement(definition.Categorie, true), rubrique.Rubrique)))
                .ToArray());
    }

    [Fact]
    public void Ressource_absente_arret_explicite()
    {
        var erreur = Assert.Throws<InvalidDataException>(() => RessourcesTriage.Octets("ExpressionBesoin.Infrastructure.Fiches.absente.json"));
        Assert.Equal("Ressource embarquée « ExpressionBesoin.Infrastructure.Fiches.absente.json » absente de l'assembly de l'Infrastructure.", erreur.Message);
    }

    [Fact]
    public void Noms_des_ressources() =>
        Assert.Equal(
            ("ExpressionBesoin.Infrastructure.Fiches.consignes-T1.txt", "ExpressionBesoin.Infrastructure.Fiches.grille-T1.json"),
            (RessourcesTriage.NomConsignes, RessourcesTriage.NomGrille));
}
