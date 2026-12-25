using System.Net;
using ExpressionBesoin.Application.Documents;
using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Infrastructure.IA;
using Microsoft.Extensions.Logging;

namespace ExpressionBesoin.Infrastructure.Tests.IA;

/// <summary>
/// Lot JL1 (DEB-A32, DEB-Q430), de bout en bout SANS réseau : un texte témoin écrit par l'agent (message, historique,
/// document, dictée) et recopié par le serveur dans son erreur n'apparaît dans AUCUNE écriture au journal, message et
/// exceptions internes compris. Le journal est écrit comme par la route des fiches (<c>LogError(exception, …)</c>).
/// </summary>
public sealed class JournalSansContenuTests
{
    private const string Temoin = "TEMOIN CONFIDENTIEL";

    private static readonly OptionsIA Options = new(new Uri("https://albert.test/v1"), "gemma-4-31b-it", "cle-" + "essai");

    private readonly JournalEssai _journal = new();

    private static ContexteTour Contexte() =>
        new(
            "Message " + Temoin,
            ListeImmuable<Echange>.De(new[] { new Echange(AuteurEchange.Agent, "Historique " + Temoin, Essais.T0) }),
            ListeImmuable<EtatRubrique>.De(new[] { new EtatRubrique("application", "Application ou service concerné", true, null, null) }),
            ListeImmuable<string>.De(new[] { "application" }),
            "application",
            ListeImmuable<string>.De(new[] { "application" }))
        {
            Documents = ListeImmuable<DocumentExtrait>.De(new[]
            {
                new DocumentExtrait("besoin.txt", FormatDocument.Txt, 28, new string('A', 64), "Document " + Temoin, 28),
            }),
        };

    /// <summary>Échecs d'un serveur qui recopie l'entrée : formes OpenAI, vLLM et FastAPI, classées ou non.</summary>
    public static TheoryData<int, string> Echecs() => new()
    {
        { 500, "{\"error\":{\"message\":\"Entrée refusée : TEMOIN CONFIDENTIEL\",\"type\":\"server_error\",\"code\":null}}" },
        { 400, "{\"object\":\"error\",\"message\":\"TEMOIN CONFIDENTIEL\",\"type\":\"BadRequestError\",\"code\":400}" },
        { 422, "{\"detail\":[{\"msg\":\"Field required\",\"input\":\"TEMOIN CONFIDENTIEL\"}]}" },
        { 502, "TEMOIN CONFIDENTIEL" },
        { 429, "{\"detail\":\"10 requests per day exceeded TEMOIN CONFIDENTIEL\"}" },
    };

    private static FauxFournisseurIA Fournisseur(int statut, string corps) =>
        new(() => FauxFournisseurIA.Reponse((HttpStatusCode)statut, corps));

    /// <summary>Appel en panne, journalisé comme par la route ; le statut reste lisible, le témoin jamais.</summary>
    private async Task VerifierPanne(Func<Task> appel, string statutAttendu)
    {
        var panne = await Record.ExceptionAsync(appel);

        Assert.NotNull(panne);
        _journal.LogError(panne, "Panne pendant {Methode} {Chemin}.", "POST", "/api/fiches");
        Assert.Contains(statutAttendu, _journal.Complet[^1]);
        Assert.All(_journal.Complet, ecriture => Assert.DoesNotContain(Temoin, ecriture));
    }

    [Theory]
    [MemberData(nameof(Echecs))]
    public async Task Assistant_en_echec(int statut, string corps)
    {
        var faux = Fournisseur(statut, corps);
        using var assistant = AssistantIAAlbert.Creer(Options, faux, (_, _) => Task.CompletedTask, _journal);

        await VerifierPanne(async () => await assistant.Repondre(Contexte(), Essais.Annulation), $"HTTP {statut}");
        Assert.Contains("Document " + Temoin, Assert.Single(faux.Requetes).Corps!);
    }

    [Theory]
    [MemberData(nameof(Echecs))]
    public async Task Classifieur_en_echec(int statut, string corps)
    {
        var faux = Fournisseur(statut, corps);
        using var classifieur = ClassifieurDemandeIA.Creer(Options, "Consignes d'essai.", faux, (_, _) => Task.CompletedTask, _journal);

        await VerifierPanne(async () => await classifieur.Classer("Demande " + Temoin, Essais.Annulation), $"HTTP {statut}");
        Assert.Contains("Demande " + Temoin, Assert.Single(faux.Requetes).Corps!);
        Assert.Equal(2, _journal.Complet.Count);
    }

    [Theory]
    [MemberData(nameof(Echecs))]
    public async Task Dictee_en_echec(int statut, string corps)
    {
        using var transcripteur = TranscripteurWhisper.Creer(Options, "whisper-large-v3", Fournisseur(statut, corps), (_, _) => Task.CompletedTask);

        await VerifierPanne(async () => await transcripteur.Transcrire(new byte[44], Essais.Annulation), $"HTTP {statut}");
    }

    [Fact]
    public async Task Dictee_reponse_illisible()
    {
        using var transcripteur = TranscripteurWhisper.Creer(Options, "whisper-large-v3", Fournisseur(200, "{\"texte\":\"" + Temoin + "\"}"));

        await VerifierPanne(async () => await transcripteur.Transcrire(new byte[44], Essais.Annulation), "réponse sans champ « text »");
    }

    [Fact]
    public async Task Reponses_vides_de_l_assistant()
    {
        var faux = new FauxFournisseurIA(() => FauxFournisseurIA.Completion(null), () => FauxFournisseurIA.Completion(" "));
        using var assistant = AssistantIAAlbert.Creer(Options, faux, (_, _) => Task.CompletedTask, _journal);

        await VerifierPanne(async () => await assistant.Repondre(Contexte(), Essais.Annulation), AssistantIAAlbert.MessageReponsesVides);
        Assert.Contains("Document " + Temoin, faux.Requetes[0].Corps!);
        Assert.Equal(3, _journal.Complet.Count);
    }

    /// <summary>Un échec non classé garde son statut et reste une panne technique pour la route (503 inchangé).</summary>
    [Fact]
    public async Task Echec_non_classe_statut_garde_classe_inconnue()
    {
        using var client = new HttpClient(new GestionnaireCorpsRequete(_journal) { InnerHandler = Fournisseur(400, "{\"code\":\"trop_long\"}") });

        var panne = await Assert.ThrowsAsync<HttpRequestException>(async () => await client.GetAsync(new Uri("https://albert.test/v1/x"), Essais.Annulation));

        Assert.Equal((HttpStatusCode?)HttpStatusCode.BadRequest, panne.StatusCode);
        Assert.Equal("IA : HTTP 400 : corps de 20 caractère(s), code « trop_long »", panne.Message);
        Assert.Null(LimiteDebit.Classer(panne));
        Assert.Empty(_journal.Ecritures);
    }
}
