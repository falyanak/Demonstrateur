using ExpressionBesoin.Application.Documents;
using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Application.Tests.Documents;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Application.Tests.Fiches.Essais;

namespace ExpressionBesoin.Application.Tests.Fiches;

/// <summary>
/// Droits dans les cas d'usage (lot AC2, DEB-Q435) : la fiche d'une autre personne est refusée avant toute autre règle et
/// tout effet (IA, extraction, écriture) ; son créateur la mène de bout en bout ; une fiche sans login reste sans créateur.
/// </summary>
public sealed class DroitsServiceTests
{
    private const string Login = @"ESSAI\camille";

    private static readonly Personne Createur = new(Login);

    private static FicheBesoin DeCamille(FicheBesoin fiche) => fiche with { EnTete = fiche.EnTete with { CreePar = Login } };

    private static (DepotEnMemoire Depot, AssistantScenarise Assistant, ServiceFiches Service) Monter(FicheBesoin fiche, params string[] reponses)
    {
        var depot = new DepotEnMemoire();
        depot.Placer(fiche);
        var assistant = new AssistantScenarise(false, reponses);
        var lecture = new LectureDocuments(new ExtracteurInterdit(), DecisionsDocumentsTests.Limites);
        var service = new ServiceFiches(
            depot, assistant, new GenerateurFactice(), new ReferentielFictif(), new HorlogeReglee(Maintenant), FuseauPlusUneHeure, () => Id,
            null, GrilleObligatoires.Aucune, null, lecture);
        return (depot, assistant, service);
    }

    /// <summary>Chaque appel est, par ailleurs, fautif ou dépassé (rubrique inconnue, version 99…) : seul le droit doit répondre.</summary>
    [Fact]
    public async Task La_fiche_d_une_autre_personne_est_refusee_avant_toute_autre_regle_sans_aucun_effet()
    {
        var fiche = DeCamille(Validee());
        var (depot, assistant, service) = Monter(fiche);
        var docx = new FichierRecu("besoin.docx", "PK"u8.ToArray());

        Assert.Equal("fiche.autreAuteur", CodeRefus(await service.EnvoyerMessage(Id, Testeur, "", Annulation)));
        Assert.Equal("fiche.autreAuteur", CodeRefus(await service.JoindreDocuments(Id, Testeur, [docx], Annulation)));
        Assert.Equal("fiche.autreAuteur", CodeRefus(await service.ModifierChamp(Id, Testeur, "nulle", "x", Annulation)));
        Assert.Equal("fiche.autreAuteur", CodeRefus(await service.AccepterProposition(Id, Testeur, "nulle", Annulation)));
        Assert.Equal("fiche.autreAuteur", CodeRefus(await service.RejeterProposition(Id, Testeur, "nulle", Annulation)));
        Assert.Equal("fiche.autreAuteur", CodeRefus(await service.ChangerCategorie(Id, Testeur, "aucune", Annulation)));
        Assert.Equal("fiche.autreAuteur", CodeRefus(await service.Soumettre(Id, Testeur, true, 99, Annulation)));
        Assert.Equal("fiche.autreAuteur", CodeRefus(await service.Decider(Id, Testeur, TypeDecision.Valider, null, 99, Annulation)));
        Assert.Equal("fiche.autreAuteur", CodeRefus(await service.Reprendre(Id, Testeur, 99, Annulation)));

        Assert.Equal(fiche, depot.FicheDe(Id));
        Assert.Equal(0, depot.Enregistrements);
        Assert.Empty(assistant.Recus);
    }

    [Fact]
    public async Task Le_createur_dialogue_soumet_decide_et_reprend_sa_fiche()
    {
        var (depot, _, service) = Monter(DeCamille(Complete()), ReponseSansProposition);

        Valeur(await service.EnvoyerMessage(Id, Createur, "Bonjour", Annulation));
        Assert.Equal(Statut.Soumise, Valeur(await service.Soumettre(Id, Createur, true, depot.VersionDe(Id), Annulation)).Statut);
        Assert.Equal(Statut.ACompleter, Valeur(await service.Decider(Id, Createur, TypeDecision.DemanderComplements, "préciser", depot.VersionDe(Id), Annulation)).Statut);
        Assert.Equal(Statut.Brouillon, Valeur(await service.Reprendre(Id, Createur, depot.VersionDe(Id), Annulation)).Statut);
        Assert.Equal(Login, depot.FicheDe(Id)!.EnTete.CreePar);
    }

    [Fact]
    public async Task Une_fiche_sans_login_modifiee_reste_sans_createur()
    {
        var (depot, _, service) = Monter(Brouillon());

        Valeur(await service.ModifierChamp(Id, Testeur, "application", "SICCRF", Annulation));
        Valeur(await service.ModifierChamp(Id, Createur, "application", "Autre", Annulation));

        Assert.Null(depot.FicheDe(Id)!.EnTete.CreePar);
    }

    [Fact]
    public async Task La_lecture_reste_ouverte()
    {
        var (_, _, service) = Monter(DeCamille(Validee()));

        Assert.Equal(Login, Valeur(await service.Consulter(Id, Annulation)).Fiche.EnTete.CreePar);
        Assert.Single(await service.Lister(Annulation));
        Assert.NotEmpty(Valeur(await service.Telecharger(Id, Annulation)).Contenu);
    }

    private sealed class ExtracteurInterdit : IExtracteurTexte
    {
        public Resultat<string> Extraire(FormatDocument format, ReadOnlyMemory<byte> octets) => throw new InvalidOperationException("Aucune extraction attendue.");
    }
}
