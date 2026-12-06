using ExpressionBesoin.Domain.Fiches;
using ExpressionBesoin.Infrastructure.Fiches;
using ExpressionBesoin.Web.Hebergement;
using Microsoft.Extensions.DependencyInjection;

namespace ExpressionBesoin.Web.Tests;

public sealed class CompositionFichesTests
{
    [Fact]
    public void Chemin_absolu_garde()
    {
        var chemin = Path.Combine(Path.GetTempPath(), "DEB", "fiches.db");
        Assert.Equal(chemin, CompositionFiches.CheminBase(chemin));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("fiches.db")]
    [InlineData("donnees/fiches.db")]
    public void Chemin_absent_ou_relatif_arret_explicite(string? configure)
    {
        var exception = Assert.Throws<InvalidOperationException>(() => CompositionFiches.CheminBase(configure));
        Assert.Equal(
            $"Configuration Fiches:Base : chemin ABSOLU du fichier SQLite attendu (reçu « {configure} ») ; voir appsettings.{{environnement}}.json (Localhost, Development, Staging, Production) ou la variable Fiches__Base.",
            exception.Message);
    }

    [Fact]
    public void Demarrage_sans_base_configuree_s_arrete()
    {
        using var usine = new UsineSansBase();
        var exception = Record.Exception(() => usine.CreateClient());
        Assert.NotNull(exception);
        Assert.Contains("Configuration Fiches:Base", exception.ToString());
    }

    [Fact]
    public void Fuseau_et_cles_de_configuration() =>
        Assert.Equal(
            ("Europe/Paris", "Fiches:Base", "Demonstration:Menage", "Demonstration:DossierCas"),
            (CompositionFiches.Fuseau, CompositionFiches.CleBase, CompositionFiches.CleMenage, CompositionFiches.CleDossierCas));

    /// <summary>Ménage (lot E3) : permis pour « true » seulement, casse ignorée ; tout le reste le refuse, sans arrêt.</summary>
    [Theory]
    [InlineData("true", true)]
    [InlineData("True", true)]
    [InlineData("TRUE", true)]
    [InlineData("false", false)]
    [InlineData("False", false)]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("1", false)]
    [InlineData("oui", false)]
    public void Menage_permis_pour_true_seulement(string? configure, bool attendu) =>
        Assert.Equal(attendu, CompositionFiches.MenagePermis(configure));

    /// <summary>Dossier des cas de sonde (lot E8) : absent ou blanc → indisponible, sans arrêt.</summary>
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Dossier_des_cas_absent_ou_blanc_indisponible(string? configure) =>
        Assert.Null(CompositionFiches.DossierCas(configure));

    [Fact]
    public void Dossier_des_cas_absolu_garde()
    {
        var dossier = Path.Combine(Path.GetTempPath(), "DEB", "Cas");
        Assert.Equal(dossier, CompositionFiches.DossierCas(dossier));
    }

    [Theory]
    [InlineData("Cas")]
    [InlineData("Sondes/Cas")]
    public void Dossier_des_cas_relatif_arret_explicite(string configure)
    {
        var exception = Assert.Throws<InvalidOperationException>(() => CompositionFiches.DossierCas(configure));
        Assert.Equal(
            $"Configuration Demonstration:DossierCas : chemin ABSOLU du dossier des cas de sonde attendu (reçu « {configure} ») ; voir appsettings.Localhost.json, ou retirer la clé.",
            exception.Message);
    }

    // --- Grille du triage (lot T3, DEB-Q210) ---

    [Fact]
    public void Grille_embarquee_lue_et_controlee()
    {
        var grille = CompositionFiches.Grille(RessourcesTriage.Texte(RessourcesTriage.NomGrille));

        Assert.False(grille.EstObligatoire(new Classement(Categorie.Materiel, true), Rubrique.CriteresReussite));
        Assert.True(grille.EstObligatoire(new Classement(Categorie.Materiel, false), Rubrique.CriteresReussite));
    }

    [Fact]
    public void Grille_fautive_arret_explicite()
    {
        var exception = Assert.Throws<InvalidOperationException>(() => CompositionFiches.Grille("{\"categories\":{}}"));
        Assert.StartsWith(
            "Grille embarquée ExpressionBesoin.Infrastructure.Fiches.grille-T1.json (specifications/triage/grille-T1.json) : Grille des rubriques obligatoires invalide : catégories absentes : ",
            exception.Message);
        Assert.EndsWith("(grille.invalide)", exception.Message);
    }

    /// <summary>La composition donne au service des fiches la grille embarquée, une seule (singleton).</summary>
    [Fact]
    public void Demarrage_grille_composee_une_fois()
    {
        using var usine = new UsineWeb();
        Assert.Same(usine.Services.GetRequiredService<GrilleObligatoires>(), usine.Services.GetRequiredService<GrilleObligatoires>());
    }

    // --- Checklist des faits d'un incident (lot U3, DEB-Q282) ---

    [Fact]
    public void Checklist_embarquee_lue_et_controlee()
    {
        var checklist = CompositionFiches.Checklist(RessourcesTriage.Texte(RessourcesTriage.NomChecklist));

        Assert.Equal("Personnes touchées", checklist.Libelle(Fait.Impact));
        Assert.Equal("Soupçonnez-vous une attaque, un piratage, une fraude ou un virus ?", checklist.QuestionType(Fait.Securite));
    }

    [Fact]
    public void Checklist_fautive_arret_explicite()
    {
        var exception = Assert.Throws<InvalidOperationException>(() => CompositionFiches.Checklist("pas du JSON"));
        Assert.StartsWith(
            "Checklist embarquée ExpressionBesoin.Infrastructure.Fiches.checklist-U.json (specifications/triage/checklist-U.json) : La checklist des faits n'est pas un JSON valide : ",
            exception.Message);
        Assert.EndsWith("(checklist.jsonInvalide)", exception.Message);
    }

    /// <summary>La composition contrôle la checklist au démarrage et en donne une seule (singleton).</summary>
    [Fact]
    public void Demarrage_checklist_composee_une_fois()
    {
        using var usine = new UsineWeb();
        Assert.Same(usine.Services.GetRequiredService<ChecklistIncident>(), usine.Services.GetRequiredService<ChecklistIncident>());
    }
}
