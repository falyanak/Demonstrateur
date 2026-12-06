using System.Security.Cryptography;
using ExpressionBesoin.Domain.Fiches;
using ExpressionBesoin.Infrastructure.Fiches;

namespace ExpressionBesoin.Infrastructure.Tests.Fiches;

/// <summary>
/// Données du triage embarquées (lot T3, DEB-Q210 ; lot U3, DEB-Q288). Les empreintes sont celles des fichiers MESURÉS
/// par les sondes (grille : T1, relevée sur le poste le 29/11/2026 ; consignes de classement et de relevé : U1 ;
/// checklist : U2), en fins de ligne CRLF de Windows (octets du fichier de travail du poste) : un écart signifie que le
/// fichier a changé sans nouvelle mesure. Après une mesure conforme, relever l'empreinte ici. Empreintes de U3
/// calculées par l'assistant sur les fichiers joints à la session (texte des sondes, fins de ligne ramenées à CRLF).
/// </summary>
public sealed class RessourcesTriageTests
{
    private const string EmpreinteConsignes = "9E8A0CF51C1E8FAD04753B20F528447C437F9982FFB1169581BAEB92A27B84C0";

    private const string EmpreinteReleve = "73941328B5E925C603076D8194A18BC3FB9008304CA45057F6A3EF4891DB6EA0";

    private const string EmpreinteChecklist = "5DA2632657792025B0322126E8EF5675F80B21F6D71F8A48B2654D0FE7630611";

    private const string EmpreinteGrille = "9ED8DA510FFE9699223F1D6D72088BE7C05793597F846E3A590661829F9F4693";

    [Fact]
    public void Consignes_embarquees_celles_de_la_mesure() =>
        Assert.Equal(EmpreinteConsignes, Convert.ToHexString(SHA256.HashData(RessourcesTriage.Octets(RessourcesTriage.NomConsignes))));

    [Fact]
    public void Releve_embarque_celui_de_la_mesure() =>
        Assert.Equal(EmpreinteReleve, Convert.ToHexString(SHA256.HashData(RessourcesTriage.Octets(RessourcesTriage.NomReleve))));

    [Fact]
    public void Checklist_embarquee_celle_du_depot() =>
        Assert.Equal(EmpreinteChecklist, Convert.ToHexString(SHA256.HashData(RessourcesTriage.Octets(RessourcesTriage.NomChecklist))));

    [Fact]
    public void Grille_embarquee_celle_de_la_mesure() =>
        Assert.Equal(EmpreinteGrille, Convert.ToHexString(SHA256.HashData(RessourcesTriage.Octets(RessourcesTriage.NomGrille))));

    [Fact]
    public void Consignes_lues_en_texte_mot_pour_mot()
    {
        var consignes = RessourcesTriage.Texte(RessourcesTriage.NomConsignes);

        Assert.StartsWith("Tu tries les demandes que des agents de l'administration adressent au service informatique.", consignes);
        Assert.Contains("« incertain »", consignes);
        Assert.Contains("Nature (champ « nature ») :\r\n- « incident » : quelque chose qui marchait ne marche plus", consignes);
        Assert.EndsWith("\"nature\": \"incident\" | \"demande\", \"justification\": texte }.\r\n", consignes);
        Assert.Equal(4583, RessourcesTriage.Octets(RessourcesTriage.NomConsignes).Length);
    }

    [Fact]
    public void Releve_lu_en_texte_mot_pour_mot()
    {
        var releve = RessourcesTriage.Texte(RessourcesTriage.NomReleve);

        Assert.StartsWith("Tu lis les messages d'un agent de l'administration qui signale un incident au service informatique", releve);
        Assert.Contains("Pour chaque fait, « inconnu » quand les messages ne permettent pas de trancher", releve);
        Assert.Equal(2410, RessourcesTriage.Octets(RessourcesTriage.NomReleve).Length);
    }

    /// <summary>Checklist embarquée lue et contrôlée par le Domaine : libellés des quatre faits, dans l'ordre du code.</summary>
    [Fact]
    public void Checklist_embarquee_valide()
    {
        var checklist = Essais.Valeur(ChecklistIncident.Lire(RessourcesTriage.Texte(RessourcesTriage.NomChecklist)));

        Assert.Equal(
            new[] { "Personnes touchées", "Travail bloqué", "Solution de remplacement", "Sécurité" },
            FaitsIncident.Tous.Select(definition => checklist.Libelle(definition.Fait)).ToArray());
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
            new[]
            {
                "ExpressionBesoin.Infrastructure.Fiches.consignes-U-classement.txt",
                "ExpressionBesoin.Infrastructure.Fiches.consignes-U-releve.txt",
                "ExpressionBesoin.Infrastructure.Fiches.checklist-U.json",
                "ExpressionBesoin.Infrastructure.Fiches.grille-T1.json",
            },
            new[] { RessourcesTriage.NomConsignes, RessourcesTriage.NomReleve, RessourcesTriage.NomChecklist, RessourcesTriage.NomGrille });
}
