using System.Text;
using ExpressionBesoin.Application.Documents;
using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Application.Tests.Documents;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Application.Tests.Fiches.Essais;
using static ExpressionBesoin.Application.Tests.Fiches.EssaisTriage;

namespace ExpressionBesoin.Application.Tests.Fiches;

/// <summary>
/// Lot PJ2 : coquille de l'ouverture d'une fiche par des documents (<see cref="ServiceFiches.JoindreDocuments"/>,
/// DEB-Q370, DEB-Q373, DEB-Q374, DEB-Q391 à DEB-Q396) : ce qui est lu, extrait, appelé, écrit ou non. Chaque parcours est
/// joué en réponses immédiates et différées (branches des machines asynchrones). Fichiers texte : l'extracteur ne sert
/// qu'au docx, il est imité et ses appels comptés.
/// </summary>
public sealed class ServiceFichesDocumentsTests
{
    private const string TexteBesoin = "Imprimante du 2e étage\nElle bourre souvent";

    /// <summary>Mention attendue (DEB-Q395) : 42 caractères comptés, 43 octets UTF-8 (réplique Python).</summary>
    private const string Mention = "Document joint : besoin.txt (42 caractères)";

    /// <summary>SHA-256 des 43 octets UTF-8 de <see cref="TexteBesoin"/> (réplique Python, hashlib).</summary>
    private const string ShaBesoin = "4F4062C75281473724E0EE2FDB0ABCECE544B5273FF097C967C4D6B30A9CF526";

    /// <summary>Texte reçu par le classifieur (DEB-Q409) : le document encadré ; cadre figé par <c>EnvoiDocumentsTests</c>.</summary>
    private const string BesoinEncadre =
        EncadrementDocuments.ConsigneLecture
        + "\n\n<<<DOCUMENT 1 4F4062C75281 : besoin.txt>>>\n| Imprimante du 2e étage\n| Elle bourre souvent\n<<<FIN DOCUMENT 1 4F4062C75281>>>\n\n"
        + EncadrementDocuments.Rappel
        + "\n";

    private sealed class ExtracteurCompte : IExtracteurTexte
    {
        public int Appels { get; private set; }

        public Resultat<string> Extraire(FormatDocument format, ReadOnlyMemory<byte> octets)
        {
            Appels++;
            return Resultat.Succes("Texte du docx");
        }
    }

    private sealed record Banc(
        DepotEnMemoire Depot,
        AssistantScenarise Assistant,
        ClassifieurScenarise Classifieur,
        ExtracteurCompte Extracteur,
        ServiceFiches Service);

    /// <summary>Banc avec classifieur, grille T1 et lecture des documents ; l'horloge avance de 4 s à chaque lecture.</summary>
    private static Banc Monter(bool differe, string classement, params string[] reponses)
    {
        var depot = new DepotEnMemoire(differe);
        var assistant = new AssistantScenarise(differe, reponses);
        var classifieur = new ClassifieurScenarise(differe, classement);
        var extracteur = new ExtracteurCompte();
        var service = new ServiceFiches(
            depot,
            assistant,
            new GenerateurFactice(differe),
            new ReferentielFictif(differe),
            new HorlogeReglee(Maintenant) { Pas = TimeSpan.FromSeconds(4) },
            FuseauPlusUneHeure,
            () => Id,
            classifieur,
            GrilleT1,
            null,
            new LectureDocuments(extracteur, DecisionsDocumentsTests.Limites));
        return new Banc(depot, assistant, classifieur, extracteur, service);
    }

    private static FichierRecu Texte(string nom, string texte) => new(nom, Encoding.UTF8.GetBytes(texte));

    private static readonly FichierRecu Besoin = Texte("besoin.txt", TexteBesoin);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Envoi_lu_une_fois_mention_dans_l_historique_metadonnees_sur_la_fiche(bool differe)
    {
        var banc = Monter(differe, ClasseMateriel, ReponseAvecPropositions);
        banc.Depot.Placer(Brouillon());

        var tour = Valeur(await banc.Service.JoindreDocuments(Id, Testeur, [Besoin], Annulation));

        Assert.Equal(new[] { BesoinEncadre }, banc.Classifieur.Recus.ToArray());
        var contexte = Assert.Single(banc.Assistant.Recus);
        Assert.Equal(Mention, contexte.Message);
        Assert.Equal(TexteBesoin, Assert.Single(contexte.Documents!).Texte);
        Assert.Equal(0, banc.Extracteur.Appels);
        Assert.Equal(new Classement(Categorie.Materiel, true), tour.Fiche.Classement);
        Assert.Equal(new[] { new DocumentJoint("besoin.txt", "txt", 43, ShaBesoin, 42) }, tour.Fiche.Documents!.ToArray());
        Assert.Equal(tour.Fiche, banc.Depot.FicheDe(Id));
        Assert.Equal(1, banc.Depot.Enregistrements);
        Assert.Equal(
            new[]
            {
                new Echange(AuteurEchange.Agent, Mention, Maintenant),
                new Echange(AuteurEchange.IA, tour.Message, Maintenant.AddSeconds(4)),
            },
            banc.Depot.HistoriqueDe(Id).ToArray());
        Assert.Equal(4000, tour.DureeMs);
    }

    /// <summary>Le tour suivant ne renvoie jamais le texte : l'historique ne porte que la mention (DEB-Q370).</summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Tour_suivant_sans_le_texte_du_document(bool differe)
    {
        var banc = Monter(differe, ClasseMateriel, ReponseSansProposition, ReponseSansProposition);
        banc.Depot.Placer(Brouillon());
        Valeur(await banc.Service.JoindreDocuments(Id, Testeur, [Besoin], Annulation));

        Valeur(await banc.Service.EnvoyerMessage(Id, Testeur, "Au service comptable", Annulation));

        var suivant = banc.Assistant.Recus[1];
        Assert.Null(suivant.Documents);
        Assert.Equal(Mention, suivant.Historique[0].Texte);
        Assert.DoesNotContain(suivant.Historique, echange => echange.Texte.Contains("bourre", StringComparison.Ordinal));
        Assert.Single(banc.Classifieur.Recus);
        Assert.NotNull(banc.Depot.FicheDe(Id)!.Documents);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Incertain_lecture_faite_classement_non_net(bool differe)
    {
        var banc = Monter(differe, ClasseIncertain, ReponseSansProposition);
        banc.Depot.Placer(Brouillon());

        var tour = Valeur(await banc.Service.JoindreDocuments(Id, Testeur, [Besoin], Annulation));

        Assert.Single(banc.Assistant.Recus);
        Assert.Equal(new Classement(Categorie.ReseauTelephonie, false), tour.Fiche.Classement);
        Assert.False(tour.HorsPerimetre);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Hors_perimetre_sans_lecture_mention_et_metadonnees_ecrites(bool differe)
    {
        var banc = Monter(differe, ClasseHorsPerimetre);
        banc.Depot.Placer(Brouillon());

        var tour = Valeur(await banc.Service.JoindreDocuments(Id, Testeur, [Besoin], Annulation));

        Assert.Empty(banc.Assistant.Recus);
        Assert.True(tour.HorsPerimetre);
        Assert.Equal(Dialogue.HorsPerimetre, tour.Message);
        Assert.Equal(Mention, banc.Depot.HistoriqueDe(Id)[0].Texte);
        Assert.Single(banc.Depot.FicheDe(Id)!.Documents!);
    }

    /// <summary>
    /// Classement en panne (DEB-Q232, DEB-Q394) : lecture faite, classement manquant signalé ; au message suivant, le
    /// nouvel essai porte sur ce message, jamais sur la mention.
    /// </summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Panne_du_classement_signalee_nouvel_essai_sur_le_message_suivant(bool differe)
    {
        var banc = Monter(differe, ClasseMateriel, ReponseSansProposition, ReponseSansProposition);
        banc.Depot.Placer(Brouillon());
        banc.Classifieur.Panne = new InvalidOperationException("classifieur injoignable");

        var tour = Valeur(await banc.Service.JoindreDocuments(Id, Testeur, [Besoin], Annulation));
        banc.Classifieur.Panne = null;
        var suivant = Valeur(await banc.Service.EnvoyerMessage(Id, Testeur, "Une imprimante qui bourre", Annulation));

        Assert.StartsWith(Triage.ClassementManquant, tour.Message, StringComparison.Ordinal);
        Assert.Null(tour.Fiche.Classement);
        Assert.Equal(new[] { BesoinEncadre, "Une imprimante qui bourre" }, banc.Classifieur.Recus.ToArray());
        Assert.Equal(new Classement(Categorie.Materiel, true), suivant.Fiche.Classement);
    }

    // --- Refus : rien d'extrait ni d'écrit ---

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Fiche_absente_ou_deja_dialoguee_aucune_extraction(bool differe)
    {
        var banc = Monter(differe, ClasseMateriel);
        banc.Depot.Placer(Brouillon(), Historique(new Echange(AuteurEchange.Agent, "Bonjour", CreeeLe)));
        var docx = new FichierRecu("a.docx", new byte[] { 0x50, 0x4B, 0x03, 0x04, 0x00 });

        var absente = await banc.Service.JoindreDocuments(IdAbsent, Testeur, [docx], Annulation);
        var dialoguee = await banc.Service.JoindreDocuments(Id, Testeur, [docx], Annulation);

        Assert.Equal("fiche.introuvable", CodeRefus(absente));
        Assert.Equal("document.ficheDialoguee", CodeRefus(dialoguee));
        Assert.Equal(0, banc.Extracteur.Appels);
        Assert.Empty(banc.Classifieur.Recus);
        Assert.Equal(0, banc.Depot.Enregistrements);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Envoi_refuse_ni_classement_ni_IA_ni_ecriture(bool differe)
    {
        var banc = Monter(differe, ClasseMateriel);
        banc.Depot.Placer(Brouillon());

        var resultat = await banc.Service.JoindreDocuments(Id, Testeur, [Texte("long.txt", new string('a', 6001))], Annulation);

        Assert.Equal("document.tropLong", CodeRefus(resultat));
        Assert.Empty(banc.Classifieur.Recus);
        Assert.Empty(banc.Assistant.Recus);
        Assert.Equal(0, banc.Depot.Enregistrements);
        Assert.Equal(Brouillon(), banc.Depot.FicheDe(Id));
    }

    [Fact]
    public async Task Reponse_de_l_IA_illisible_refus_sans_ecriture()
    {
        var banc = Monter(false, ClasseMateriel, "pas du JSON");
        banc.Depot.Placer(Brouillon());

        var resultat = await banc.Service.JoindreDocuments(Id, Testeur, [Besoin], Annulation);

        Assert.Equal("reponseIA.jsonInvalide", CodeRefus(resultat));
        Assert.Equal(0, banc.Depot.Enregistrements);
    }

    [Fact]
    public async Task Panne_de_l_IA_se_propage_fiche_intacte()
    {
        var banc = Monter(false, ClasseMateriel);
        banc.Depot.Placer(Brouillon());
        banc.Assistant.Panne = new InvalidOperationException("panne simulée");

        Func<Task> appel = async () => await banc.Service.JoindreDocuments(Id, Testeur, [Besoin], Annulation);
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(appel);

        Assert.Equal("panne simulée", exception.Message);
        Assert.Equal(0, banc.Depot.Enregistrements);
        Assert.Equal(Brouillon(), banc.Depot.FicheDe(Id));
    }

    [Fact]
    public async Task Service_sans_lecture_des_documents_erreur_de_composition()
    {
        var service = new ServiceFiches(
            new DepotEnMemoire(),
            new AssistantScenarise(false),
            new GenerateurFactice(),
            new ReferentielFictif(),
            new HorlogeReglee(Maintenant),
            FuseauPlusUneHeure,
            () => Id,
            null,
            GrilleT1,
            null);

        Func<Task> appel = async () => await service.JoindreDocuments(Id, Testeur, [Besoin], Annulation);
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(appel);

        Assert.Contains("LectureDocuments", exception.Message, StringComparison.Ordinal);
    }
}
