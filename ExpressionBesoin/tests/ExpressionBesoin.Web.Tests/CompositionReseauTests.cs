using ExpressionBesoin.Domain;
using ExpressionBesoin.Infrastructure.Reseau;
using ExpressionBesoin.Web.Hebergement;
using Microsoft.Extensions.Configuration;

namespace ExpressionBesoin.Web.Tests;

/// <summary>
/// Proxy sortant par environnement (lot G1, DEB-Q241, DEB-Q245) : table de vérité de la lecture PURE
/// <see cref="CompositionReseau.Lire"/> sur des paires (clé relative à <c>Reseau:Proxy</c>, valeur), puis lecture de la
/// configuration (<see cref="CompositionReseau.Reglage"/>). Aucun message ne cite l'adresse.
/// </summary>
public sealed class CompositionReseauTests
{
    private const string Adresse = "http://proxy.interne.fr:3128";

    /// <summary>Faux mot de passe construit par concaténation : une archive ne le masque pas (règles §13).</summary>
    private static readonly string MotDePasse = "mot" + "depasse";

    private static Resultat<ReglageProxy> Lire(params (string Cle, string? Valeur)[] cles) =>
        CompositionReseau.Lire(cles.Select(cle => KeyValuePair.Create(cle.Cle, cle.Valeur)));

    private static ReglageProxy Reglage(params (string Cle, string? Valeur)[] cles) =>
        Lire(cles).Match(reglage => reglage, refus => throw new InvalidOperationException(refus.Message));

    private static Refus Refuse(params (string Cle, string? Valeur)[] cles) =>
        Lire(cles).Match(_ => throw new InvalidOperationException("Refus attendu."), refus => refus);

    /// <summary>Contournements en <see cref="ListeImmuable{T}"/> : égalité élément par élément dans un tuple.</summary>
    private static (ModeProxy, Uri?, ListeImmuable<string>, IdentifiantsProxy) Decrire(ReglageProxy reglage) =>
        (reglage.Mode, reglage.Adresse, reglage.Contournements, reglage.Identifiants);

    private static ListeImmuable<string> Motifs(params string[] motifs) => ListeImmuable<string>.De(motifs);

    [Theory]
    [InlineData("Systeme")]
    [InlineData(" systeme ")]
    [InlineData("SYSTEME")]
    public void Mode_systeme(string mode) =>
        Assert.Same(ReglageProxy.Systeme, Reglage(("Mode", mode)));

    [Fact]
    public void Mode_aucun() =>
        Assert.Same(ReglageProxy.Aucun, Reglage(("Mode", "Aucun")));

    /// <summary>Une valeur nulle est un nœud intermédiaire ou une clé absente : ignorée.</summary>
    [Fact]
    public void Valeur_nulle_ignoree() =>
        Assert.Same(ReglageProxy.Systeme, Reglage(("Mode", "Systeme"), ("Adresse", null), ("Contournements", null), ("Identifiants", null)));

    [Fact]
    public void Mode_explicite_complet()
    {
        var reglage = Reglage(
            ("Mode", "Explicite"),
            ("Adresse", " " + Adresse + " "),
            ("Contournements", null),
            ("Contournements:0", " Intranet.Interne.fr "),
            ("Contournements:1", "*.local.fr"),
            ("Identifiants", "Pool"));

        Assert.Equal(
            (ModeProxy.Explicite, (Uri?)new Uri(Adresse), Motifs("intranet.interne.fr", "*.local.fr"), IdentifiantsProxy.Pool),
            Decrire(reglage));
    }

    [Fact]
    public void Mode_explicite_https_sans_identifiants_ni_contournement()
    {
        var reglage = Reglage(("mode", "explicite"), ("ADRESSE", "https://proxy.interne.fr:8443/"), ("identifiants", " aucun "));

        Assert.Equal(
            (ModeProxy.Explicite, (Uri?)new Uri("https://proxy.interne.fr:8443/"), Motifs(), IdentifiantsProxy.Aucun),
            Decrire(reglage));
    }

    /// <summary>Contournements dans l'ordre NUMÉRIQUE des rangs (10 après 2), quel que soit l'ordre des clés reçues.</summary>
    [Fact]
    public void Contournements_dans_l_ordre_des_rangs()
    {
        var reglage = Reglage(
            ("Contournements:10", "c.fr"),
            ("contournements:2", "b.fr"),
            ("Mode", "Explicite"),
            ("Contournements:0", "a.fr"),
            ("Adresse", Adresse),
            ("Identifiants", "Pool"));

        Assert.Equal(new[] { "a.fr", "b.fr", "c.fr" }, reglage.Contournements.ToArray());
    }

    /// <summary>Liste vide écrite <c>"Contournements": ""</c> (ou blanche) : aucun contournement.</summary>
    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Liste_de_contournements_vide(string vide) =>
        Assert.Empty(Reglage(("Mode", "Explicite"), ("Adresse", Adresse), ("Identifiants", "Pool"), ("Contournements", vide)).Contournements);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Direct")]
    [InlineData("1")]
    [InlineData("Systeme;Explicite")]
    public void Mode_absent_ou_inconnu(string? mode)
    {
        var refus = mode is null ? Refuse() : Refuse(("Mode", mode));

        Assert.Equal(
            new Refus(
                "reseau.modeInvalide",
                $"Configuration Reseau:Proxy:Mode : Systeme, Aucun ou Explicite attendu (reçu « {mode} ») ; voir appsettings.{{environnement}}.json."),
            refus);
    }

    [Theory]
    [InlineData("Adress")]
    [InlineData("Contournements:a")]
    [InlineData("Contournements:")]
    [InlineData("Contournements:-1")]
    [InlineData("Proxy")]
    public void Cle_inconnue(string cle) =>
        Assert.Equal(
            new Refus("reseau.cleInconnue", $"Configuration Reseau:Proxy:{cle} : clé inconnue ; clés attendues : Mode, Adresse, Contournements, Identifiants."),
            Refuse(("Mode", "Systeme"), (cle, "x")));

    [Fact]
    public void Contournements_en_texte_au_lieu_d_une_liste() =>
        Assert.Equal(
            new Refus("reseau.contournementsInvalides", "Configuration Reseau:Proxy:Contournements : liste de motifs d'hôte attendue (Contournements:0, Contournements:1…)."),
            Refuse(("Mode", "Explicite"), ("Adresse", Adresse), ("Identifiants", "Pool"), ("Contournements", "intranet.interne.fr")));

    /// <summary>Clé du mode explicite dans un autre mode : arrêt, pour qu'une adresse posée sur un serveur ne soit pas ignorée.</summary>
    [Theory]
    [InlineData("Systeme", "Adresse", Adresse, "Adresse")]
    [InlineData("Aucun", "Identifiants", "Pool", "Identifiants")]
    [InlineData("Systeme", "Contournements:0", "a.fr", "Contournements")]
    public void Cle_sans_objet_hors_mode_explicite(string mode, string cle, string valeur, string nommee)
    {
        var refus = Refuse(("Mode", mode), (cle, valeur));

        Assert.Equal(
            new Refus(
                "reseau.cleSansObjet",
                $"Configuration Reseau:Proxy:{nommee} : sans objet en mode {mode} (seulement en mode Explicite) : la retirer, ou Mode = Explicite."),
            refus);
        Assert.DoesNotContain(Adresse, refus.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Adresse_absente_nomme_la_variable(string? adresse) =>
        Assert.Equal(
            new Refus(
                "reseau.adresseAbsente",
                "Configuration Reseau:Proxy:Adresse : adresse http(s) absolue du proxy attendue, posée sur le serveur dans le fichier "
                + "des secrets (Hebergement:FichierSecrets) ou par la variable d'environnement Reseau__Proxy__Adresse du pool (jamais "
                + "dans un fichier versionné, DEB-Q245, DEB-Q299)."),
            Refuse(("Mode", "Explicite"), ("Adresse", adresse), ("Identifiants", "Pool")));

    [Theory]
    [InlineData("proxy.interne.fr:3128")]
    [InlineData("proxy.interne.fr")]
    [InlineData("ftp://proxy.interne.fr:21")]
    [InlineData("socks5://proxy.interne.fr:1080")]
    [InlineData("http://proxy.interne.fr:3128/chemin")]
    [InlineData("http://proxy.interne.fr:3128/?a=1")]
    [InlineData("http://proxy.interne.fr:3128/#ancre")]
    [InlineData(@"C:\proxy")]
    public void Adresse_invalide_jamais_citee(string adresse)
    {
        var refus = Refuse(("Mode", "Explicite"), ("Adresse", adresse), ("Identifiants", "Pool"));

        Assert.Equal(
            new Refus(
                "reseau.adresseInvalide",
                "Configuration Reseau:Proxy:Adresse : adresse http(s) absolue du proxy attendue, sans chemin (valeur non citée) ; voir la "
                + "variable Reseau__Proxy__Adresse."),
            refus);
        Assert.DoesNotContain("proxy.interne", refus.Message);
    }

    /// <summary>Aucun mot de passe dans un fichier ni dans une variable (DEB-Q241) : l'adresse ne porte aucun compte.</summary>
    [Theory]
    [InlineData("compte")]
    [InlineData("compte:")]
    [InlineData("compte:{0}")]
    public void Adresse_avec_compte_refusee_sans_la_citer(string compte)
    {
        var refus = Refuse(("Mode", "Explicite"), ("Adresse", $"http://{string.Format(compte, MotDePasse)}@proxy.interne.fr:3128"), ("Identifiants", "Pool"));

        Assert.Equal(
            new Refus(
                "reseau.adresseAvecCompte",
                "Configuration Reseau:Proxy:Adresse : aucun compte dans l'adresse du proxy (valeur non citée) : Identifiants = Pool, identité "
                + "qui exécute le site."),
            refus);
        Assert.DoesNotContain(MotDePasse, refus.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Windows")]
    [InlineData("Pool;Aucun")]
    public void Identifiants_absents_ou_inconnus(string? identifiants) =>
        Assert.Equal(
            new Refus(
                "reseau.identifiantsInvalides",
                $"Configuration Reseau:Proxy:Identifiants : Pool (identité qui exécute le site) ou Aucun attendu (reçu « {identifiants} »)."),
            Refuse(("Mode", "Explicite"), ("Adresse", Adresse), ("Identifiants", identifiants)));

    [Theory]
    [InlineData("a_b.fr")]
    [InlineData("*")]
    [InlineData("http://a.fr")]
    public void Motif_invalide_nomme_son_rang(string motif) =>
        Assert.Equal(
            new Refus(
                "reseau.motifInvalide",
                "Configuration Reseau:Proxy:Contournements:1 : motif d'hôte attendu : nom exact (intranet.interne.fr) ou suffixe "
                + $"(*.interne.fr), lettres, chiffres, « - » et « . » (reçu « {motif} »)."),
            Refuse(("Mode", "Explicite"), ("Adresse", Adresse), ("Identifiants", "Pool"), ("Contournements:0", "a.fr"), ("Contournements:1", motif)));

    /// <summary>Lecture de la configuration finale : section imbriquée, liste en clés numérotées, comme un fichier JSON.</summary>
    [Fact]
    public void Reglage_lu_dans_la_configuration()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Reseau:Proxy:Mode"] = "Explicite",
            ["Reseau:Proxy:Adresse"] = Adresse,
            ["Reseau:Proxy:Identifiants"] = "Pool",
            ["Reseau:Proxy:Contournements:0"] = "intranet.interne.fr",
            ["Reseau:Autre"] = "sans effet",
        }).Build();

        Assert.Equal(
            (ModeProxy.Explicite, (Uri?)new Uri(Adresse), Motifs("intranet.interne.fr"), IdentifiantsProxy.Pool),
            Decrire(CompositionReseau.Reglage(configuration)));
    }

    [Fact]
    public void Reglage_absent_arret_explicite()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["IA:Profil"] = "Albert" }).Build();

        var exception = Assert.Throws<InvalidOperationException>(() => CompositionReseau.Reglage(configuration));

        Assert.Equal(
            "Configuration Reseau:Proxy:Mode : Systeme, Aucun ou Explicite attendu (reçu «  ») ; voir appsettings.{environnement}.json.",
            exception.Message);
    }

    [Fact]
    public void Cles_de_configuration() =>
        Assert.Equal(
            new[] { "Reseau:Proxy", "Mode", "Adresse", "Contournements", "Identifiants", "Systeme", "Aucun", "Explicite", "Pool", "Reseau__Proxy__Adresse" },
            new[]
            {
                CompositionReseau.CleSection, CompositionReseau.Mode, CompositionReseau.Adresse, CompositionReseau.Contournements,
                CompositionReseau.Identifiants, CompositionReseau.Systeme, CompositionReseau.Aucun, CompositionReseau.Explicite,
                CompositionReseau.Pool, CompositionReseau.VariableAdresse,
            });
}
