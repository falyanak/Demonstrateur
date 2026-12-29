using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain.Fiches;
using ExpressionBesoin.Infrastructure.Fiches;
using Microsoft.Data.Sqlite;
using static ExpressionBesoin.Infrastructure.Tests.Essais;

namespace ExpressionBesoin.Infrastructure.Tests.Fiches;

/// <summary>Adaptateur SQLite sur le schéma de production (fichier temporaire) : ce que la coquille ajoute au codec.</summary>
public sealed class DepotFichesSqliteTests
{
    [Fact]
    public async Task Base_vide_aucune_fiche_aucun_echange_aucun_numero()
    {
        using var essai = new BaseTemporaire();

        Assert.Null(await essai.Depot.Lire(IdReference, Annulation));
        Assert.Empty(await essai.Depot.LireHistorique(IdReference, Annulation));
        Assert.Empty(await essai.Depot.LireTransitions(IdReference, Annulation));
        Assert.Empty(await essai.Depot.Lister(Annulation));
        Assert.Empty(await essai.Depot.InstantsEchanges(Annulation));
        Assert.Null(await essai.Depot.DernierNumero(Annulation));
    }

    [Fact]
    public async Task Enregistrer_puis_relire_rend_la_fiche_et_l_historique_meme_depuis_une_autre_instance()
    {
        using var essai = new BaseTemporaire();
        var fiche = Reprise(1, T0, "EB-2026-0001");
        var echanges = Echanges(EchangeAgent("Contrôler l'e-commerce", T0), EchangeIA("Quel processus ?", T0.AddMinutes(1)));

        await essai.Depot.Enregistrer(fiche, echanges, null, Annulation);
        var autre = new DepotFichesSqlite(essai.Options);

        Assert.Equal(fiche, await autre.Lire(fiche.Id, Annulation));
        Assert.Equal(echanges, await autre.LireHistorique(fiche.Id, Annulation));
    }

    [Fact]
    public async Task Les_colonnes_stockees_suivent_le_schema_blob_ticks_utc_statut_entier_contenu_du_codec()
    {
        using var essai = new BaseTemporaire();
        var fiche = Reference();

        await essai.Depot.Enregistrer(fiche, Echanges(EchangeIA("Bonjour", T0)), null, Annulation);

        using var connexion = essai.Brute();
        using var commande = connexion.CreateCommand();
        commande.CommandText = """
            SELECT hex(Id), Numero, Intitule, Demandeur, Statut, CreeeLe, ConfirmeeLe, Contenu,
                   (SELECT hex(FicheId) || '|' || Rang || '|' || Auteur || '|' || Texte || '|' || Le FROM Echanges)
            FROM Fiches;
            """;
        using var lecteur = commande.ExecuteReader();
        Assert.True(lecteur.Read());
        Assert.Equal(OctetsIdReference, lecteur.GetString(0));
        Assert.Equal("EB-2026-0007", lecteur.GetString(1));
        Assert.Equal("Contrôle e-commerce", lecteur.GetString(2));
        Assert.Equal("Camille Martin", lecteur.GetString(3));
        Assert.Equal(3L, lecteur.GetInt64(4)); // Statut.ACompleter
        Assert.Equal(TicksT0, lecteur.GetInt64(5));
        Assert.Equal(639307665305000000L, lecteur.GetInt64(6)); // 10:15:30,5 UTC (réplique Python)
        Assert.Equal(JsonReference, lecteur.GetString(7));
        Assert.Equal(OctetsIdReference + "|1|1|Bonjour|" + TicksT0, lecteur.GetString(8));
        Assert.False(lecteur.Read());
    }

    [Fact]
    public async Task Enregistrer_remplace_la_fiche_et_ajoute_les_echanges_a_la_suite()
    {
        using var essai = new BaseTemporaire();
        var brouillon = Brouillon(1, T0);
        var complete = Complete(1, T0);
        var premier = EchangeAgent("premier", T0);
        var second = EchangeIA("second", T0.AddMinutes(1));
        // Décalage non nul : l'instant est gardé (stocké en ticks UTC), pas le décalage.
        var troisieme = EchangeAgent("troisième", new DateTimeOffset(2026, 11, 20, 10, 2, 0, TimeSpan.FromHours(1)));

        await essai.Depot.Enregistrer(brouillon, Echanges(), null, Annulation);
        Assert.Empty(await essai.Depot.LireHistorique(brouillon.Id, Annulation));
        await essai.Depot.Enregistrer(brouillon, Echanges(premier, second), null, Annulation);
        await essai.Depot.Enregistrer(complete, Echanges(troisieme), null, Annulation);

        Assert.Equal(complete, await essai.Depot.Lire(brouillon.Id, Annulation));
        Assert.Equal(Echanges(premier, second, troisieme), await essai.Depot.LireHistorique(brouillon.Id, Annulation));
        Assert.Equal(T0.AddMinutes(2), (await essai.Depot.LireHistorique(brouillon.Id, Annulation))[2].Le);
        Assert.Equal(1L, essai.Scalaire("SELECT COUNT(*) FROM Fiches;"));
    }

    [Fact]
    public async Task Les_historiques_de_deux_fiches_sont_separes()
    {
        using var essai = new BaseTemporaire();
        var a = Brouillon(1, T0);
        var b = Brouillon(2, T0);

        await essai.Depot.Enregistrer(a, Echanges(EchangeAgent("a1", T0)), null, Annulation);
        await essai.Depot.Enregistrer(b, Echanges(EchangeAgent("b1", T0)), null, Annulation);
        await essai.Depot.Enregistrer(a, Echanges(EchangeIA("a2", T0)), null, Annulation);

        Assert.Equal(Echanges(EchangeAgent("a1", T0), EchangeIA("a2", T0)), await essai.Depot.LireHistorique(a.Id, Annulation));
        Assert.Equal(Echanges(EchangeAgent("b1", T0)), await essai.Depot.LireHistorique(b.Id, Annulation));
    }

    /// <summary>
    /// Chantier TC (DEB-Q354) : instants de tous les échanges, relus depuis une autre instance, rangés par fiche puis par
    /// rang (fiche 2 écrite d'abord, fiche 1 rendue d'abord : ordre de la clé, pas de l'insertion), auteur et instant
    /// intacts, tours de deux écritures à la suite.
    /// </summary>
    [Fact]
    public async Task InstantsEchanges_rend_les_echanges_de_chaque_fiche_contigus_et_dans_l_ordre()
    {
        using var essai = new BaseTemporaire();
        var a = Brouillon(1, T0);
        var b = Brouillon(2, T0);

        await essai.Depot.Enregistrer(b, Echanges(EchangeAgent("b1", T0), EchangeIA("b2", T0.AddSeconds(7))), null, Annulation);
        await essai.Depot.Enregistrer(a, Echanges(EchangeAgent("a1", T0.AddMinutes(1))), null, Annulation);
        await essai.Depot.Enregistrer(a, Echanges(EchangeIA("a2", T0.AddMinutes(1).AddMilliseconds(4200))), null, Annulation);

        var instants = await new DepotFichesSqlite(essai.Options).InstantsEchanges(Annulation);

        Assert.Equal(
            new[]
            {
                new InstantEchange(a.Id, AuteurEchange.Agent, T0.AddMinutes(1)),
                new InstantEchange(a.Id, AuteurEchange.IA, T0.AddMinutes(1).AddMilliseconds(4200)),
                new InstantEchange(b.Id, AuteurEchange.Agent, T0),
                new InstantEchange(b.Id, AuteurEchange.IA, T0.AddSeconds(7)),
            },
            instants.ToArray());
    }

    /// <summary>
    /// Lot HY13 (DEB-Q453) : modèle écrit avec chaque échange d'une même écriture (jamais celui de l'échange précédent), relu
    /// depuis une autre instance par l'historique et par les instants, NULL en base quand il est absent.
    /// </summary>
    [Fact]
    public async Task Modele_de_chaque_echange_ecrit_et_relu_absent_en_NULL()
    {
        using var essai = new BaseTemporaire();
        var fiche = Brouillon(1, T0);
        var echanges = Echanges(
            EchangeIA("a", T0) with { Modele = "gemma-4-31b-it" },
            EchangeAgent("b", T0.AddSeconds(1)),
            EchangeIA("c", T0.AddSeconds(2)) with { Modele = "gpt-oss-120b" });

        await essai.Depot.Enregistrer(fiche, echanges, null, Annulation);

        var autre = new DepotFichesSqlite(essai.Options);
        Assert.Equal(echanges, await autre.LireHistorique(fiche.Id, Annulation));
        Assert.Equal(
            echanges.Select(echange => new InstantEchange(fiche.Id, echange.Auteur, echange.Le) { Modele = echange.Modele }).ToArray(),
            (await autre.InstantsEchanges(Annulation)).ToArray());
        Assert.Equal("gemma-4-31b-it,(NULL),gpt-oss-120b", essai.Scalaire("SELECT group_concat(m) FROM (SELECT IFNULL(Modele, '(NULL)') AS m FROM Echanges ORDER BY Rang);"));
    }

    // --- Cycle de vie (DEB-Q74, DEB-Q75) ---

    [Fact]
    public async Task Les_transitions_s_ajoutent_dans_l_ordre_et_se_relisent_depuis_une_autre_instance()
    {
        using var essai = new BaseTemporaire();
        var brouillon = Brouillon(1, T0);
        var soumise = Soumise(1, T0, "EB-2026-0001");
        var creation = new Transition(null, Statut.Brouillon, "Camille Martin", T0);
        // Décalage non nul : l'instant est gardé (ticks UTC), pas le décalage.
        var soumission = new Transition(Statut.Brouillon, Statut.Soumise, "Camille Martin", new DateTimeOffset(2026, 11, 20, 11, 0, 0, TimeSpan.FromHours(1)));
        var validation = new Transition(Statut.Soumise, Statut.Validee, "Dominique Bernard", T0.AddHours(3));

        await essai.Depot.Enregistrer(brouillon, Echanges(), creation, Annulation);
        await essai.Depot.Enregistrer(brouillon, Echanges(EchangeAgent("sans transition", T0)), null, Annulation);
        await essai.Depot.Enregistrer(soumise, Echanges(), soumission, Annulation);
        await essai.Depot.Enregistrer(soumise with { Statut = Statut.Validee }, Echanges(), validation, Annulation);
        var relues = await new DepotFichesSqlite(essai.Options).LireTransitions(brouillon.Id, Annulation);

        Assert.Equal(new[] { creation, soumission, validation }, relues.ToArray());
        Assert.Equal(T0.AddHours(1), relues[1].Le);
        Assert.Null(relues[0].Avant);
        Assert.Equal(Statut.Brouillon, relues[1].Avant);
        Assert.Equal(Statut.Soumise, relues[1].Apres);
        Assert.Equal("Camille Martin", relues[1].Acteur);
        Assert.Equal(Echanges(EchangeAgent("sans transition", T0)), await essai.Depot.LireHistorique(brouillon.Id, Annulation));
    }

    [Fact]
    public async Task Les_colonnes_des_transitions_blob_rang_par_fiche_statuts_entiers_ticks_utc()
    {
        using var essai = new BaseTemporaire();
        var a = Reference();
        var b = Brouillon(2, T0);

        await essai.Depot.Enregistrer(a with { Statut = Statut.Brouillon }, Echanges(), new Transition(null, Statut.Brouillon, "Camille Martin", T0), Annulation);
        await essai.Depot.Enregistrer(b, Echanges(), new Transition(null, Statut.Brouillon, "Camille Martin", T0), Annulation);
        await essai.Depot.Enregistrer(a with { Statut = Statut.Soumise }, Echanges(), new Transition(Statut.Brouillon, Statut.Soumise, "Camille Martin", T0), Annulation);
        await essai.Depot.Enregistrer(a, Echanges(), new Transition(Statut.Soumise, Statut.ACompleter, "Dominique Bernard", T0), Annulation);

        using var connexion = essai.Brute();
        using var commande = connexion.CreateCommand();
        commande.CommandText = """
            SELECT hex(FicheId) || '|' || Rang || '|' || IFNULL(Avant, 'NULL') || '|' || Apres || '|' || Acteur || '|' || Le
            FROM Transitions ORDER BY FicheId, Rang;
            """;
        var lignes = new List<string>();
        using (var lecteur = commande.ExecuteReader())
        {
            while (lecteur.Read())
            {
                lignes.Add(lecteur.GetString(0));
            }
        }

        // BLOB de b (…0002) avant celui de a (…00C1) : ordre des octets (Guid.ToByteArray, réplique Python).
        Assert.Equal(
            new[]
            {
                "3A2B1C6F000000408000000000000002|1|NULL|0|Camille Martin|" + TicksT0,
                OctetsIdReference + "|1|NULL|0|Camille Martin|" + TicksT0,
                OctetsIdReference + "|2|0|1|Camille Martin|" + TicksT0,
                OctetsIdReference + "|3|1|3|Dominique Bernard|" + TicksT0,
            },
            lignes.ToArray());
    }

    [Fact]
    public async Task Une_transition_hors_du_cycle_leve_et_annule_fiche_echanges_et_transition()
    {
        using var essai = new BaseTemporaire();
        var avant = Brouillon(1, T0);
        var creation = new Transition(null, Statut.Brouillon, "Camille Martin", T0);
        await essai.Depot.Enregistrer(avant, Echanges(EchangeAgent("avant", T0)), creation, Annulation);

        var erreur = await Assert.ThrowsAsync<SqliteException>(async () => await essai.Depot.Enregistrer(
            Validee(1, T0, "EB-2026-0001"),
            Echanges(EchangeAgent("annulé", T0)),
            new Transition(Statut.Brouillon, Statut.Validee, "Dominique Bernard", T0),
            Annulation));

        Assert.Equal(19, erreur.SqliteErrorCode); // SQLITE_CONSTRAINT (CHECK)
        Assert.Equal(avant, await essai.Depot.Lire(avant.Id, Annulation));
        Assert.Equal(Echanges(EchangeAgent("avant", T0)), await essai.Depot.LireHistorique(avant.Id, Annulation));
        Assert.Equal(new[] { creation }, (await essai.Depot.LireTransitions(avant.Id, Annulation)).ToArray());
        Assert.Null(await essai.Depot.DernierNumero(Annulation));
    }

    [Fact]
    public async Task Lister_rend_les_resumes_de_la_plus_recente_a_la_plus_ancienne_derniere_inseree_d_abord_a_date_egale()
    {
        using var essai = new BaseTemporaire();
        var a = Brouillon(1, T0);
        var b = Soumise(2, T0.AddHours(2), "EB-2026-0001");
        var c = Validee(3, T0.AddHours(1), "EB-2026-0002") with { Classement = new Classement(Categorie.Exploitation, true) };
        var d = Brouillon(4, T0.AddHours(2));
        foreach (var fiche in new[] { a, b, c, d })
        {
            await essai.Depot.Enregistrer(fiche, Echanges(), null, Annulation);
        }

        var resumes = await essai.Depot.Lister(Annulation);

        Assert.Equal(new[] { ResumeFiche.De(d), ResumeFiche.De(b), ResumeFiche.De(c), ResumeFiche.De(a) }, resumes.ToArray());
        Assert.Equal(new[] { d.Id, b.Id, c.Id, a.Id }, resumes.Select(resume => resume.Id).ToArray());
        Assert.Null(resumes[0].Numero);
        Assert.Null(resumes[0].ConfirmeeLe);
        Assert.Equal("valeur de intitule", resumes[1].Intitule);
        Assert.Equal(Statut.Validee, resumes[2].Statut);
        Assert.Equal(T0.AddHours(2), resumes[2].ConfirmeeLe);
        Assert.Equal(new Classement(Categorie.Exploitation, true), resumes[2].Classement);
        Assert.Null(resumes[3].Classement);
    }

    // --- Colonnes du classement (lot X1, DEB-Q274) ---

    /// <summary>
    /// Colonnes écrites à CHAQUE enregistrement par la projection : posées, changées, effacées ; valeurs relevées hors
    /// adaptateur et écrites à la main ; <c>Lister</c> les relit sans désérialiser le contenu.
    /// </summary>
    [Fact]
    public async Task Les_colonnes_du_classement_suivent_chaque_enregistrement_et_Lister_les_relit()
    {
        using var essai = new BaseTemporaire();
        var brouillon = Brouillon(1, T0);
        var etapes = new (FicheBesoin Fiche, string Colonnes)[]
        {
            (brouillon, "|"),
            (brouillon with { Classement = new Classement(Categorie.AssistancePoste, false) }, "assistancePoste|0"),
            (brouillon with { Classement = new Classement(Categorie.Developpement, true) }, "developpement|1"),
            (brouillon, "|"),
        };

        foreach (var (fiche, colonnes) in etapes)
        {
            await essai.Depot.Enregistrer(fiche, Echanges(), null, Annulation);

            Assert.Equal(colonnes, essai.Scalaire("SELECT IFNULL(Categorie, '') || '|' || IFNULL(CategorieNette, '') FROM Fiches;"));
            Assert.Equal(new[] { ResumeFiche.De(fiche) }, (await essai.Depot.Lister(Annulation)).ToArray());
        }
    }

    /// <summary>
    /// Colonne du login du créateur (lot Y1, DEB-Q306), dénormalisée comme le classement : écrite à chaque enregistrement
    /// d'après l'en-tête (mise à jour comprise : la colonne suit toujours le contenu), NULL sans login ; <c>Lister</c> la
    /// relit sans désérialiser.
    /// </summary>
    [Fact]
    public async Task La_colonne_du_login_suit_chaque_enregistrement_et_Lister_la_relit()
    {
        using var essai = new BaseTemporaire();
        var brouillon = Brouillon(1, T0);
        var etapes = new (FicheBesoin Fiche, string? Colonne)[]
        {
            (brouillon, null),
            (brouillon with { EnTete = brouillon.EnTete with { CreePar = @"ESSAI\agent.essai" } }, @"ESSAI\agent.essai"),
            (brouillon with { EnTete = brouillon.EnTete with { CreePar = @"ÉQUIPE\zoé.lambert" } }, @"ÉQUIPE\zoé.lambert"),
            (brouillon, null),
        };

        foreach (var (fiche, colonne) in etapes)
        {
            await essai.Depot.Enregistrer(fiche, Echanges(), null, Annulation);

            Assert.Equal(colonne ?? "(NULL)", essai.Scalaire("SELECT IFNULL(CreePar, '(NULL)') FROM Fiches;"));
            Assert.Equal(new[] { ResumeFiche.De(fiche) }, (await essai.Depot.Lister(Annulation)).ToArray());
            Assert.Equal(colonne, (await essai.Depot.Lister(Annulation))[0].CreePar);
        }
    }

    [Theory]
    [InlineData("UPDATE Fiches SET Categorie = 'inconnue';")]
    [InlineData("UPDATE Fiches SET CategorieNette = NULL;")]
    [InlineData("UPDATE Fiches SET CategorieNette = 2;")]
    public async Task Lister_leve_pour_des_colonnes_du_classement_illisibles(string corruption)
    {
        using var essai = new BaseTemporaire();
        await essai.Depot.Enregistrer(Brouillon(1, T0) with { Classement = new Classement(Categorie.Materiel, true) }, Echanges(), null, Annulation);
        essai.Executer(corruption);

        await Assert.ThrowsAsync<InvalidDataException>(async () => await essai.Depot.Lister(Annulation));
    }

    [Fact]
    public async Task DernierNumero_est_le_plus_grand_en_ordre_ordinal()
    {
        using var essai = new BaseTemporaire();
        await essai.Depot.Enregistrer(Brouillon(1, T0), Echanges(), null, Annulation);
        await essai.Depot.Enregistrer(Soumise(2, T0, "EB-2026-0002"), Echanges(), null, Annulation);
        await essai.Depot.Enregistrer(Soumise(3, T0, "EB-2027-0001"), Echanges(), null, Annulation);
        await essai.Depot.Enregistrer(Soumise(4, T0, "EB-2026-0010"), Echanges(), null, Annulation);

        Assert.Equal("EB-2027-0001", await essai.Depot.DernierNumero(Annulation));
    }

    [Fact]
    public async Task Un_numero_deja_attribue_leve_et_rien_n_est_ecrit()
    {
        using var essai = new BaseTemporaire();
        await essai.Depot.Enregistrer(Soumise(1, T0, "EB-2026-0001"), Echanges(), null, Annulation);
        var doublon = Soumise(2, T0, "EB-2026-0001");

        await Assert.ThrowsAsync<SqliteException>(
            async () => await essai.Depot.Enregistrer(doublon, Echanges(EchangeAgent("perdu", T0)), null, Annulation));

        Assert.Null(await essai.Depot.Lire(doublon.Id, Annulation));
        Assert.Empty(await essai.Depot.LireHistorique(doublon.Id, Annulation));
    }

    [Fact]
    public async Task Un_echec_apres_l_ecriture_de_la_fiche_annule_tout_le_tour()
    {
        // DEB-Q22 : la fiche est écrite, puis le premier échange, avant que le second échoue (texte absent) : la
        // transaction entière est annulée.
        using var essai = new BaseTemporaire();
        var avant = Brouillon(1, T0);
        var historique = Echanges(EchangeAgent("avant", T0));
        await essai.Depot.Enregistrer(avant, historique, null, Annulation);
        var apres = Complete(1, T0);

        await Assert.ThrowsAnyAsync<Exception>(async () => await essai.Depot.Enregistrer(
            apres, Echanges(EchangeAgent("écrit puis annulé", T0), EchangeIA(null!, T0)), null, Annulation));

        Assert.Equal(avant, await essai.Depot.Lire(avant.Id, Annulation));
        Assert.Equal(historique, await essai.Depot.LireHistorique(avant.Id, Annulation));
    }

    // --- Ménage des démonstrations (lot E3, DEB-Q148) ---

    [Fact]
    public async Task ToutSupprimer_vide_les_trois_tables_rend_le_nombre_de_fiches_et_libere_les_numeros()
    {
        using var essai = new BaseTemporaire();
        var a = Brouillon(1, T0);
        var b = Soumise(2, T0, "EB-2026-0007");
        await essai.Depot.Enregistrer(a, Echanges(EchangeAgent("a1", T0)), new Transition(null, Statut.Brouillon, "Camille Martin", T0), Annulation);
        await essai.Depot.Enregistrer(b with { Statut = Statut.Brouillon, Numero = null }, Echanges(EchangeAgent("b1", T0)), new Transition(null, Statut.Brouillon, "Camille Martin", T0), Annulation);
        await essai.Depot.Enregistrer(b, Echanges(EchangeIA("b2", T0)), new Transition(Statut.Brouillon, Statut.Soumise, "Camille Martin", T0), Annulation);

        var supprimees = await new DepotFichesSqlite(essai.Options).ToutSupprimer(Annulation);

        Assert.Equal(2, supprimees);
        Assert.Equal(
            new object?[] { 0L, 0L, 0L },
            new[]
            {
                essai.Scalaire("SELECT COUNT(*) FROM Fiches;"),
                essai.Scalaire("SELECT COUNT(*) FROM Echanges;"),
                essai.Scalaire("SELECT COUNT(*) FROM Transitions;"),
            });
        Assert.Empty(await essai.Depot.Lister(Annulation));
        Assert.Null(await essai.Depot.DernierNumero(Annulation));

        // Index unique du numéro libéré : le même numéro peut être attribué à nouveau (numérotation repartie de zéro).
        var reprise = Soumise(3, T0, "EB-2026-0007");
        await essai.Depot.Enregistrer(reprise, Echanges(), null, Annulation);
        Assert.Equal(reprise, await essai.Depot.Lire(reprise.Id, Annulation));
        Assert.Equal(SchemaFiches.Version, essai.Scalaire("PRAGMA user_version;"));
    }

    [Fact]
    public async Task ToutSupprimer_sur_une_base_vide_rend_zero()
    {
        using var essai = new BaseTemporaire();
        Assert.Equal(0, await essai.Depot.ToutSupprimer(Annulation));
    }

    [Fact]
    public async Task ToutSupprimer_en_panne_leve_et_ne_supprime_rien()
    {
        // Base au schéma 1, non migrée : la table Transitions manque, la première instruction échoue (panne, DEB-Q22).
        using var essai = new BaseTemporaire(1);
        essai.Executer(
            "INSERT INTO Fiches (Id, Demandeur, Statut, CreeeLe, Contenu) VALUES (x'00000000000000000000000000000001', 'Camille Martin', 0, 0, '{}');" +
            "INSERT INTO Echanges (FicheId, Rang, Auteur, Texte, Le) VALUES (x'00000000000000000000000000000001', 1, 0, 'a1', 0);");

        await Assert.ThrowsAsync<SqliteException>(async () => await essai.Depot.ToutSupprimer(Annulation));

        Assert.Equal(
            new object?[] { 1L, 1L },
            new[] { essai.Scalaire("SELECT COUNT(*) FROM Fiches;"), essai.Scalaire("SELECT COUNT(*) FROM Echanges;") });
    }

    [Fact]
    public async Task Une_demande_annulee_leve_avant_toute_ecriture()
    {
        using var essai = new BaseTemporaire();
        using var source = new CancellationTokenSource();
        await source.CancelAsync();
        var fiche = Brouillon(1, T0);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await essai.Depot.Lire(fiche.Id, source.Token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await essai.Depot.LireHistorique(fiche.Id, source.Token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await essai.Depot.LireTransitions(fiche.Id, source.Token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await essai.Depot.Enregistrer(fiche, Echanges(), null, source.Token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await essai.Depot.Lister(source.Token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await essai.Depot.InstantsEchanges(source.Token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await essai.Depot.DernierNumero(source.Token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await essai.Depot.ToutSupprimer(source.Token));
        Assert.Equal(0L, essai.Scalaire("SELECT COUNT(*) FROM Fiches;"));
    }
}
