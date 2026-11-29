using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Application.Tests.Fiches.Essais;

namespace ExpressionBesoin.Application.Tests.Fiches;

/// <summary>
/// Cas de sonde (lot E3b, DEB-Q179) : sélection des fiches validées, réponses de l'agent rangées par rubrique
/// questionnée, export par la coquille du ménage. Questions écrites comme l'application les pose (libellé, « : »,
/// question) ; attendus écrits à la main d'après la règle.
/// </summary>
public sealed class CasTests
{
    private static Echange MessageAgent(string texte) => new(AuteurEchange.Agent, texte, CreeeLe);

    private static Echange MessageIA(string texte) => new(AuteurEchange.IA, texte, CreeeLe);

    [Theory]
    [InlineData(Statut.Brouillon, false)]
    [InlineData(Statut.Soumise, false)]
    [InlineData(Statut.Validee, true)]
    [InlineData(Statut.ACompleter, false)]
    [InlineData(Statut.Refusee, false)]
    public void Seule_une_fiche_validee_est_un_cas(Statut statut, bool attendu) =>
        Assert.Equal(attendu, DecisionsCas.EstUnCas(ResumeFiche.De(Brouillon() with { Statut = statut })));

    [Fact]
    public void Reponses_rangees_sous_la_rubrique_questionnee_par_le_message_qui_precede()
    {
        var echanges = Historique(
            MessageAgent("Le PC ne s'allume plus."),
            MessageIA("Je comprends une panne.\n\nSituation actuelle : depuis quand votre PC ne s'allume-t-il plus ?"),
            MessageAgent("Depuis ce matin."),
            MessageAgent("Et l'écran reste noir."),
            MessageIA("C'est noté.\n\nDifficultés rencontrées : que ne pouvez-vous plus faire ?"),
            MessageAgent("Je ne peux plus travailler."),
            MessageIA("Merci.\n\n" + Dialogue.RelanceFin),
            MessageAgent("D'accord."));
        var fiche = Validee();

        var cas = DecisionsCas.Construire(fiche, echanges);

        Assert.Same(fiche, cas.Fiche);
        Assert.Equal("Le PC ne s'allume plus.", cas.DemandeInitiale);
        Assert.Equal(
            new[]
            {
                new ReponseAgent("situationActuelle", "Depuis ce matin."),
                new ReponseAgent("situationActuelle", "Et l'écran reste noir."),
                new ReponseAgent("difficultes", "Je ne peux plus travailler."),
                new ReponseAgent(null, "D'accord."),
            },
            cas.Reponses.ToArray());
        Assert.Equal(echanges, cas.Echanges);
    }

    [Fact]
    public void Relance_du_resume_reconnue()
    {
        var cas = DecisionsCas.Construire(Validee(), Historique(MessageAgent("Demande"), MessageIA("Merci.\n\n" + Dialogue.RelanceResume), MessageAgent("résumé")));

        Assert.Equal(new[] { new ReponseAgent("resume", "résumé") }, cas.Reponses.ToArray());
    }

    [Fact]
    public void Fiche_sans_dialogue_demande_vide_aucune_reponse()
    {
        var cas = DecisionsCas.Construire(Validee(), Historique());

        Assert.Equal(("", 0, 0), (cas.DemandeInitiale, cas.Reponses.Count, cas.Echanges.Count));
    }

    [Fact]
    public async Task Export_non_permis_refuse_sans_lecture()
    {
        var depot = new DepotEnMemoire().Placer(Validee());

        var issue = await new ServiceMenage(depot, permis: false).ExporterCas(Annulation);

        Assert.Equal("menage.indisponible", CodeRefus(issue));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Export_permis_les_seules_fiches_validees_avec_leur_dialogue_rien_n_est_ecrit(bool differe)
    {
        var dialogue = Historique(MessageAgent("Contrôler l'e-commerce"), MessageIA("Situation actuelle : comment faites-vous aujourd'hui ?"), MessageAgent("À la main."));
        var validee = Validee();
        var autre = Fiche.Creer(IdAbsent, EnTeteFictif with { CreeeLe = CreeeLe.AddHours(1) });
        var depot = new DepotEnMemoire(differe).Placer(validee, dialogue).Placer(autre);

        var cas = Valeur(await new ServiceMenage(depot, permis: true).ExporterCas(Annulation));

        var seul = Assert.Single(cas);
        Assert.Equal((validee, "Contrôler l'e-commerce"), (seul.Fiche, seul.DemandeInitiale));
        Assert.Equal(new[] { new ReponseAgent("situationActuelle", "À la main.") }, seul.Reponses.ToArray());
        Assert.Equal(0, depot.Enregistrements);
        Assert.Equal(0, depot.Suppressions);
    }

    [Fact]
    public async Task Export_fiche_validee_effacee_entre_la_liste_et_sa_lecture_ignoree()
    {
        var depot = new DepotEnMemoire().Placer(Validee());
        depot.Effacees.Add(Id);

        var cas = Valeur(await new ServiceMenage(depot, permis: true).ExporterCas(Annulation));

        Assert.Empty(cas);
    }
}
