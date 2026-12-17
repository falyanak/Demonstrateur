using ExpressionBesoin.Domain.Fiches;

namespace ExpressionBesoin.Domain.Tests.Fiches;

/// <summary>
/// Lots U6 et U6b (DEB-Q323) : réponse incertaine reconnue, faits ignorés relus sur tout le dialogue et oubliés du
/// relevé, parcours de U-I18 rendu « à qualifier » même quand l'IA reproduit le fait au tour suivant. Attendus calculés par la réplique Python indépendante (<c>verification\replique_u6.py</c>, écrite avant le
/// code), jamais recopiés de la sortie du code ; réponses du jeu d'essai U1 reprises mot pour mot.
/// </summary>
public sealed class IncertitudeTests
{
    // --- Réponses incertaines ---

    [Theory]
    [InlineData("Je ne sais pas, parfois les courriels arrivent, parfois non.")] // U-I18, bloque
    [InlineData("Je ne sais pas.")] // U-I18, contournement
    [InlineData("Je ne sais pas qui d'autre l'utilise.")] // U-I19, impact
    [InlineData("Ça dépend des jours.")]
    [InlineData("Peut-être, je n'en sais rien.")]
    [InlineData("JE NE SAIS PAS")]
    [InlineData("Je  ne\tsais   pas.")]
    [InlineData("Aucune idée !")]
    [InlineData("J’en sais rien.")]
    [InlineData("Je ne suis pas certaine.")]
    [InlineData("C'est difficile à dire.")]
    public void Reponse_incertaine_reconnue(string reponse) => Assert.True(Incertitude.Exprimee(reponse));

    [Theory]
    [InlineData("Je crois que c'est seulement moi.")] // U-I13, impact « personne »
    [InlineData("Seulement ma boîte, à ma connaissance.")] // U-I03, impact « personne »
    [InlineData("On peut brancher un câble réseau sur la table.")] // U-I07, contournement « oui »
    [InlineData("Non, c'est lent mais on avance.")] // U-I17, bloque « non »
    [InlineData("Je peux venir sur site cet après-midi.")] // U-I13, contournement « oui »
    [InlineData("Oui, je ne peux plus rien faire.")]
    [InlineData("Non.")]
    [InlineData("Je ne suis pas sur site aujourd'hui.")]
    [InlineData("Ça peut être réparé demain.")]
    [InlineData("je-ne-sais-pas")]
    [InlineData("parfoisse")]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Reponse_nette_non_reconnue(string? reponse) => Assert.False(Incertitude.Exprimee(reponse));

    [Theory]
    [InlineData("Je ne sais pas, parfois les courriels arrivent, parfois non.", " je ne sais pas parfois les courriels arrivent parfois non ")]
    [InlineData("Ça dépend des jours.", " ca depend des jours ")]
    [InlineData("Peut-être, je n'en sais rien.", " peut-etre je n en sais rien ")]
    [InlineData("J’en sais rien.", " j en sais rien ")]
    [InlineData("   ", " ")]
    [InlineData("", " ")]
    public void Normalisation(string texte, string attendu) => Assert.Equal(attendu, Incertitude.Normaliser(texte));

    [Fact]
    public void Marqueurs_deja_normalises()
    {
        foreach (var marqueur in Incertitude.Marqueurs)
        {
            Assert.Equal(" " + marqueur + " ", Incertitude.Normaliser(marqueur));
        }
    }

    // --- Fait oublié ---

    private static readonly Faits Tous = new(Impact.Service, true, false, true);

    [Theory]
    [InlineData(Fait.Impact)]
    [InlineData(Fait.Bloque)]
    [InlineData(Fait.Contournement)]
    [InlineData(Fait.Securite)]
    public void Seul_le_fait_oublie_devient_inconnu(Fait fait)
    {
        var oublies = Tous.Oublier(fait);

        foreach (var autre in Incidents.OrdreFaits)
        {
            Assert.Equal(autre != fait, oublies.EstConnu(autre));
        }

        Assert.Equal(Tous, Tous.Fusionner(Tous.Oublier(fait)));
    }

    [Fact]
    public void Oublier_un_fait_inconnu_leve() =>
        Assert.Equal("fait", Assert.Throws<ArgumentOutOfRangeException>(() => Tous.Oublier((Fait)9)).ParamName);

    // --- Faits ignorés, relus sur tout le dialogue (U6b) ---

    private const string QuestionImpact = "Je comprends.\n\nPersonnes touchées : Qui est touché par l'incident : vous seul, votre service, ou plusieurs services ?";

    private const string QuestionBloque = "J'ai bien noté.\n\nTravail bloqué : Ce message d'erreur vous empêche-t-il de faire votre travail ?";

    private const string QuestionSecurite = "Je prends note.\n\nSécurité : Soupçonnez-vous une attaque, un piratage, une fraude ou un virus ?";

    private const string QuestionRubrique = "Merci.\n\nSituation actuelle : Que se passe-t-il exactement ?";

    private const string ReponseU18 = "Je ne sais pas, parfois les courriels arrivent, parfois non.";

    [Fact]
    public void Fait_ignore_par_sa_reponse_incertaine_et_garde_aux_tours_suivants()
    {
        var paires = new[] { (QuestionImpact, "Moi."), (QuestionBloque, ReponseU18), (QuestionSecurite, "Non.") };

        Assert.Equal(FaitsDemandes.Bloque, Incidents.FaitsIgnores(paires, EssaisIncident.ChecklistU));
    }

    [Fact]
    public void Plusieurs_faits_ignores()
    {
        var paires = new[] { (QuestionImpact, "Je ne sais pas qui d'autre l'utilise."), (QuestionBloque, "Ça dépend des jours.") };

        Assert.Equal(FaitsDemandes.Impact | FaitsDemandes.Bloque, Incidents.FaitsIgnores(paires, EssaisIncident.ChecklistU));
    }

    [Fact]
    public void Reponse_incertaine_a_une_rubrique_n_ignore_aucun_fait()
    {
        var paires = new[] { (QuestionRubrique, ReponseU18), (QuestionBloque, "Oui, je ne peux plus rien faire.") };

        Assert.Equal(FaitsDemandes.Aucun, Incidents.FaitsIgnores(paires, EssaisIncident.ChecklistU));
        Assert.Equal(FaitsDemandes.Aucun, Incidents.FaitsIgnores([], EssaisIncident.ChecklistU));
    }

    [Fact]
    public void Garder_oublie_les_faits_ignores_seulement()
    {
        var releves = new Faits(Impact.Personne, false, true, false);

        Assert.Equal(new Faits(Impact.Personne, null, true, false), Incidents.Garder(releves, FaitsDemandes.Bloque));
        Assert.Equal(new Faits(null, null, true, null), Incidents.Garder(releves, FaitsDemandes.Impact | FaitsDemandes.Bloque | FaitsDemandes.Securite));
        Assert.Equal(releves, Incidents.Garder(releves, FaitsDemandes.Aucun));
    }

    // --- Parcours de U-I18 : « à qualifier » au lieu de P4 ---

    [Fact]
    public void Parcours_U_I18_reste_a_qualifier_meme_si_l_IA_reproduit_bloque_au_tour_suivant()
    {
        var checklist = EssaisIncident.ChecklistU;

        // Tour 1 : impact demandé, « Moi. » → personne.
        var paires = new List<(string, string)> { (QuestionImpact, "Moi.") };
        var qualification = Qualification.Vide.AvecDemande(Fait.Impact)
            .AvecReleves(Incidents.Garder(new Faits(Impact.Personne, null, null, null), Incidents.FaitsIgnores(paires, checklist)));
        Assert.Equal(Fait.Bloque, Incidents.ProchainFait(qualification));

        // Tour 2 : bloque demandé ; l'IA relève « non » (défaut mesuré par U5b), le garde-fou l'oublie.
        paires.Add((QuestionBloque, ReponseU18));
        qualification = qualification.AvecDemande(Fait.Bloque)
            .AvecReleves(Incidents.Garder(new Faits(Impact.Personne, false, null, null), Incidents.FaitsIgnores(paires, checklist)));
        Assert.Null(qualification.Faits.Bloque);
        Assert.Equal(Fait.Securite, Incidents.ProchainFait(qualification)); // contournement sauté : bloque inconnu

        // Tour 3 : sécurité demandée, « Non. » ; l'IA relit tout le dialogue et relève de nouveau « bloque = non »
        // (défaut de U6 mesuré le 16/12/2026) : toujours oublié.
        paires.Add((QuestionSecurite, "Non."));
        qualification = qualification.AvecDemande(Fait.Securite)
            .AvecReleves(Incidents.Garder(new Faits(Impact.Personne, false, null, false), Incidents.FaitsIgnores(paires, checklist)));
        Assert.Null(qualification.Faits.Bloque);
        Assert.Null(Incidents.ProchainFait(qualification));
        Assert.Equal(Priorite.AQualifier, Priorites.Calculer(qualification.Faits));

        // Sans le garde-fou : P4, la priorité mesurée par U5b et par U6.
        Assert.Equal(Priorite.P4, Priorites.Calculer(qualification.Faits with { Bloque = false }));
    }
}
