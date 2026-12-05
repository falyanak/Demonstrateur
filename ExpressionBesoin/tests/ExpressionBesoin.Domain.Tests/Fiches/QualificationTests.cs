using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Domain.Tests.Fiches.Essais;

namespace ExpressionBesoin.Domain.Tests.Fiches;

/// <summary>
/// Lot U2 : catalogue des faits, faits relevés et fusionnés (DEB-Q291), faits demandés (DEB-Q289), lecture d'un relevé
/// (forme de <c>consignes-U-releve.txt</c>, DEB-Q288), champ <c>faits</c> de la réponse de l'IA (DEB-Q282), nature lue
/// du classement (DEB-Q280).
/// </summary>
public sealed class QualificationTests
{
    // --- Catalogue des faits ---

    [Fact]
    public void Quatre_faits_ranges_a_leur_ordinal()
    {
        Assert.Equal(Enum.GetValues<Fait>().Length, FaitsIncident.Tous.Length);
        for (var i = 0; i < FaitsIncident.Tous.Length; i++)
        {
            Assert.Equal((Fait)i, FaitsIncident.Tous[i].Fait);
            Assert.Same(FaitsIncident.Tous[i], FaitsIncident.Definition((Fait)i));
        }
    }

    [Theory]
    [InlineData(Fait.Impact, "impact", new[] { "personne", "service", "tous" })]
    [InlineData(Fait.Bloque, "bloque", new[] { "oui", "non" })]
    [InlineData(Fait.Contournement, "contournement", new[] { "oui", "non" })]
    [InlineData(Fait.Securite, "securite", new[] { "oui", "non" })]
    public void Code_et_valeurs_de_chaque_fait(Fait fait, string code, string[] valeurs)
    {
        var definition = FaitsIncident.Definition(fait);

        Assert.Equal(code, definition.Code);
        Assert.Equal(valeurs, definition.Valeurs.ToArray());
        Assert.True(FaitsIncident.EssayerTrouver(code.ToUpperInvariant(), out var trouve));
        Assert.Equal(fait, trouve);
    }

    [Theory]
    [InlineData("priorite")]
    [InlineData("inconnu")]
    [InlineData("")]
    public void Code_hors_liste_introuvable(string code)
    {
        Assert.False(FaitsIncident.EssayerTrouver(code, out _));
    }

    // --- Faits et fusion (DEB-Q291) ---

    [Fact]
    public void Aucun_fait_connu_par_defaut()
    {
        foreach (var fait in Enum.GetValues<Fait>())
        {
            Assert.False(Faits.Aucun.EstConnu(fait));
        }

        Assert.Equal(new Faits(null, null, null, null), Faits.Aucun);
    }

    [Fact]
    public void Chaque_fait_connu_seul()
    {
        Assert.Equal(new[] { true, false, false, false }, Connus(new Faits(Impact.Tous, null, null, null)));
        Assert.Equal(new[] { false, true, false, false }, Connus(new Faits(null, false, null, null)));
        Assert.Equal(new[] { false, false, true, false }, Connus(new Faits(null, null, true, null)));
        Assert.Equal(new[] { false, false, false, true }, Connus(new Faits(null, null, null, false)));
    }

    [Fact]
    public void Releve_inconnu_garde_les_valeurs()
    {
        var faits = new Faits(Impact.Service, true, false, false);

        Assert.Equal(faits, faits.Fusionner(Faits.Aucun));
    }

    [Fact]
    public void Valeur_relevee_remplace_la_precedente()
    {
        var faits = new Faits(Impact.Personne, false, null, true);

        var fusion = faits.Fusionner(new Faits(Impact.Tous, true, false, false));

        Assert.Equal(new Faits(Impact.Tous, true, false, false), fusion);
        Assert.Equal(Impact.Tous, fusion.Impact);
        Assert.True(fusion.Bloque);
        Assert.False(fusion.Contournement);
        Assert.False(fusion.Securite);
    }

    // --- Faits demandés (DEB-Q289) ---

    [Fact]
    public void Qualification_vide_aucun_fait_demande()
    {
        Assert.Equal(Faits.Aucun, Qualification.Vide.Faits);
        Assert.Equal(FaitsDemandes.Aucun, Qualification.Vide.Demandes);
        foreach (var fait in Enum.GetValues<Fait>())
        {
            Assert.False(Qualification.Vide.EstDemande(fait));
        }
    }

    [Theory]
    [InlineData(Fait.Impact, FaitsDemandes.Impact)]
    [InlineData(Fait.Bloque, FaitsDemandes.Bloque)]
    [InlineData(Fait.Contournement, FaitsDemandes.Contournement)]
    [InlineData(Fait.Securite, FaitsDemandes.Securite)]
    public void Fait_note_demande_seul(Fait fait, FaitsDemandes bit)
    {
        var qualification = Qualification.Vide.AvecDemande(fait);

        Assert.Equal(bit, qualification.Demandes);
        foreach (var autre in Enum.GetValues<Fait>())
        {
            Assert.Equal(autre == fait, qualification.EstDemande(autre));
        }

        Assert.Equal(qualification, qualification.AvecDemande(fait));
    }

    [Fact]
    public void Faits_demandes_cumules_et_releves_fusionnes()
    {
        var qualification = Qualification.Vide.AvecDemande(Fait.Securite).AvecDemande(Fait.Impact)
            .AvecReleves(new Faits(Impact.Service, null, null, null));

        Assert.Equal(FaitsDemandes.Impact | FaitsDemandes.Securite, qualification.Demandes);
        Assert.Equal(new Faits(Impact.Service, null, null, null), qualification.Faits);
        Assert.Equal(FaitsDemandes.Aucun, Qualification.Vide.Demandes);
    }

    // --- Lecture d'un relevé (consignes-U-releve.txt) ---

    [Fact]
    public void Releve_complet_lu()
    {
        const string texte = """
            { "impact": "service", "bloque": "oui", "contournement": "non", "securite": "non",
              "justification": "« les six agents de l'accueil » ; « plus rien ne marche »" }
            """;

        Assert.Equal(new Faits(Impact.Service, true, false, false), Valeur(ReleveFaits.Lire(texte)));
    }

    [Theory]
    [InlineData("```json\n{ \"impact\": \"tous\", \"securite\": \"oui\" }\n```", "tous", null, null, true)]
    [InlineData("""{ "impact": " PERSONNE ", "bloque": "Non", "contournement": "OUI", "securite": "inconnu" }""", "personne", false, true, null)]
    [InlineData("""{ "impact": "inconnu", "bloque": "inconnu", "contournement": "inconnu", "securite": "inconnu" }""", null, null, null, null)]
    [InlineData("""{ "impact": "direction", "bloque": "peut-être", "contournement": true, "securite": 1 }""", null, null, null, null)]
    [InlineData("""{ "justification": "rien" }""", null, null, null, null)]
    [InlineData("""{ "impact": null, "bloque": "", "contournement": ["oui"] }""", null, null, null, null)]
    public void Releve_partiel_ou_inconnu_lu_sans_refus(string texte, string? impact, bool? bloque, bool? contournement, bool? securite)
    {
        Impact? attendu = impact switch
        {
            "personne" => Impact.Personne,
            "service" => Impact.Service,
            "tous" => Impact.Tous,
            _ => null,
        };

        Assert.Equal(new Faits(attendu, bloque, contournement, securite), Valeur(ReleveFaits.Lire(texte)));
    }

    [Fact]
    public void Releve_qui_n_est_pas_du_JSON_refuse()
    {
        var resultat = ReleveFaits.Lire("Impact : service.");

        Assert.Equal("releve.jsonInvalide", CodeRefus(resultat));
        Assert.StartsWith("Le relevé des faits n'est pas un JSON valide : ", MessageRefus(resultat), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("""[ { "impact": "tous" } ]""")]
    [InlineData("\"tous\"")]
    public void Releve_dont_la_racine_n_est_pas_un_objet_refuse(string texte)
    {
        var resultat = ReleveFaits.Lire(texte);

        Assert.Equal("releve.formeInvalide", CodeRefus(resultat));
        Assert.Equal("Relevé des faits inattendu : la racine n'est pas un objet.", MessageRefus(resultat));
    }

    // --- Champ « faits » de la réponse de l'IA (DEB-Q282) ---

    [Fact]
    public void Faits_de_la_reponse_de_l_IA_lus()
    {
        const string texte = """
            { "message": "Bien noté.", "faits": { "impact": "tous", "bloque": "oui", "contournement": "inconnu", "securite": "non" } }
            """;

        var reponse = Valeur(ReponseIA.Lire(texte));

        Assert.Equal(new Faits(Impact.Tous, true, null, false), reponse.Faits);
        Assert.Equal("Bien noté.", reponse.Message);
    }

    [Theory]
    [InlineData("""{ "message": "Bien noté." }""")]
    [InlineData("""{ "message": "Bien noté.", "faits": null }""")]
    [InlineData("""{ "message": "Bien noté.", "faits": [ { "impact": "tous" } ] }""")]
    [InlineData("""{ "message": "Bien noté.", "faits": "impact tous" }""")]
    public void Faits_absents_ou_mal_formes_jamais_un_refus(string texte)
    {
        var reponse = Valeur(ReponseIA.Lire(texte));

        Assert.Equal(Faits.Aucun, reponse.Faits);
    }

    [Fact]
    public void Reponse_construite_sans_faits()
    {
        var reponse = new ReponseIA("m", ListeImmuable<PropositionRubrique>.Vide, ListeImmuable<PropositionEcartee>.Vide, false, ListeImmuable<QuestionCandidate>.Vide);

        Assert.Equal(Faits.Aucun, reponse.Faits);
        Assert.Equal(new Faits(Impact.Personne, null, null, null), (reponse with { Faits = new Faits(Impact.Personne, null, null, null) }).Faits);
    }

    // --- Nature lue du classement (DEB-Q280) ---

    [Theory]
    [InlineData("""{ "categorie": "assistancePoste", "perimetre": "oui", "nature": "incident" }""", Nature.Incident)]
    [InlineData("""{ "categorie": "assistancePoste", "perimetre": "oui", "nature": " INCIDENT " }""", Nature.Incident)]
    [InlineData("""{ "categorie": "materiel", "perimetre": "oui", "nature": "demande" }""", Nature.Demande)]
    [InlineData("""{ "categorie": "materiel", "perimetre": "oui" }""", Nature.Demande)]
    [InlineData("""{ "categorie": "materiel", "perimetre": "oui", "nature": "panne" }""", Nature.Demande)]
    [InlineData("""{ "categorie": "materiel", "perimetre": "oui", "nature": 1 }""", Nature.Demande)]
    public void Nature_lue_absente_ou_inconnue_vaut_demande(string texte, Nature attendue)
    {
        Assert.Equal(attendue, Valeur(Triage.Lire(texte)).Nature);
    }

    [Fact]
    public void Classement_construit_de_nature_demande()
    {
        Assert.Equal(Nature.Demande, new ClassementDemande(Perimetre.Oui, Categorie.Materiel).Nature);
        Assert.NotEqual(
            new ClassementDemande(Perimetre.Oui, Categorie.Materiel),
            new ClassementDemande(Perimetre.Oui, Categorie.Materiel) { Nature = Nature.Incident });
    }

    private static bool[] Connus(Faits faits) => Enum.GetValues<Fait>().Select(fait => faits.EstConnu(fait)).ToArray();
}
