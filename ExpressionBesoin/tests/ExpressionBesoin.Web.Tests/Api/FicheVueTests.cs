using System.Text.Json;
using ExpressionBesoin.Application.Documents;
using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;
using ExpressionBesoin.Infrastructure.Fiches;
using ExpressionBesoin.Web.Api;
using ExpressionBesoin.Web.Hebergement;

namespace ExpressionBesoin.Web.Tests.Api;

/// <summary>
/// Contrat JSON de la fiche (DEB-Q43), de la consultation et du tour (DEB-Q52), de la liste (F3), des statistiques (GR) : la sérialisation de l'API est comparée
/// À L'OCTET aux fichiers de référence du ClientApp, produits par une réplique Python et lus aussi par Vitest
/// (tests/contrats.test.ts) : un écart d'un côté casse les deux.
/// </summary>
public sealed class FicheVueTests
{
    internal static readonly DateTimeOffset Creation = new(2026, 11, 20, 9, 0, 0, TimeSpan.Zero);

    /// <summary>Grille embarquée, celle de la composition (lot T3) : sans classement net, elle laisse les dix rubriques.</summary>
    internal static readonly GrilleObligatoires Grille = CompositionFiches.Grille(RessourcesTriage.Texte(RessourcesTriage.NomGrille));

    /// <summary>Fiche de référence : construite champ par champ, sans passer par les règles du Domaine.</summary>
    internal static FicheBesoin Reference()
    {
        var champs = Enumerable.Repeat(Champ.Initial, Catalogue.Toutes.Length).ToArray();
        champs[(int)Rubrique.Application] = new Champ("SICCRF", Origine.AccepteeIA, null);
        champs[(int)Rubrique.Intitule] = new Champ("Contrôle des plates-formes e-commerce", Origine.Manuelle, null);
        champs[(int)Rubrique.SituationActuelle] =
            new Champ(null, Origine.Vide, new Proposition("Contrôles <manuels> & \"à distance\"", "Reprend la réponse de l'agent."));
        return new FicheBesoin(
            new Guid("6f1c2b3a-0000-4000-8000-0000000000c1"),
            "EB-2026-0007",
            Statut.ACompleter,
            new EnTete("Camille Martin", "Bureau 1A – Commerce électronique", "Dominique Bernard", Creation),
            ListeImmuable<Champ>.De(champs),
            new DateTimeOffset(2026, 11, 20, 10, 0, 0, TimeSpan.Zero),
            ListeImmuable<Decision>.De([
                new Decision(TypeDecision.DemanderComplements, "Dominique Bernard", new DateTimeOffset(2026, 11, 20, 11, 30, 0, TimeSpan.Zero), "Préciser les critères."),
            ]));
    }

    /// <summary>
    /// Consultation de référence : la fiche de référence, deux échanges (retour à la ligne compris) et son cycle de vie
    /// (création, soumission, demande de compléments ; DEB-Q77). Lot Z1 (DEB-Q317) : la réponse suit l'agent d'une
    /// seconde, <c>dureeMs</c> 1000 ; l'échange de l'agent, <c>null</c>.
    /// </summary>
    internal static FicheConsultee ConsultationReference() =>
        new(
            Reference(),
            ListeImmuable<Echange>.De([
                new Echange(AuteurEchange.Agent, "Contrôle des plates-formes e-commerce\net prélèvements à distance", new DateTimeOffset(2026, 11, 20, 9, 5, 0, TimeSpan.Zero)),
                new Echange(AuteurEchange.IA, "Quelle application est concernée ?", new DateTimeOffset(2026, 11, 20, 9, 5, 1, TimeSpan.Zero)),
            ]),
            ListeImmuable<Transition>.De([
                new Transition(null, Statut.Brouillon, "Camille Martin", Creation),
                new Transition(Statut.Brouillon, Statut.Soumise, "Camille Martin", new DateTimeOffset(2026, 11, 20, 10, 0, 0, TimeSpan.Zero)),
                new Transition(Statut.Soumise, Statut.ACompleter, "Dominique Bernard", new DateTimeOffset(2026, 11, 20, 11, 30, 0, TimeSpan.Zero)),
            ]))
        {
            Version = 7,
        };

    /// <summary>
    /// Tour de référence : hors périmètre, deux propositions écartées, la fiche de référence ; durée 4167 ms (lot Z1,
    /// DEB-Q318 : « Réponse en 4,2 s », vérifié par Vitest sur le même fichier).
    /// </summary>
    internal static TourDialogue TourReference() =>
        new(
            "Quelle application est concernée ? Précisez « le service » s'il y a lieu.",
            true,
            ListeImmuable<PropositionEcartee>.De([
                new PropositionEcartee(1, "inconnue", MotifEcart.RubriqueInconnue),
                new PropositionEcartee(2, "intitule", MotifEcart.Doublon),
            ]),
            Reference(),
            4167)
        {
            Version = 7,
        };

    /// <summary>
    /// Liste de référence (F3) : le résumé de la fiche de référence, classée « comptes et accès » sans netteté (lot X1,
    /// DEB-Q274 : libellé accentué, booléen faux), puis un brouillon sans numéro, intitulé ni classement, créé à 23 h 30 UTC
    /// (le lendemain à Paris : la date affichée est vérifiée par Vitest). Login du créateur (lot Y1, DEB-Q306) : celui de
    /// la première, barre oblique inverse échappée en JSON ; aucun pour la seconde (fiche antérieure à Y). Temps cumulé
    /// (chantier TC, DEB-Q355) : 5400 ms pour la première, aucun pour la seconde (<c>null</c> écrit, jamais omis). Modèles
    /// (lot HY13, DEB-Q453) : deux pour la première, dans l'ordre d'apparition (non alphabétique) ; <c>[]</c> pour la seconde.
    /// </summary>
    internal static ResumeVue[] ListeReference() =>
    [
        ResumeVue.De(new LigneListe(ResumeFiche.De(Reference() with
        {
            Classement = new Classement(Categorie.ComptesAcces, false),
            EnTete = Reference().EnTete with { CreePar = @"ESSAI\camille.martin" },
        }), 5400, ListeImmuable<string>.De(["gpt-oss-120b", "gemma-4-31b-it"]))),
        ResumeVue.De(new LigneListe(new ResumeFiche(
            new Guid("6f1c2b3a-0000-4000-8000-0000000000c2"),
            null,
            null,
            "Claude Petit-Lefèvre",
            Statut.Brouillon,
            new DateTimeOffset(2026, 11, 20, 23, 30, 0, TimeSpan.Zero),
            null,
            null,
            null), null, ListeImmuable<string>.Vide)),
    ];

    /// <summary>
    /// Statistiques de référence (chantier GR, DEB-Q361) : 16 fiches, comptes distincts d'un statut et d'une catégorie à
    /// l'autre, une catégorie à zéro, deux fiches sans classement, un temps moyen non nul.
    /// </summary>
    internal static StatistiquesVue StatistiquesReference() =>
        StatistiquesVue.De(new StatistiquesFiches(
            16,
            5,
            7,
            ListeImmuable<int>.De([5, 2, 6, 2, 1]),
            ListeImmuable<int>.De([3, 1, 4, 0, 2, 1, 3]),
            2,
            41250,
            6));

    /// <summary>Fichier de référence, trouvé en remontant jusqu'à la solution (jamais « le premier trouvé »).</summary>
    internal static string CheminReference(string nom = "fiche-reference.json")
    {
        var dossier = new DirectoryInfo(AppContext.BaseDirectory);
        while (dossier is not null && !File.Exists(Path.Combine(dossier.FullName, "ExpressionBesoin.slnx")))
        {
            dossier = dossier.Parent;
        }

        Assert.NotNull(dossier);
        return Path.Combine(dossier.FullName, "src", "ExpressionBesoin.Web", "ClientApp", "tests", "contrats", nom);
    }

    [Fact]
    public void Fiche_de_reference_serialisee_a_l_octet_comme_le_fichier_partage_avec_Vitest() =>
        Assert.Equal(
            File.ReadAllBytes(CheminReference()),
            JsonSerializer.SerializeToUtf8Bytes(FicheVue.De(Reference(), Grille, 7), ContratJson.Options));

    [Fact]
    public void Consultation_de_reference_serialisee_a_l_octet_comme_le_fichier_partage_avec_Vitest() =>
        Assert.Equal(
            File.ReadAllBytes(CheminReference("consultation-reference.json")),
            JsonSerializer.SerializeToUtf8Bytes(ConsultationVue.De(ConsultationReference(), Grille, default), ContratJson.Options));

    /// <summary>Droits de la personne qui consulte (lot AC2) : décidés par le Domaine, créateur rendu dans les deux cas.</summary>
    [Theory]
    [InlineData(@"ESSAI\camille", true)]
    [InlineData(@"ESSAI\dominique", false)]
    public void Consultation_porte_les_droits_de_la_personne(string login, bool modifier)
    {
        var consultee = ConsultationReference() with { Fiche = Reference() with { EnTete = Reference().EnTete with { CreePar = @"ESSAI\camille" } } };
        Assert.Equal(new DroitsVue(modifier, @"ESSAI\camille"), ConsultationVue.De(consultee, Grille, new Personne(login)).Droits);
    }

    [Fact]
    public void Tour_de_reference_serialise_a_l_octet_comme_le_fichier_partage_avec_Vitest() =>
        Assert.Equal(
            File.ReadAllBytes(CheminReference("tour-reference.json")),
            JsonSerializer.SerializeToUtf8Bytes(TourVue.De(TourReference(), Grille), ContratJson.Options));

    [Fact]
    public void Liste_de_reference_serialisee_a_l_octet_comme_le_fichier_partage_avec_Vitest() =>
        Assert.Equal(
            File.ReadAllBytes(CheminReference("liste-reference.json")),
            JsonSerializer.SerializeToUtf8Bytes(ListeReference(), ContratJson.Options));

    [Fact]
    public void Statistiques_de_reference_serialisees_a_l_octet_comme_le_fichier_partage_avec_Vitest() =>
        Assert.Equal(
            File.ReadAllBytes(CheminReference("statistiques-reference.json")),
            JsonSerializer.SerializeToUtf8Bytes(StatistiquesReference(), ContratJson.Options));

    [Fact]
    public void Statistiques_projetees_statuts_du_cycle_puis_categories_du_catalogue_puis_sans_classement()
    {
        var vue = StatistiquesReference();

        Assert.Equal(
            new[] { "Brouillon:5", "Soumise:2", "Validee:6", "ACompleter:2", "Refusee:1" },
            vue.ParStatut.Select(compte => $"{compte.Statut}:{compte.Nombre}").ToArray());
        Assert.Equal(
            new[] { "assistancePoste:3", "comptesAcces:1", "materiel:4", "applications:0", "reseauTelephonie:2", "exploitation:1", "developpement:3", "-:2" },
            vue.ParCategorie.Select(compte => $"{compte.Categorie ?? "-"}:{compte.Nombre}").ToArray());
        Assert.Equal(
            new[] { "Assistance au poste", "Comptes et accès", "Matériel numérique", "Applications", "Réseau et téléphonie", "Exploitation", "Développement", null },
            vue.ParCategorie.Select(compte => compte.Libelle).ToArray());
        Assert.Equal((16, 5, 7, (long?)41250, 6), (vue.Total, vue.Brouillons, vue.Terminees, vue.TempsMoyenValideesMs, vue.ValideesMesurees));
    }

    [Fact]
    public void Fiche_complete_et_sans_question_restante()
    {
        var champs = Catalogue.Toutes
            .Select(definition => definition.Obligatoire ? new Champ("v", Origine.Manuelle, null) : Champ.Initial)
            .ToArray();
        var vue = FicheVue.De(Reference() with { Statut = Statut.Brouillon, Champs = ListeImmuable<Champ>.De(champs) }, Grille, 7);
        Assert.Equal((10, 10, true, true, (string?)null), (vue.Obligatoires, vue.Remplies, vue.Complete, vue.Modifiable, vue.ProchaineRubrique));
    }

    [Fact]
    public void Consultation_tour_resume_et_agent_projetes()
    {
        var fiche = Reference();
        var le = new DateTimeOffset(2026, 11, 20, 9, 5, 0, TimeSpan.Zero);
        var consultation = ConsultationVue.De(
            new FicheConsultee(
            fiche,
            ListeImmuable<Echange>.De([new Echange(AuteurEchange.Agent, "Bonjour", le), new Echange(AuteurEchange.IA, "Question ?", le)]),
            ListeImmuable<Transition>.De([
                new Transition(null, Statut.Brouillon, "A", le),
                new Transition(Statut.Soumise, Statut.Refusee, "V", le),
                new Transition(Statut.ACompleter, Statut.Brouillon, "A", le),
            ])),
            Grille,
            default);
        Assert.Equal(
            new[] { new EchangeVue("Agent", "Bonjour", le, null), new EchangeVue("IA", "Question ?", le, 0) },
            consultation.Historique.ToArray());
        Assert.Equal(
            new[]
            {
                new TransitionVue("Creation", null, "Brouillon", "A", le),
                new TransitionVue("Refus", "Soumise", "Refusee", "V", le),
                new TransitionVue("Reprise", "ACompleter", "Brouillon", "A", le),
            },
            consultation.Cycle.ToArray());
        var vue = consultation.Cycle[1];
        Assert.Equal(("Refus", "Soumise", "Refusee", "V", le), (vue.Etape, vue.Avant, vue.Apres, vue.Acteur, vue.Le));
        Assert.Equal("EB-2026-0007", consultation.Fiche.Numero);

        var tour = TourVue.De(
            new TourDialogue(
                "Question ?",
                true,
                ListeImmuable<PropositionEcartee>.De([new PropositionEcartee(1, "inconnue", MotifEcart.RubriqueInconnue)]),
                fiche,
                null),
            Grille);
        Assert.Equal(("Question ?", true, "ACompleter", (long?)null), (tour.Message, tour.HorsPerimetre, tour.Fiche.Statut, tour.DureeMs));
        Assert.Equal(new[] { new EcartVue(1, "inconnue", "RubriqueInconnue") }, tour.Ecartees.ToArray());

        Assert.Equal(
            new ResumeVue(fiche.Id, "EB-2026-0007", "Contrôle des plates-formes e-commerce", "Camille Martin", "ACompleter", Creation, fiche.ConfirmeeLe, null, null, 0L, ListeImmuable<string>.De(["modele-essai"])),
            ResumeVue.De(new LigneListe(ResumeFiche.De(fiche), 0L, ListeImmuable<string>.De(["modele-essai"]))));
        Assert.Equal(
            new ClassementVue("materiel", "Matériel numérique", true),
            ResumeVue.De(new LigneListe(ResumeFiche.De(fiche with { Classement = new Classement(Categorie.Materiel, true) }), null, ListeImmuable<string>.Vide)).Classement);
        Assert.Equal(new AgentVue("a", "N", "B", "V"), AgentVue.De(new Agent("a", "N", "B", "V")));
    }

    // --- Classement de la fiche (lot T3, DEB-Q212, DEB-Q213) ---

    /// <summary>
    /// Fiche de référence classée « matériel », nette : rubriques obligatoires, compteurs et prochaine rubrique selon la
    /// grille (huit rubriques ; critères de réussite et bénéfices retirés), classement en dernier. Fichier produit par une
    /// réplique Python de la grille, partagé avec Vitest (lot T4).
    /// </summary>
    [Fact]
    public void Fiche_classee_serialisee_a_l_octet_comme_le_fichier_partage_avec_Vitest() =>
        Assert.Equal(
            File.ReadAllBytes(CheminReference("fiche-classee-reference.json")),
            JsonSerializer.SerializeToUtf8Bytes(
                FicheVue.De(Reference() with { Classement = new Classement(Categorie.Materiel, true) }, Grille, 7),
                ContratJson.Options));

    // --- Qualification d'un incident (lot U3, DEB-Q297) ---

    /// <summary>
    /// Fiche de référence qualifiée comme incident : impact « service », travail bloqué sans contournement, sécurité
    /// inconnue → urgence haute → P2 (matrice recalculée par la réplique Python qui a écrit le fichier) ; qualification en
    /// dernier, faits inconnus nuls ; le reste de la fiche identique à la référence (le classement n'y est pas posé).
    /// </summary>
    [Fact]
    public void Fiche_d_incident_serialisee_a_l_octet_comme_le_fichier_partage_avec_Vitest() =>
        Assert.Equal(
            File.ReadAllBytes(CheminReference("fiche-incident-reference.json")),
            JsonSerializer.SerializeToUtf8Bytes(
                FicheVue.De(Reference() with { Qualification = new Qualification(new Faits(Impact.Service, true, false, null), FaitsDemandes.Impact) }, Grille, 7),
                ContratJson.Options));

    [Theory]
    [InlineData(Priorite.AQualifier, "aQualifier")]
    [InlineData(Priorite.P1, "P1")]
    [InlineData(Priorite.P2, "P2")]
    [InlineData(Priorite.P3, "P3")]
    [InlineData(Priorite.P4, "P4")]
    public void Nom_de_la_priorite_au_contrat(Priorite priorite, string nom) =>
        Assert.Equal(nom, QualificationVue.Nom(priorite));

    [Fact]
    public void Demande_sans_qualification_incident_sans_fait_a_qualifier()
    {
        Assert.Null(FicheVue.De(Reference(), Grille, 7).Qualification);
        Assert.Null(QualificationVue.De(null));
        Assert.Equal(
            new QualificationVue("aQualifier", new FaitsVue(null, null, null, null)),
            QualificationVue.De(Qualification.Vide));
        Assert.Equal(
            new QualificationVue("P1", new FaitsVue("tous", "non", "oui", "oui")),
            QualificationVue.De(new Qualification(new Faits(Impact.Tous, false, true, true), FaitsDemandes.Aucun)));
    }

    [Fact]
    public void Categories_serialisees_a_l_octet_comme_le_fichier_partage_avec_Vitest() =>
        Assert.Equal(
            File.ReadAllBytes(CheminReference("categories-reference.json")),
            JsonSerializer.SerializeToUtf8Bytes(Categories.Toutes.Select(definition => CategorieVue.De(definition)).ToArray(), ContratJson.Options));

    /// <summary>
    /// Classement non net (issue « incertain ») : la grille ne s'applique pas, dix rubriques (DEB-Q199) ; le classement
    /// est projeté tel quel ; sans classement, champ nul.
    /// </summary>
    [Fact]
    public void Classement_non_net_dix_rubriques_et_classement_projete()
    {
        var vue = FicheVue.De(Reference() with { Classement = new Classement(Categorie.Materiel, false) }, Grille, 7);

        Assert.Equal((10, 2, false, "difficultes"), (vue.Obligatoires, vue.Remplies, vue.Complete, vue.ProchaineRubrique));
        Assert.Equal(new ClassementVue("materiel", "Matériel numérique", false), vue.Classement);
        Assert.Null(FicheVue.De(Reference(), Grille, 7).Classement);
        Assert.Null(ClassementVue.De(null));
    }

    /// <summary>
    /// Fiche classée « assistance au poste » (sept rubriques) : complète dès que ses sept rubriques ont une valeur, les
    /// rubriques retirées par la grille restant vides ; elles sont marquées non obligatoires.
    /// </summary>
    [Fact]
    public void Fiche_complete_selon_la_grille_de_sa_categorie()
    {
        var classement = new Classement(Categorie.AssistancePoste, true);
        var champs = Catalogue.Toutes
            .Select(definition => Grille.EstObligatoire(classement, definition.Rubrique) ? new Champ("v", Origine.Manuelle, null) : Champ.Initial)
            .ToArray();
        var vue = FicheVue.De(
            Reference() with { Statut = Statut.Brouillon, Champs = ListeImmuable<Champ>.De(champs), Classement = classement },
            Grille,
            7);

        Assert.Equal((7, 7, true, (string?)null), (vue.Obligatoires, vue.Remplies, vue.Complete, vue.ProchaineRubrique));
        Assert.Equal(
            new[] { "application", "intitule", "resume", "situationActuelle", "difficultes", "resultatRecherche", "utilisateursConcernes" },
            vue.Rubriques.Where(rubrique => rubrique.Obligatoire).Select(rubrique => rubrique.Code).ToArray());
    }

    // --- Documents joints (lot PJ2, DEB-Q396, DEB-Q399) ---

    /// <summary>
    /// Fiche de référence ouverte par deux documents : métadonnées en dernier, dans l'ordre de l'envoi, sans l'empreinte ;
    /// le reste identique à la référence. Fichier écrit par une réplique Python, partagé avec Vitest (documents.test.ts).
    /// </summary>
    [Fact]
    public void Fiche_avec_documents_serialisee_a_l_octet_comme_le_fichier_partage_avec_Vitest() =>
        Assert.Equal(
            File.ReadAllBytes(CheminReference("fiche-documents-reference.json")),
            JsonSerializer.SerializeToUtf8Bytes(
                FicheVue.De(
                    Reference() with
                    {
                        Documents = ListeImmuable<DocumentJoint>.De([
                            new DocumentJoint("compte-rendu réunion.docx", "docx", 37008, "AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA", 5822),
                            new DocumentJoint("notes.txt", "txt", 6205, "BBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBB", 1203),
                        ]),
                    },
                    Grille,
                    7),
                ContratJson.Options));

    /// <summary>
    /// Mention d'un envoi (DEB-Q395), au contrat partagé avec Vitest (lot PJ3, DEB-Q405) : la page la recompose depuis les
    /// documents de la fiche ci-dessus. Fichier écrit par une réplique Python.
    /// </summary>
    [Fact]
    public void Mention_des_documents_comme_le_fichier_partage_avec_Vitest()
    {
        using var reference = JsonDocument.Parse(File.ReadAllBytes(CheminReference("mention-documents-reference.json")));
        var envoi = new EnvoiLu(
            ListeImmuable<DocumentExtrait>.De([
                new DocumentExtrait("compte-rendu réunion.docx", FormatDocument.Docx, 37008, "A", "texte", 5822),
                new DocumentExtrait("notes.txt", FormatDocument.Txt, 6205, "B", "texte", 1203),
            ]),
            7025);

        Assert.Equal(reference.RootElement.GetProperty("mention").GetString(), DecisionsDocuments.Mention(envoi));
    }

    [Fact]
    public void Documents_projetes_champ_par_champ_nuls_sans_envoi()
    {
        var vue = DocumentJointVue.De(ListeImmuable<DocumentJoint>.De([new DocumentJoint("a.md", "md", 12, "C", 9)]));

        Assert.NotNull(vue);
        var seul = Assert.Single(vue.Value);
        Assert.Equal(("a.md", "md", 12L, 9), (seul.Nom, seul.Format, seul.Octets, seul.Caracteres));
        Assert.Null(DocumentJointVue.De(null));
        Assert.Null(FicheVue.De(Reference(), Grille, 7).Documents);
    }

    /// <summary>Limites des réglages de DEB-Q378, au contrat partagé avec Vitest (DEB-Q399).</summary>
    [Fact]
    public void Limites_serialisees_a_l_octet_comme_le_fichier_partage_avec_Vitest()
    {
        var vue = LimitesDocumentsVue.De(new LimitesDocuments(1_048_576, 6_000, 3, 16_384, 16_384, 131_072));

        Assert.Equal(File.ReadAllBytes(CheminReference("limites-documents-reference.json")), JsonSerializer.SerializeToUtf8Bytes(vue, ContratJson.Options));
        Assert.Equal((16_384L, 16_384L, 131_072L), (vue.OctetsMaxParFormat.Txt, vue.OctetsMaxParFormat.Md, vue.OctetsMaxParFormat.Docx));
    }
}
