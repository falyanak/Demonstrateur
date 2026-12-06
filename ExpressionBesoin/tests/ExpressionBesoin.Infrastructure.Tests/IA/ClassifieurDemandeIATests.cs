using System.Net;
using System.Text.Json;
using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain.Fiches;
using ExpressionBesoin.Infrastructure.Fiches;
using ExpressionBesoin.Infrastructure.IA;
using Microsoft.Extensions.Logging;

namespace ExpressionBesoin.Infrastructure.Tests.IA;

/// <summary>
/// Classifieur de la demande (lot T3, DEB-Q207, DEB-Q208) éprouvé SANS réseau, comme l'assistant : la requête qui part doit
/// être celle de la sonde de classement de T1 (<c>New-CorpsClassement</c>, <c>Sonde-T.psm1</c>) : modèle et température du
/// profil, consignes mesurées en message système, demande en message de l'agent, schéma strict <c>triage_demande</c> ; le
/// texte revient brut. Panne : exception, après un avertissement au journal.
/// </summary>
public sealed class ClassifieurDemandeIATests
{
    private const string Reponse = "{\"categorie\":\"materiel\",\"perimetre\":\"oui\",\"justification\":\"« un écran »\"}";

    private const string Demande = "Il me faudrait un deuxième écran pour mon poste.";

    /// <summary>Profil Albert (température 0,1, sans plafond de jetons). Fausse clé par concaténation (règles §13).</summary>
    private static readonly OptionsIA Profil =
        new(new Uri("https://albert.test/v1"), "gemma-essai", "cle-" + "essai") { Temperature = 0.1f, ModeleTranscription = "whisper-essai" };

    private static readonly OptionsIA ProfilClaude =
        new(new Uri("https://anthropic.test/v1"), "claude-essai", "cle-" + "claude") { JetonsMax = 4096 };

    private static readonly string Consignes = RessourcesTriage.Texte(RessourcesTriage.NomConsignes);

    private readonly List<TimeSpan> _attentes = [];

    private readonly JournalEssai _journal = new();

    private ClassifieurDemandeIA Classifieur(FauxFournisseurIA faux, OptionsIA? profil = null) =>
        ClassifieurDemandeIA.Creer(
            profil ?? Profil,
            Consignes,
            faux,
            (attente, _) =>
            {
                _attentes.Add(attente);
                return Task.CompletedTask;
            },
            _journal);

    private static string Texte(JsonElement contenu) =>
        contenu.ValueKind == JsonValueKind.String
            ? contenu.GetString()!
            : string.Concat(contenu.EnumerateArray().Select(partie => partie.GetProperty("text").GetString()));

    private static int? Jetons(JsonElement racine) =>
        racine.TryGetProperty("max_completion_tokens", out var plafond) || racine.TryGetProperty("max_tokens", out plafond)
            ? plafond.GetInt32()
            : null;

    private bool PanneJournalisee() =>
        _journal.Ecritures.Any(ecriture => ecriture.Niveau == LogLevel.Warning && ecriture.Message == ClassifieurDemandeIA.MessagePanne);

    [Fact]
    public async Task Requete_de_la_sonde_et_texte_rendu_tel_quel()
    {
        var faux = new FauxFournisseurIA(() => FauxFournisseurIA.Completion(Reponse));
        using var classifieur = Classifieur(faux);

        Assert.Equal(Reponse, await classifieur.Classer(Demande, Essais.Annulation));

        var requete = Assert.Single(faux.Requetes);
        Assert.Equal(HttpMethod.Post, requete.Methode);
        Assert.Equal(new Uri("https://albert.test/v1/chat/completions"), requete.Adresse);
        Assert.Equal("Bearer cle-essai", requete.Autorisation);
        using var corps = JsonDocument.Parse(requete.Corps!);
        var racine = corps.RootElement;
        Assert.Equal("gemma-essai", racine.GetProperty("model").GetString());
        Assert.Equal(0.1, racine.GetProperty("temperature").GetDouble(), 3);
        Assert.Null(Jetons(racine));
        Assert.Equal(
            new[] { ("system", Consignes), ("user", Demande) },
            racine.GetProperty("messages").EnumerateArray()
                .Select(message => (message.GetProperty("role").GetString()!, Texte(message.GetProperty("content"))))
                .ToArray());
        var format = racine.GetProperty("response_format");
        Assert.Equal("json_schema", format.GetProperty("type").GetString());
        var schema = format.GetProperty("json_schema");
        Assert.Equal(("triage_demande", true), (schema.GetProperty("name").GetString(), schema.GetProperty("strict").GetBoolean()));
        var proprietes = schema.GetProperty("schema").GetProperty("properties");
        Assert.Equal(
            new[] { "categorie", "perimetre", "nature", "justification" },
            proprietes.EnumerateObject().Select(propriete => propriete.Name).ToArray());
        Assert.Equal(
            new[] { "assistancePoste", "comptesAcces", "materiel", "applications", "reseauTelephonie", "exploitation", "developpement", "aucune" },
            proprietes.GetProperty("categorie").GetProperty("enum").EnumerateArray().Select(code => code.GetString()!).ToArray());
        Assert.Equal(
            new[] { "oui", "non", "incertain" },
            proprietes.GetProperty("perimetre").GetProperty("enum").EnumerateArray().Select(code => code.GetString()!).ToArray());
        Assert.Equal(
            new[] { "incident", "demande" },
            proprietes.GetProperty("nature").GetProperty("enum").EnumerateArray().Select(code => code.GetString()!).ToArray());
        Assert.False(schema.GetProperty("schema").GetProperty("additionalProperties").GetBoolean());
        Assert.Empty(_attentes);
        Assert.Empty(_journal.Ecritures);
    }

    /// <summary>Le texte rendu se lit par le Domaine (<see cref="Triage.Lire"/>) : périmètre et catégorie.</summary>
    [Fact]
    public async Task Reponse_lue_par_le_domaine()
    {
        var faux = new FauxFournisseurIA(() => FauxFournisseurIA.Completion(Reponse));
        using var classifieur = Classifieur(faux);

        var lu = Essais.Valeur(Triage.Lire(await classifieur.Classer(Demande, Essais.Annulation)));

        Assert.Equal(new ClassementDemande(Perimetre.Oui, Categorie.Materiel), lu);
    }

    [Fact]
    public async Task Profil_sans_temperature_avec_plafond_de_jetons()
    {
        var faux = new FauxFournisseurIA(() => FauxFournisseurIA.Completion(Reponse));
        using var classifieur = Classifieur(faux, ProfilClaude);

        Assert.Equal(Reponse, await classifieur.Classer(Demande, Essais.Annulation));

        using var corps = JsonDocument.Parse(Assert.Single(faux.Requetes).Corps!);
        var racine = corps.RootElement;
        Assert.Equal("claude-essai", racine.GetProperty("model").GetString());
        Assert.False(racine.TryGetProperty("temperature", out _));
        Assert.Equal(4096, Jetons(racine));
    }

    /// <summary>Une réponse vide n'est PAS redemandée (DEB-Q208) : panne, journalisée, le tour passe en mode dégradé.</summary>
    [Fact]
    public async Task Reponse_vide_panne_sans_nouvel_appel()
    {
        var faux = new FauxFournisseurIA(() => FauxFournisseurIA.Completion("  "));
        using var classifieur = Classifieur(faux);

        var panne = await Assert.ThrowsAsync<InvalidOperationException>(async () => await classifieur.Classer(Demande, Essais.Annulation));

        Assert.Equal(ClassifieurDemandeIA.MessageReponseVide, panne.Message);
        Assert.Single(faux.Requetes);
        Assert.True(PanneJournalisee());
    }

    [Fact]
    public async Task Erreur_du_serveur_panne_journalisee()
    {
        var faux = new FauxFournisseurIA(() => FauxFournisseurIA.Reponse(HttpStatusCode.InternalServerError, "{\"detail\":\"erreur\"}"));
        using var classifieur = Classifieur(faux);

        Assert.NotNull(await Record.ExceptionAsync(async () => await classifieur.Classer(Demande, Essais.Annulation)));
        Assert.Single(faux.Requetes);
        Assert.True(PanneJournalisee());
    }

    [Fact]
    public async Task Limite_par_minute_un_nouvel_essai_par_la_chaine_commune()
    {
        var faux = new FauxFournisseurIA(
            () => FauxFournisseurIA.Reponse(HttpStatusCode.TooManyRequests, FauxFournisseurIA.LimiteMinute, TimeSpan.FromSeconds(2)),
            () => FauxFournisseurIA.Completion(Reponse));
        using var classifieur = Classifieur(faux);

        Assert.Equal(Reponse, await classifieur.Classer(Demande, Essais.Annulation));

        Assert.Equal(new[] { TimeSpan.FromSeconds(2) }, _attentes);
        Assert.Equal(2, faux.Requetes.Count);
    }

    [Fact]
    public async Task Sans_journal_la_panne_leve_quand_meme()
    {
        var faux = new FauxFournisseurIA(() => FauxFournisseurIA.Reponse(HttpStatusCode.InternalServerError, "{\"detail\":\"erreur\"}"));
        using var classifieur = ClassifieurDemandeIA.Creer(Profil, Consignes, faux);

        Assert.NotNull(await Record.ExceptionAsync(async () => await classifieur.Classer(Demande, Essais.Annulation)));
    }

    /// <summary>Transport partagé (lot G1, DEB-Q242) : libérer un classifieur ne libère pas le transport.</summary>
    [Fact]
    public async Task Transport_partage_jamais_libere()
    {
        var faux = new FauxFournisseurIA(() => FauxFournisseurIA.Completion(Reponse), () => FauxFournisseurIA.Completion(Reponse));
        using (var premier = ClassifieurDemandeIA.Creer(Profil, Consignes, faux))
        {
            Assert.Equal(Reponse, await premier.Classer(Demande, Essais.Annulation));
        }

        using var second = ClassifieurDemandeIA.Creer(Profil, Consignes, faux);

        Assert.Equal(Reponse, await second.Classer(Demande, Essais.Annulation));
        Assert.Equal((false, 2), (faux.Libere, faux.Requetes.Count));
    }

    [Fact]
    public void Delai_propre_et_options_neuves_a_chaque_appel()
    {
        var options = ClassifieurDemandeIA.OptionsClassement(Profil);
        var claude = ClassifieurDemandeIA.OptionsClassement(ProfilClaude);

        Assert.Equal(TimeSpan.FromSeconds(30), ClassifieurDemandeIA.Delai);
        Assert.NotSame(options, ClassifieurDemandeIA.OptionsClassement(Profil));
        Assert.Equal(((float?)0.1f, (int?)null), (options.Temperature, options.MaxOutputTokens));
        Assert.Equal(((float?)null, (int?)4096), (claude.Temperature, claude.MaxOutputTokens));
        Assert.Equal(true, options.AdditionalProperties![AssistantIAAlbert.CleStrict]);
    }

    /// <summary>Panne = toute exception, délai dépassé compris, sauf l'annulation de la requête elle-même (DEB-Q205).</summary>
    [Theory]
    [InlineData("autre", false, true)]
    [InlineData("autre", true, true)]
    [InlineData("annulation", false, true)]
    [InlineData("annulation", true, false)]
    public void Panne_sauf_annulation_de_la_requete(string exception, bool annulee, bool panne)
    {
        using var source = new CancellationTokenSource();
        if (annulee)
        {
            source.Cancel();
        }

        Exception levee = exception == "annulation" ? new OperationCanceledException() : new HttpRequestException("essai");
        Assert.Equal(panne, ClassifieurDemandeIA.EstPanne(levee, source.Token));
    }

    /// <summary>
    /// Schéma de la réponse : texte compact de la sonde de T1 (<c>ConvertTo-Json -Compress</c> de <c>New-CorpsClassement</c>),
    /// plus <c>nature</c> après le périmètre (lot U3, forme de <c>New-CorpsClassementU</c>, DEB-Q280 ; à comparer au module
    /// de la sonde sur le poste), écrit à la main, jamais tiré du code testé.
    /// </summary>
    [Fact]
    public void Schema_identique_a_celui_de_la_sonde()
    {
        const string Sonde =
            "{\"type\":\"object\",\"additionalProperties\":false,\"required\":[\"categorie\",\"perimetre\",\"nature\",\"justification\"],"
            + "\"properties\":{\"categorie\":{\"type\":\"string\",\"enum\":[\"assistancePoste\",\"comptesAcces\",\"materiel\","
            + "\"applications\",\"reseauTelephonie\",\"exploitation\",\"developpement\",\"aucune\"]},"
            + "\"perimetre\":{\"type\":\"string\",\"enum\":[\"oui\",\"non\",\"incertain\"]},"
            + "\"nature\":{\"type\":\"string\",\"enum\":[\"incident\",\"demande\"]},"
            + "\"justification\":{\"type\":\"string\"}}}";

        Assert.Equal(Sonde, PromptTriage.SchemaJson);
        Assert.Equal(("triage_demande", "aucune"), (PromptTriage.NomSchema, PromptTriage.Aucune));
        Assert.Equal(JsonValueKind.Object, PromptTriage.Schema.ValueKind);
    }

    [Fact]
    public async Task Classifieur_scenarise_dans_le_perimetre_developpement()
    {
        var classifieur = new ClassifieurDemandeScenarise();

        var lu = Essais.Valeur(Triage.Lire(await classifieur.Classer(Demande, Essais.Annulation)));

        Assert.Equal(new ClassementDemande(Perimetre.Oui, Categorie.Developpement), lu);
    }

    [Fact]
    public void Classifieur_scenarise_annulation_levee()
    {
        using var source = new CancellationTokenSource();
        source.Cancel();
        var classifieur = new ClassifieurDemandeScenarise();

        Assert.Throws<OperationCanceledException>(() => { _ = classifieur.Classer(Demande, source.Token); });
    }
}
