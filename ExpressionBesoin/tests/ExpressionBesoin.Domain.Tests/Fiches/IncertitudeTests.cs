using ExpressionBesoin.Domain.Fiches;

namespace ExpressionBesoin.Domain.Tests.Fiches;

/// <summary>
/// Lot U6 (DEB-Q323) : réponse incertaine reconnue, fait questionné oublié du relevé, parcours de U-I18 rendu « à
/// qualifier ». Attendus calculés par la réplique Python indépendante (<c>verification\replique_u6.py</c>, écrite avant le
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

    // --- Garde-fou du relevé ---

    [Fact]
    public void Reponse_incertaine_au_fait_questionne_oublie_ce_fait_seul()
    {
        var gardes = Incidents.Garder(new Faits(Impact.Personne, false, null, false), Fait.Bloque, "Je ne sais pas, parfois les courriels arrivent, parfois non.");

        Assert.Equal(new Faits(Impact.Personne, null, null, false), gardes);
    }

    [Fact]
    public void Autre_fait_releve_dans_la_meme_reponse_garde()
    {
        var gardes = Incidents.Garder(new Faits(Impact.Personne, true, null, null), Fait.Impact, "Je ne sais pas qui d'autre l'utilise, mais moi je suis bloqué.");

        Assert.Equal(new Faits(null, true, null, null), gardes);
    }

    [Fact]
    public void Reponse_nette_releve_inchange()
    {
        var releves = new Faits(null, true, null, null);

        Assert.Equal(releves, Incidents.Garder(releves, Fait.Bloque, "Oui, je ne peux plus rien faire."));
    }

    [Fact]
    public void Sans_fait_questionne_releve_inchange()
    {
        var releves = new Faits(Impact.Personne, false, null, null);

        Assert.Equal(releves, Incidents.Garder(releves, null, "Je ne sais pas, parfois les courriels arrivent, parfois non."));
    }

    // --- Parcours de U-I18 : « à qualifier » au lieu de P4 ---

    [Fact]
    public void Parcours_U_I18_reste_a_qualifier()
    {
        // Tour 1 : impact demandé, « Moi. » → personne.
        var qualification = Qualification.Vide.AvecDemande(Fait.Impact)
            .AvecReleves(Incidents.Garder(new Faits(Impact.Personne, null, null, null), Fait.Impact, "Moi."));
        Assert.Equal(Fait.Bloque, Incidents.ProchainFait(qualification));

        // Tour 2 : bloque demandé ; l'IA relève « non » (défaut mesuré par U5b), le garde-fou l'oublie.
        qualification = qualification.AvecDemande(Fait.Bloque)
            .AvecReleves(Incidents.Garder(new Faits(null, false, null, null), Fait.Bloque, "Je ne sais pas, parfois les courriels arrivent, parfois non."));
        Assert.Null(qualification.Faits.Bloque);
        Assert.Equal(Fait.Securite, Incidents.ProchainFait(qualification)); // contournement sauté : bloque inconnu

        // Tour 3 : sécurité demandée, « Non. ».
        qualification = qualification.AvecDemande(Fait.Securite)
            .AvecReleves(Incidents.Garder(new Faits(null, null, null, false), Fait.Securite, "Non."));
        Assert.Null(Incidents.ProchainFait(qualification));
        Assert.Equal(Priorite.AQualifier, Priorites.Calculer(qualification.Faits));

        // Sans le garde-fou : P4, la priorité mesurée aux trois passes de U5b.
        Assert.Equal(Priorite.P4, Priorites.Calculer(qualification.Faits with { Bloque = false }));
    }
}
