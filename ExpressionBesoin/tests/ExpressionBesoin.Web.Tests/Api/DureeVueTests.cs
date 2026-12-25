using System.Net;
using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;
using ExpressionBesoin.Web.Api;
using static ExpressionBesoin.Web.Tests.Api.EssaisApi;

namespace ExpressionBesoin.Web.Tests.Api;

/// <summary>
/// Lot Z1 (DEB-Q317) : <c>dureeMs</c> en dernier de <c>EchangeVue</c> (consultation, export des cas) et de <c>TourVue</c>,
/// projetée de la règle pure de l'Application ; la même valeur en direct et au rechargement. Attendus de la réplique
/// Python hors dépôt (<c>replique_z1.py</c>).
/// </summary>
public sealed class DureeVueTests(UsineWeb usine) : IClassFixture<UsineWeb>
{
    private static readonly DateTimeOffset Base = new(2026, 12, 12, 10, 0, 0, TimeSpan.Zero);

    /// <summary>Agent, réponse à 2,5 s, réponse orpheline, agent, réponse à 4,1679999 s.</summary>
    private static ListeImmuable<Echange> Historique() =>
        ListeImmuable<Echange>.De([
            new Echange(AuteurEchange.Agent, "Bonjour", Base),
            new Echange(AuteurEchange.IA, "Question ?", Base.AddTicks(25_000_000)),
            new Echange(AuteurEchange.IA, "Relance", Base.AddTicks(30_000_000)),
            new Echange(AuteurEchange.Agent, "Réponse", Base.AddTicks(100_000_000)),
            new Echange(AuteurEchange.IA, "Merci", Base.AddTicks(141_679_999)),
        ]);

    [Fact]
    public void Historique_projete_avec_la_duree_de_chaque_reponse()
    {
        var vues = EchangeVue.De(Historique());

        Assert.Equal(new long?[] { null, 2500, null, null, 4167 }, vues.Select(vue => vue.DureeMs).ToArray());
        Assert.Equal(
            new EchangeVue("IA", "Merci", Base.AddTicks(141_679_999), 4167),
            vues[4]);
    }

    [Fact]
    public void Consultation_et_export_des_cas_portent_les_memes_durees()
    {
        var consultation = ConsultationVue.De(
            new FicheConsultee(FicheVueTests.Reference(), Historique(), ListeImmuable<Transition>.Vide),
            FicheVueTests.Grille,
            default);
        var cas = CasVue.De(
            new CasSonde(FicheVueTests.Reference(), "Bonjour", ListeImmuable<ReponseAgent>.Vide, Historique()),
            FicheVueTests.Grille);

        Assert.Equal(new long?[] { null, 2500, null, null, 4167 }, consultation.Historique.Select(vue => vue.DureeMs).ToArray());
        Assert.Equal(consultation.Historique.ToArray(), cas.Dialogue.ToArray());
    }

    [Fact]
    public void Tour_projete_avec_sa_duree() =>
        Assert.Equal<long?>(
            812L,
            TourVue.De(
                new TourDialogue("Question ?", false, ListeImmuable<PropositionEcartee>.Vide, FicheVueTests.Reference(), 812),
                FicheVueTests.Grille).DureeMs);

    /// <summary>
    /// Par l'API (horloge fixe de l'usine : durée nulle) : <c>dureeMs</c> en DERNIER du tour et de chaque échange relu ;
    /// la valeur rendue en direct est celle de l'historique relu ; l'échange de l'agent n'en a pas.
    /// </summary>
    [Fact]
    public async Task Tour_et_historique_relu_rendent_la_meme_duree_en_dernier()
    {
        using var client = usine.CreateClient();
        var id = await Creer(client);

        var (statut, tour) = await Appeler(client, HttpMethod.Post, $"/api/fiches/{id}/messages", new { message = Demande });
        var (_, consultation) = await Appeler(client, HttpMethod.Get, $"/api/fiches/{id}");

        Assert.Equal(HttpStatusCode.OK, statut);
        Assert.Equal(
            new[] { "message", "horsPerimetre", "ecartees", "fiche", "dureeMs" },
            tour.EnumerateObject().Select(propriete => propriete.Name).ToArray());
        var historique = consultation.GetProperty("historique").EnumerateArray().ToArray();
        Assert.All(historique, echange => Assert.Equal(
            new[] { "auteur", "texte", "le", "dureeMs" },
            echange.EnumerateObject().Select(propriete => propriete.Name).ToArray()));
        Assert.Equal(System.Text.Json.JsonValueKind.Null, historique[0].GetProperty("dureeMs").ValueKind);
        Assert.Equal(0L, tour.GetProperty("dureeMs").GetInt64());
        Assert.Equal(tour.GetProperty("dureeMs").GetInt64(), historique[1].GetProperty("dureeMs").GetInt64());
    }
}
