using System.Net;
using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;
using ExpressionBesoin.Infrastructure.IA;

namespace ExpressionBesoin.Infrastructure.Tests.IA;

/// <summary>
/// Pannes typées de bout en bout SANS réseau (lot K5, DEB-Q327) : la panne levée par le maillon traverse le client OpenAI
/// (assistant, classifieur) ou la dictée, et <see cref="LimiteDebit.Classer(Exception)"/> la retrouve dans l'exception
/// reçue par la route ; ni la clé ni le corps n'y figurent (lot JL1 : <see cref="JournalSansContenuTests"/>).
/// </summary>
public sealed class PannesTypeesTests
{
    /// <summary>Fausse clé construite par concaténation : une archive ne la masque pas (règles §13).</summary>
    private static readonly OptionsIA Options = new(new Uri("https://albert.test/v1"), "gemma-4-31b-it", "cle-" + "essai");

    private static readonly byte[] Wav =
        Convert.FromHexString("524946462800000057415645666D74201000000001000100803E0000007D00000200100064617461040000000000FF7F");

    private static ContexteTour Contexte() =>
        new(
            "C'est l'application SORA.",
            ListeImmuable<Echange>.De(new[] { new Echange(AuteurEchange.Agent, "Contrôle des plates-formes e-commerce", Essais.T0) }),
            ListeImmuable<EtatRubrique>.De(new[] { new EtatRubrique("application", "Application ou service concerné", true, null, null) }),
            ListeImmuable<string>.De(new[] { "application" }),
            "application",
            ListeImmuable<string>.De(new[] { "application" }));

    private static FauxFournisseurIA FournisseurQuotaDuJour() =>
        new(() => FauxFournisseurIA.Reponse(HttpStatusCode.TooManyRequests, FauxFournisseurIA.LimiteJour));

    private static void QuotaDuJourRetrouve(Exception? exception)
    {
        Assert.NotNull(exception);
        Assert.Equal((ClassePanne?)ClassePanne.QuotaJour, LimiteDebit.Classer(exception)?.Classe);
        Assert.DoesNotContain("cle-essai", exception.ToString());
    }

    /// <summary>Albert en panne (DEB-A41) : la classe traverse le client OpenAI, qui enveloppe d'ordinaire les échecs.</summary>
    [Theory]
    [InlineData(500)]
    [InlineData(502)]
    [InlineData(503)]
    [InlineData(504)]
    public async Task Panne_du_fournisseur_retrouvee_par_les_trois_adaptateurs(int statut)
    {
        FauxFournisseurIA Faux() => new(() => FauxFournisseurIA.Reponse((HttpStatusCode)statut, "<html></html>"));
        using var assistant = AssistantIAAlbert.Creer(Options, Faux(), (_, _) => Task.CompletedTask);
        using var classifieur = ClassifieurDemandeIA.Creer(Options, "Consignes d'essai.", Faux(), (_, _) => Task.CompletedTask);
        using var transcripteur = TranscripteurWhisper.Creer(Options, "whisper-large-v3", Faux(), (_, _) => Task.CompletedTask);

        Assert.Same(EchecAlbert.Fournisseur, LimiteDebit.Classer(await Record.ExceptionAsync(async () => await assistant.Repondre(Contexte(), Essais.Annulation))));
        Assert.Same(EchecAlbert.Fournisseur, LimiteDebit.Classer(await Record.ExceptionAsync(async () => await classifieur.Classer("Un deuxième écran.", Essais.Annulation))));
        Assert.Same(EchecAlbert.Fournisseur, LimiteDebit.Classer(await Record.ExceptionAsync(async () => await transcripteur.Transcrire(Wav, Essais.Annulation))));
    }

    [Fact]
    public async Task Assistant_panne_typee_a_travers_le_client_openai()
    {
        var faux = FournisseurQuotaDuJour();
        using var assistant = AssistantIAAlbert.Creer(Options, faux, (_, _) => Task.CompletedTask);

        QuotaDuJourRetrouve(await Record.ExceptionAsync(async () => await assistant.Repondre(Contexte(), Essais.Annulation)));
        Assert.Single(faux.Requetes);
    }

    [Fact]
    public async Task Classifieur_panne_typee_a_travers_le_client_openai()
    {
        var faux = FournisseurQuotaDuJour();
        using var classifieur = ClassifieurDemandeIA.Creer(Options, "Consignes d'essai.", faux, (_, _) => Task.CompletedTask);

        QuotaDuJourRetrouve(await Record.ExceptionAsync(async () => await classifieur.Classer("Un deuxième écran.", Essais.Annulation)));
        Assert.Single(faux.Requetes);
    }

    [Fact]
    public async Task Dictee_panne_typee()
    {
        var faux = FournisseurQuotaDuJour();
        using var transcripteur = TranscripteurWhisper.Creer(Options, "whisper-large-v3", faux, (_, _) => Task.CompletedTask);

        QuotaDuJourRetrouve(await Record.ExceptionAsync(async () => await transcripteur.Transcrire(Wav, Essais.Annulation)));
        Assert.Single(faux.Requetes);
    }
}
