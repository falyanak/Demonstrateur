using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Domain.Tests.Fiches.Essais;

namespace ExpressionBesoin.Domain.Tests.Fiches;

/// <summary>Lot T2 : catalogue des catégories, lecture du classement, question fixe et lecture de sa réponse (DEB-Q189, DEB-Q195, DEB-Q197, DEB-Q202, DEB-Q204).</summary>
public sealed class TriageTests
{
    // --- Catalogue des catégories ---

    [Fact]
    public void Sept_categories_rangees_a_leur_ordinal()
    {
        Assert.Equal(7, Categories.Toutes.Length);
        Assert.Equal(Enum.GetValues<Categorie>().Length, Categories.Toutes.Length);
        for (var i = 0; i < Categories.Toutes.Length; i++)
        {
            Assert.Equal((Categorie)i, Categories.Toutes[i].Categorie);
            Assert.Same(Categories.Toutes[i], Categories.Definition((Categorie)i));
        }
    }

    [Theory]
    [InlineData(Categorie.AssistancePoste, "assistancePoste", "Assistance au poste")]
    [InlineData(Categorie.ComptesAcces, "comptesAcces", "Comptes et accès")]
    [InlineData(Categorie.Materiel, "materiel", "Matériel numérique")]
    [InlineData(Categorie.Applications, "applications", "Applications")]
    [InlineData(Categorie.ReseauTelephonie, "reseauTelephonie", "Réseau et téléphonie")]
    [InlineData(Categorie.Exploitation, "exploitation", "Exploitation")]
    [InlineData(Categorie.Developpement, "developpement", "Développement")]
    public void Code_et_libelle_de_chaque_categorie(Categorie categorie, string code, string libelle)
    {
        var definition = Categories.Definition(categorie);

        Assert.Equal(code, definition.Code);
        Assert.Equal(libelle, definition.Libelle);
        Assert.True(Categories.EssayerTrouver(code.ToUpperInvariant(), out var trouvee));
        Assert.Equal(categorie, trouvee);
    }

    [Theory]
    [InlineData("aucune")]
    [InlineData("mobilier")]
    [InlineData("")]
    public void Code_hors_liste_introuvable(string code)
    {
        Assert.False(Categories.EssayerTrouver(code, out _));
    }

    // --- Lecture de la réponse du classifieur ---

    [Theory]
    [InlineData("""{ "categorie": "materiel", "perimetre": "oui", "justification": "« souris »" }""", Perimetre.Oui, Categorie.Materiel)]
    [InlineData("```json\n{ \"categorie\": \"comptesAcces\", \"perimetre\": \"oui\" }\n```", Perimetre.Oui, Categorie.ComptesAcces)]
    [InlineData("""{ "categorie": "ReseauTelephonie", "perimetre": "INCERTAIN" }""", Perimetre.Incertain, Categorie.ReseauTelephonie)]
    public void Classement_lu_avec_sa_categorie(string texte, Perimetre perimetre, Categorie categorie)
    {
        Assert.Equal(new ClassementDemande(perimetre, categorie), Valeur(Triage.Lire(texte)));
    }

    [Theory]
    [InlineData("""{ "categorie": "aucune", "perimetre": "non", "justification": "« trottinette »" }""", Perimetre.Non)]
    [InlineData("""{ "perimetre": "oui" }""", Perimetre.Oui)]
    [InlineData("""{ "categorie": "mobilier", "perimetre": "incertain" }""", Perimetre.Incertain)]
    [InlineData("""{ "categorie": 3, "perimetre": "oui" }""", Perimetre.Oui)]
    public void Categorie_aucune_absente_ou_inconnue_lue_comme_nulle(string texte, Perimetre perimetre)
    {
        Assert.Equal(new ClassementDemande(perimetre, null), Valeur(Triage.Lire(texte)));
    }

    [Fact]
    public void Texte_qui_n_est_pas_du_JSON_refuse()
    {
        var resultat = Triage.Lire("Je classe cette demande en matériel.");

        Assert.Equal("triage.jsonInvalide", CodeRefus(resultat));
        Assert.StartsWith("La réponse du classement n'est pas un JSON valide : ", MessageRefus(resultat), StringComparison.Ordinal);
    }

    [Fact]
    public void Racine_qui_n_est_pas_un_objet_refuse()
    {
        var resultat = Triage.Lire("""[ "oui" ]""");

        Assert.Equal("triage.formeInvalide", CodeRefus(resultat));
        Assert.Equal("Réponse du classement inattendue : la racine n'est pas un objet.", MessageRefus(resultat));
    }

    [Theory]
    [InlineData("""{ "categorie": "materiel" }""")]
    [InlineData("""{ "categorie": "materiel", "perimetre": "peut-être" }""")]
    [InlineData("""{ "categorie": "materiel", "perimetre": true }""")]
    [InlineData("""{ "categorie": "materiel", "perimetre": " " }""")]
    public void Perimetre_absent_ou_inconnu_refuse(string texte)
    {
        var resultat = Triage.Lire(texte);

        Assert.Equal("triage.formeInvalide", CodeRefus(resultat));
        Assert.Equal(
            "Réponse du classement inattendue : « perimetre » doit valoir « oui », « non » ou « incertain ».",
            MessageRefus(resultat));
    }

    // --- Classement de la fiche (DEB-Q202) ---

    [Fact]
    public void Oui_avec_categorie_donne_un_classement_net()
    {
        Assert.Equal(new Classement(Categorie.Materiel, true), Triage.ClassementDe(new ClassementDemande(Perimetre.Oui, Categorie.Materiel)));
    }

    [Fact]
    public void Incertain_avec_categorie_donne_un_classement_non_net()
    {
        Assert.Equal(
            new Classement(Categorie.ReseauTelephonie, false),
            Triage.ClassementDe(new ClassementDemande(Perimetre.Incertain, Categorie.ReseauTelephonie)));
    }

    [Theory]
    [InlineData(Perimetre.Non, true)]
    [InlineData(Perimetre.Oui, false)]
    [InlineData(Perimetre.Incertain, false)]
    public void Non_ou_sans_categorie_aucun_classement(Perimetre perimetre, bool avecCategorie)
    {
        Assert.Null(Triage.ClassementDe(new ClassementDemande(perimetre, avecCategorie ? Categorie.Materiel : null)));
    }

    // --- Classement rattrapé après le premier message (lot K2, DEB-Q234) ---

    [Theory]
    [InlineData(Perimetre.Oui, true)]
    [InlineData(Perimetre.Incertain, false)]
    [InlineData(Perimetre.Non, false)]
    public void Rattrape_avec_categorie_net_pour_oui_seulement(Perimetre perimetre, bool nette)
    {
        Assert.Equal(new Classement(Categorie.Materiel, nette), Triage.ClassementRattrape(new ClassementDemande(perimetre, Categorie.Materiel)));
    }

    [Theory]
    [InlineData(Perimetre.Oui)]
    [InlineData(Perimetre.Incertain)]
    [InlineData(Perimetre.Non)]
    public void Rattrape_sans_categorie_aucun_classement(Perimetre perimetre)
    {
        Assert.Null(Triage.ClassementRattrape(new ClassementDemande(perimetre, null)));
    }

    // --- Classement manquant (lot K2, DEB-Q232, DEB-Q235, DEB-Q237) ---

    [Fact]
    public void Phrase_du_classement_manquant_et_nombre_d_essais_tels_que_decides()
    {
        Assert.Equal(
            "La catégorie de la demande n'a pas pu être déterminée : vous pouvez la choisir dans la fiche.",
            Triage.ClassementManquant);
        Assert.Equal(3, Triage.EssaisClassement);
    }

    [Fact]
    public void Phrase_en_tete_la_question_reste_la_derniere_ligne()
    {
        const string question = "Situation actuelle : Que se passe-t-il aujourd'hui, concrètement ?";

        var message = Triage.AvecClassementManquant(question);

        Assert.Equal(
            "La catégorie de la demande n'a pas pu être déterminée : vous pouvez la choisir dans la fiche.\n\n" + question,
            message);
        Assert.Equal(Rubrique.SituationActuelle, Dialogue.RubriqueQuestionnee(message));
        Assert.True(Triage.SignaleClassementManquant(message));
    }

    [Theory]
    [InlineData("")]
    [InlineData("Situation actuelle : Que se passe-t-il aujourd'hui, concrètement ?")]
    [InlineData("Avant tout : La catégorie de la demande n'a pas pu être déterminée : vous pouvez la choisir dans la fiche.")]
    [InlineData("la catégorie de la demande n'a pas pu être déterminée : vous pouvez la choisir dans la fiche.")]
    public void Message_sans_la_phrase_en_tete_non_signale(string message)
    {
        Assert.False(Triage.SignaleClassementManquant(message));
    }

    // --- Question fixe et réponse de l'agent (DEB-Q197, DEB-Q204) ---

    [Fact]
    public void Question_fixe_telle_que_decidee()
    {
        Assert.Equal(
            "Votre demande concerne-t-elle un outil informatique : un équipement, un logiciel, une application, un compte, le réseau ou le téléphone ?",
            Triage.QuestionPerimetre);
    }

    [Theory]
    [InlineData(true, "")]
    [InlineData(true, "Avant de remplir la fiche :\n\n")]
    public void Message_termine_par_la_question_fixe_reconnu(bool attendu, string prefixe)
    {
        Assert.Equal(attendu, Triage.EstQuestionPerimetre(prefixe + Triage.QuestionPerimetre));
    }

    [Theory]
    [InlineData("Situation actuelle : Que se passe-t-il aujourd'hui, concrètement ?")]
    [InlineData("Votre demande concerne-t-elle un outil informatique ?")]
    [InlineData("")]
    public void Autre_message_non_reconnu(string message)
    {
        Assert.False(Triage.EstQuestionPerimetre(message));
    }

    [Theory]
    [InlineData("non", true)]
    [InlineData("Non.", true)]
    [InlineData("  NON, c'est pour le mobilier", true)]
    [InlineData("nôn", true)]
    [InlineData("oui", false)]
    [InlineData("Oui, c'est pour mon ordinateur", false)]
    [InlineData("nonobstant le reste, oui", false)]
    [InlineData("Plutôt non", false)]
    [InlineData("je ne sais pas", false)]
    [InlineData("", false)]
    [InlineData("   ", false)]
    [InlineData("42", false)]
    public void Reponse_negative_si_le_premier_mot_est_non(string reponse, bool negative)
    {
        Assert.Equal(negative, Triage.ReponseNegative(reponse));
    }
}
