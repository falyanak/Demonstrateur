using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Domain.Tests.Fiches.Essais;
using static ExpressionBesoin.Domain.Tests.Fiches.EssaisIncident;
using static ExpressionBesoin.Domain.Tests.Fiches.EssaisTriage;

namespace ExpressionBesoin.Domain.Tests.Fiches;

/// <summary>
/// Lot U3 : fait questionné relu dans le dernier message de l'application, message d'un tour composé avec la question du
/// prochain fait et la candidate de l'IA (DEB-Q295), question de l'IA lue de <c>questionFait</c>, valeurs des faits au
/// contrat (DEB-Q296, DEB-Q297). Attendus écrits à la main d'après <c>checklist-U.json</c> et la table du prochain fait
/// (<see cref="IncidentsTests"/>), jamais recopiés de la sortie du code.
/// </summary>
public sealed class IncidentsTourTests
{
    private const string MessageIA = "Je note la panne de l'imprimante.";

    private const string Candidate = "Combien de collègues sont gênés par la panne ?";

    private const string QuestionBloque = "Travail bloqué : L'incident vous empêche-t-il, vous ou vos collègues, de faire votre travail ?";

    // --- Fait questionné ---

    [Theory]
    [InlineData("Je note.\n\nPersonnes touchées : Combien de collègues sont gênés ?", Fait.Impact)]
    [InlineData("Travail bloqué : Pouvez-vous encore travailler ?", Fait.Bloque)]
    [InlineData("Merci.\n\nSolution de remplacement : Avez-vous un autre poste ?", Fait.Contournement)]
    [InlineData("Merci.\nSécurité : Soupçonnez-vous un piratage ?", Fait.Securite)]
    public void Fait_questionne_par_le_libelle_de_la_derniere_ligne(string message, Fait attendu) =>
        Assert.Equal(attendu, Incidents.FaitQuestionne(message, ChecklistU));

    [Theory]
    [InlineData("")]
    [InlineData("Je note.\n\nApplication ou service concerné : Quelle application ou quel équipement est concerné ?")]
    [InlineData("Personnes touchées : Combien de collègues sont gênés.")]
    [InlineData("Personnes touchées : Combien ?\n\nMerci.")]
    [InlineData("Personnes touchées, combien de collègues sont gênés ?")]
    [InlineData("Personnes touchées:Combien ?")]
    [InlineData("Les personnes touchées : combien ?")]
    [InlineData("Relisez la fiche, acceptez ou corrigez les propositions, puis confirmez et soumettez.")]
    public void Aucun_fait_questionne(string message) =>
        Assert.Null(Incidents.FaitQuestionne(message, ChecklistU));

    // --- Message composé (DEB-Q290, DEB-Q295) ---

    [Fact]
    public void Candidate_posee_pour_le_fait_annonce_encore_prochain_et_fait_note_demande()
    {
        var (message, fiche) = Incidents.Composer(
            MessageIA, false, Incident(Faits.Aucun), ListeImmuable<QuestionCandidate>.Vide, GrilleT1, ChecklistU, Fait.Impact, Candidate);

        Assert.Equal(MessageIA + "\n\nPersonnes touchées : " + Candidate, message);
        Assert.Equal(new Qualification(Faits.Aucun, FaitsDemandes.Impact), fiche.Qualification);
    }

    [Fact]
    public void Fait_annonce_releve_dans_le_message_question_type_du_suivant()
    {
        // L'impact est relevé au tour même : le prochain fait est « bloque », pour lequel l'IA n'a rien rédigé.
        var (message, fiche) = Incidents.Composer(
            MessageIA,
            false,
            Incident(new Faits(Impact.Service, null, null, null)),
            ListeImmuable<QuestionCandidate>.Vide,
            GrilleT1,
            ChecklistU,
            Fait.Impact,
            Candidate);

        Assert.Equal(MessageIA + "\n\n" + QuestionBloque, message);
        Assert.Equal(new Qualification(new Faits(Impact.Service, null, null, null), FaitsDemandes.Bloque), fiche.Qualification);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Combien de collègues sont gênés")]
    [InlineData("Combien ? Et depuis quand ?")]
    public void Candidate_absente_ou_invalide_question_type(string? candidate)
    {
        var (message, _) = Incidents.Composer(
            MessageIA, false, Incident(Faits.Aucun), ListeImmuable<QuestionCandidate>.Vide, GrilleT1, ChecklistU, Fait.Impact, candidate);

        Assert.Equal(
            MessageIA + "\n\nPersonnes touchées : Qui est touché par l'incident : vous seul, votre service, ou plusieurs services ?",
            message);
    }

    [Fact]
    public void Sans_fait_annonce_la_candidate_est_ignoree()
    {
        var (message, _) = Incidents.Composer(
            MessageIA, false, Incident(Faits.Aucun), ListeImmuable<QuestionCandidate>.Vide, GrilleT1, ChecklistU, null, Candidate);

        Assert.Equal(
            MessageIA + "\n\nPersonnes touchées : Qui est touché par l'incident : vous seul, votre service, ou plusieurs services ?",
            message);
    }

    [Fact]
    public void Message_de_l_IA_prive_de_ses_questions_seule_la_relance_reste()
    {
        var (message, _) = Incidents.Composer(
            "Qui est touché ?", false, Incident(new Faits(Impact.Service, null, null, null)), ListeImmuable<QuestionCandidate>.Vide, GrilleT1, ChecklistU, Fait.Bloque, null);

        Assert.Equal(QuestionBloque, message);
    }

    [Fact]
    public void Demande_meme_message_que_le_dialogue_fiche_inchangee()
    {
        var fiche = Brouillon();
        var questions = ListeImmuable<QuestionCandidate>.Vide.Ajouter(new QuestionCandidate(Rubrique.Application, "Quel ordinateur est en cause ?"));

        var (message, apres) = Incidents.Composer(MessageIA, false, fiche, questions, GrilleT1, ChecklistU, Fait.Impact, Candidate);

        Assert.Equal(MessageIA + "\n\nApplication ou service concerné : Quel ordinateur est en cause ?", message);
        Assert.Equal(Dialogue.Composer(MessageIA, false, fiche, questions, GrilleT1), message);
        Assert.Same(fiche, apres);
    }

    [Fact]
    public void Hors_perimetre_message_du_dialogue_aucun_fait_demande()
    {
        var fiche = Incident(Faits.Aucun);

        var (message, apres) = Incidents.Composer(
            "Cela ne relève pas du service informatique.", true, fiche, ListeImmuable<QuestionCandidate>.Vide, GrilleT1, ChecklistU, Fait.Impact, Candidate);

        // Lot HP2b (DEB-Q342) : message hors périmètre marqué (avant HP2 : le texte de l'IA seul).
        Assert.Equal("Cette demande ne relève pas du service informatique.\n\nCela ne relève pas du service informatique.", message);
        Assert.Same(fiche, apres);
    }

    [Fact]
    public void Plus_aucun_fait_relance_des_rubriques()
    {
        var fiche = Incident(new Faits(Impact.Tous, true, false, null));

        var (message, apres) = Incidents.Composer(
            MessageIA, false, fiche, ListeImmuable<QuestionCandidate>.Vide, GrilleT1, ChecklistU, null, null);

        Assert.Equal(MessageIA + "\n\nApplication ou service concerné : Quelle application ou quel équipement est concerné ?", message);
        Assert.Same(fiche, apres);
    }

    // --- Question de l'IA (DEB-Q295) ---

    [Theory]
    [InlineData("{\"message\":\"m\",\"questionFait\":\"  Combien ?  \"}", "Combien ?")]
    [InlineData("{\"message\":\"m\",\"questionFait\":\"\"}", null)]
    [InlineData("{\"message\":\"m\",\"questionFait\":\"   \"}", null)]
    [InlineData("{\"message\":\"m\",\"questionFait\":null}", null)]
    [InlineData("{\"message\":\"m\",\"questionFait\":3}", null)]
    [InlineData("{\"message\":\"m\"}", null)]
    public void Question_du_fait_lue_sans_jamais_refuser(string texte, string? attendue) =>
        Assert.Equal(attendue, Valeur(ReponseIA.Lire(texte)).QuestionFait);

    // --- Valeurs des faits au contrat (DEB-Q296, DEB-Q297) ---

    [Theory]
    [InlineData(Fait.Impact, "personne", "service", "tous")]
    [InlineData(Fait.Bloque, "oui", "non", null)]
    [InlineData(Fait.Contournement, "oui", "non", null)]
    [InlineData(Fait.Securite, "oui", "non", null)]
    public void Valeur_de_chaque_fait_par_son_code(Fait fait, string premiere, string seconde, string? troisieme)
    {
        Faits Avec(int rang) => fait switch
        {
            Fait.Impact => new Faits((Impact)rang, null, null, null),
            Fait.Bloque => new Faits(null, rang == 0, null, null),
            Fait.Contournement => new Faits(null, null, rang == 0, null),
            _ => new Faits(null, null, null, rang == 0),
        };

        Assert.Null(FaitsIncident.Valeur(Faits.Aucun, fait));
        Assert.Equal(premiere, FaitsIncident.Valeur(Avec(0), fait));
        Assert.Equal(seconde, FaitsIncident.Valeur(Avec(1), fait));
        if (troisieme is not null)
        {
            Assert.Equal(troisieme, FaitsIncident.Valeur(Avec(2), fait));
        }
    }

    [Fact]
    public void Valeur_d_un_fait_hors_enumeration_leve()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => FaitsIncident.Valeur(Faits.Aucun, (Fait)9));
    }
}
