using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain.Fiches;
using ExpressionBesoin.Infrastructure.Fiches;
using Microsoft.Data.Sqlite;

namespace ExpressionBesoin.Infrastructure.Tests.Fiches;

public sealed class SchemaFichesTests
{
    /// <summary>Tables, index et leur SQL, par nom : ce qu'une base neuve et une base migrée doivent avoir en commun.</summary>
    private const string Structure = "SELECT type || '|' || name || '|' || IFNULL(sql, '') FROM sqlite_schema ORDER BY name;";

    /// <summary>Colonnes de <c>Fiches</c> dans l'ordre, avec leur type : relevé du schéma courant (lots X1, Y1).</summary>
    private const string ColonnesDeFiches = "SELECT group_concat(name || ' ' || type, ', ') FROM (SELECT name, type FROM pragma_table_info('Fiches') ORDER BY cid);";

    /// <summary>
    /// Attendu écrit à la main d'après DEB-Q274 et DEB-Q306 : les huit colonnes d'I1, les deux du classement, celle du
    /// login du créateur, puis celle de la version (lot CE1).
    /// </summary>
    private const string ColonnesFiches =
        "Id BLOB, Numero TEXT, Intitule TEXT, Demandeur TEXT, Statut INTEGER, CreeeLe INTEGER, ConfirmeeLe INTEGER, Contenu TEXT, Categorie TEXT, CategorieNette INTEGER, CreePar TEXT, Version INTEGER";

    /// <summary>Colonnes d'<c>Echanges</c> : les cinq d'I1, puis celle du modèle (lot HY13, DEB-Q453), écrites à la main.</summary>
    private const string ColonnesEchanges = "FicheId BLOB, Rang INTEGER, Auteur INTEGER, Texte TEXT, Le INTEGER, Modele TEXT";

    private const string ColonnesDEchanges = "SELECT group_concat(name || ' ' || type, ', ') FROM (SELECT name, type FROM pragma_table_info('Echanges') ORDER BY cid);";

    // --- Plan de mise à niveau (pur) ---

    [Fact]
    public void Planifier_une_base_neuve_creation_complete_en_mode_WAL()
    {
        var plan = SchemaFiches.Planifier(0);

        Assert.NotNull(plan);
        Assert.True(plan.PoserWal);
        Assert.Equal(SchemaFiches.Creation, plan.Script);
    }

    [Fact]
    public void Planifier_une_base_au_schema_1_migration_vers_6_sans_toucher_au_mode()
    {
        var plan = SchemaFiches.Planifier(1);

        Assert.NotNull(plan);
        Assert.False(plan.PoserWal);
        Assert.Equal(SchemaFiches.Migration1Vers6, plan.Script);
    }

    [Fact]
    public void Planifier_une_base_au_schema_2_migration_vers_6_sans_toucher_au_mode()
    {
        var plan = SchemaFiches.Planifier(2);

        Assert.NotNull(plan);
        Assert.False(plan.PoserWal);
        Assert.Equal(SchemaFiches.Migration2Vers6, plan.Script);
    }

    [Fact]
    public void Planifier_une_base_au_schema_3_migration_vers_6_sans_toucher_au_mode()
    {
        var plan = SchemaFiches.Planifier(3);

        Assert.NotNull(plan);
        Assert.False(plan.PoserWal);
        Assert.Equal(SchemaFiches.Migration3Vers6, plan.Script);
    }

    [Fact]
    public void Planifier_une_base_au_schema_4_migration_vers_6_sans_toucher_au_mode()
    {
        var plan = SchemaFiches.Planifier(4);

        Assert.NotNull(plan);
        Assert.False(plan.PoserWal);
        Assert.Equal(SchemaFiches.Migration4Vers6, plan.Script);
    }

    [Fact]
    public void Planifier_une_base_au_schema_5_migration_vers_6_sans_toucher_au_mode()
    {
        var plan = SchemaFiches.Planifier(5);

        Assert.NotNull(plan);
        Assert.False(plan.PoserWal);
        Assert.Equal(SchemaFiches.Migration5Vers6, plan.Script);
    }

    [Fact]
    public void Planifier_une_base_au_schema_courant_rien_a_faire()
    {
        Assert.Equal(6L, SchemaFiches.Version);
        Assert.Null(SchemaFiches.Planifier(6));
    }

    [Theory]
    [InlineData(7L)]
    [InlineData(-1L)]
    public void Planifier_leve_pour_une_version_inconnue(long version)
    {
        var erreur = Assert.Throws<InvalidOperationException>(() => SchemaFiches.Planifier(version));

        Assert.Equal($"Base de fiches au schéma {version} : seuls les schémas 1 à 6 sont connus de cette version.", erreur.Message);
    }

    // --- Initialiser : création, migration, base inconnue ---

    [Fact]
    public void Initialiser_cree_le_schema_courant_en_mode_WAL()
    {
        using var essai = new BaseTemporaire();

        Assert.Equal(6L, essai.Scalaire("PRAGMA user_version;"));
        Assert.Equal("wal", essai.Scalaire("PRAGMA journal_mode;"));
        Assert.Equal(3L, essai.Scalaire("SELECT COUNT(*) FROM sqlite_schema WHERE type = 'table';"));
        Assert.Equal(1L, essai.Scalaire("SELECT COUNT(*) FROM sqlite_schema WHERE name = 'IX_Fiches_Numero';"));
        Assert.Equal(1L, essai.Scalaire("SELECT COUNT(*) FROM sqlite_schema WHERE name = 'Transitions';"));
        Assert.Equal(new[] { ColonnesFiches }, Lignes(essai, ColonnesDeFiches).ToArray());
        Assert.Equal(new[] { ColonnesEchanges }, Lignes(essai, ColonnesDEchanges).ToArray());
    }

    [Fact]
    public async Task Initialiser_une_seconde_fois_ne_touche_pas_aux_donnees()
    {
        using var essai = new BaseTemporaire();
        var fiche = Essais.Brouillon(1, Essais.T0);
        var creation = new Transition(null, Statut.Brouillon, "Camille Martin", Essais.T0);
        await essai.Depot.Enregistrer(fiche, Essais.Echanges(), creation, Essais.Annulation);

        var autre = new DepotFichesSqlite(essai.Options);
        autre.Initialiser();

        Assert.Equal(fiche, await autre.Lire(fiche.Id, Essais.Annulation));
        Assert.Equal(new[] { creation }, (await autre.LireTransitions(fiche.Id, Essais.Annulation)).ToArray());
        Assert.Equal(6L, essai.Scalaire("PRAGMA user_version;"));
    }

    [Fact]
    public async Task Initialiser_migre_une_base_au_schema_1_sans_perte_et_comme_une_base_neuve()
    {
        using var ancienne = new BaseTemporaire(1);
        var fiche = Essais.Reprise(1, Essais.T0, "EB-2026-0001") with { Classement = new Classement(Categorie.Applications, true) };
        var echange = Essais.EchangeAgent("avant la migration", Essais.T0);
        var echanges = Essais.Echanges(echange);
        ancienne.EcrireCommeAvantX1(fiche, echange);
        Assert.Equal(1L, ancienne.Scalaire("PRAGMA user_version;"));
        Assert.Equal(0L, ancienne.Scalaire("SELECT COUNT(*) FROM sqlite_schema WHERE name = 'Transitions';"));

        var migree = new DepotFichesSqlite(ancienne.Options);
        migree.Initialiser();

        Assert.Equal(6L, ancienne.Scalaire("PRAGMA user_version;"));
        Assert.Equal("wal", ancienne.Scalaire("PRAGMA journal_mode;"));
        Assert.Equal(fiche, await migree.Lire(fiche.Id, Essais.Annulation));
        Assert.Equal(echanges, await migree.LireHistorique(fiche.Id, Essais.Annulation));
        Assert.Empty(await migree.LireTransitions(fiche.Id, Essais.Annulation));
        Assert.Equal(new[] { ResumeFiche.De(fiche) }, (await migree.Lister(Essais.Annulation)).ToArray());
        using var neuve = new BaseTemporaire();
        Assert.Equal(Lignes(neuve, Structure), Lignes(ancienne, Structure));

        var soumission = new Transition(Statut.Brouillon, Statut.Soumise, "Camille Martin", Essais.T0.AddDays(1));
        await migree.Enregistrer(fiche with { Statut = Statut.Soumise }, Essais.Echanges(), soumission, Essais.Annulation);
        Assert.Equal(new[] { soumission }, (await migree.LireTransitions(fiche.Id, Essais.Annulation)).ToArray());
    }

    /// <summary>
    /// Schéma 2 → 6 (lots X1, Y1, CE1, HY13, DEB-Q274) : fiches classées AVANT la migration (nette ou non) lues avec leur catégorie,
    /// fiche sans classement lue sans ; colonnes remplies d'après le contenu (valeurs écrites à la main) ; contenu, échanges
    /// et transitions gardés ; structure égale à celle d'une base neuve ; écriture suivante sur le schéma 6.
    /// </summary>
    [Fact]
    public async Task Initialiser_migre_une_base_au_schema_2_colonnes_du_classement_remplies_d_apres_le_contenu()
    {
        using var ancienne = new BaseTemporaire(2);
        var nette = Essais.Validee(1, Essais.T0, "EB-2026-0001") with { Classement = new Classement(Categorie.ReseauTelephonie, true) };
        var incertaine = Essais.Brouillon(2, Essais.T0.AddHours(1)) with { Classement = new Classement(Categorie.ComptesAcces, false) };
        var sansClassement = Essais.Brouillon(3, Essais.T0.AddHours(2));
        var echange = Essais.EchangeAgent("avant la migration", Essais.T0);
        ancienne.EcrireCommeAvantX1(nette, echange);
        ancienne.EcrireCommeAvantX1(incertaine);
        ancienne.EcrireCommeAvantX1(sansClassement);
        var creation = new Transition(null, Statut.Brouillon, "Camille Martin", Essais.T0);
        using (var connexion = ancienne.Brute())
        {
            using var commande = connexion.CreateCommand();
            commande.CommandText = SchemaFiches.AjoutTransition;
            commande.Parameters.Add("$id", SqliteType.Blob).Value = nette.Id;
            commande.Parameters.Add("$avant", SqliteType.Integer).Value = DBNull.Value;
            commande.Parameters.Add("$apres", SqliteType.Integer).Value = 0;
            commande.Parameters.Add("$acteur", SqliteType.Text).Value = "Camille Martin";
            commande.Parameters.Add("$le", SqliteType.Integer).Value = Essais.TicksT0;
            commande.ExecuteNonQuery();
        }

        var migree = new DepotFichesSqlite(ancienne.Options);
        migree.Initialiser();

        Assert.Equal(6L, ancienne.Scalaire("PRAGMA user_version;"));
        Assert.Equal(
            new[] { "000000000003||", "000000000002|comptesAcces|0", "000000000001|reseauTelephonie|1" },
            Lignes(ancienne, "SELECT substr(hex(Id), 21) || '|' || IFNULL(Categorie, '') || '|' || IFNULL(CategorieNette, '') FROM Fiches ORDER BY CreeeLe DESC;").ToArray());
        Assert.Equal(
            new[] { ResumeFiche.De(sansClassement), ResumeFiche.De(incertaine), ResumeFiche.De(nette) },
            (await migree.Lister(Essais.Annulation)).ToArray());
        Assert.Equal(new Classement(Categorie.ReseauTelephonie, true), (await migree.Lister(Essais.Annulation))[2].Classement);
        Assert.Equal(nette, await migree.Lire(nette.Id, Essais.Annulation));
        Assert.Equal(Essais.Echanges(echange), await migree.LireHistorique(nette.Id, Essais.Annulation));
        Assert.Equal(new[] { creation }, (await migree.LireTransitions(nette.Id, Essais.Annulation)).ToArray());
        using var neuve = new BaseTemporaire();
        Assert.Equal(Lignes(neuve, Structure), Lignes(ancienne, Structure));

        var reclassee = incertaine with { Classement = new Classement(Categorie.Materiel, true) };
        await migree.Enregistrer(reclassee, Essais.Echanges(), null, Essais.Annulation);
        Assert.Equal(ResumeFiche.De(reclassee), (await migree.Lister(Essais.Annulation))[1]);
    }

    /// <summary>
    /// Schéma 3 → 6 (lots Y1, CE1, HY13, DEB-Q306) : fiches écrites avant Y lues sans login (colonne NULL) ; contenu qui porterait déjà
    /// un login (seul le codec l'écrit) recopié dans la colonne ; classement, contenu, échanges et transitions gardés ;
    /// structure égale à celle d'une base neuve ; écriture suivante sur le schéma 6.
    /// </summary>
    [Fact]
    public async Task Initialiser_migre_une_base_au_schema_3_colonne_du_login_remplie_d_apres_le_contenu()
    {
        using var ancienne = new BaseTemporaire(3);
        var classee = Essais.Validee(1, Essais.T0, "EB-2026-0001") with { Classement = new Classement(Categorie.Materiel, true) };
        var sansLogin = Essais.Brouillon(2, Essais.T0.AddHours(1));
        var brouillon = Essais.Brouillon(3, Essais.T0.AddHours(2));
        var avecLogin = brouillon with { EnTete = brouillon.EnTete with { CreePar = @"ESSAI\agent.essai" } };
        ancienne.EcrireCommeAvantY1(classee);
        ancienne.EcrireCommeAvantY1(sansLogin);
        ancienne.EcrireCommeAvantY1(avecLogin);
        Assert.Equal(3L, ancienne.Scalaire("PRAGMA user_version;"));
        Assert.Equal(0L, ancienne.Scalaire("SELECT COUNT(*) FROM pragma_table_info('Fiches') WHERE name = 'CreePar';"));

        var migree = new DepotFichesSqlite(ancienne.Options);
        migree.Initialiser();

        Assert.Equal(6L, ancienne.Scalaire("PRAGMA user_version;"));
        Assert.Equal(
            new[] { "000000000003|ESSAI\\agent.essai", "000000000002|(NULL)", "000000000001|(NULL)" },
            Lignes(ancienne, "SELECT substr(hex(Id), 21) || '|' || IFNULL(CreePar, '(NULL)') FROM Fiches ORDER BY CreeeLe DESC;").ToArray());
        Assert.Equal(
            new[] { ResumeFiche.De(avecLogin), ResumeFiche.De(sansLogin), ResumeFiche.De(classee) },
            (await migree.Lister(Essais.Annulation)).ToArray());
        Assert.Equal(new Classement(Categorie.Materiel, true), (await migree.Lister(Essais.Annulation))[2].Classement);
        Assert.Equal(classee, await migree.Lire(classee.Id, Essais.Annulation));
        Assert.Equal(avecLogin, await migree.Lire(avecLogin.Id, Essais.Annulation));
        using var neuve = new BaseTemporaire();
        Assert.Equal(Lignes(neuve, Structure), Lignes(ancienne, Structure));

        var creee = sansLogin with { EnTete = sansLogin.EnTete with { CreePar = @"ESSAI\autre" } };
        await migree.Enregistrer(creee, Essais.Echanges(), null, Essais.Annulation);
        Assert.Equal(@"ESSAI\autre", (await migree.Lister(Essais.Annulation))[1].CreePar);
    }

    /// <summary>
    /// Schéma 4 → 6 (lots CE1, HY13, DEB-Q423), celui du serveur publié en décembre 2026 : version 1 pour chaque fiche, contenus
    /// INCHANGÉS à l'octet, structure égale à celle d'une base neuve ; la fiche se poursuit, sa version avance.
    /// </summary>
    [Fact]
    public async Task Initialiser_migre_une_base_au_schema_4_version_1_partout_et_contenus_a_l_octet()
    {
        using var ancienne = new BaseTemporaire(4);
        var validee = Essais.Validee(1, Essais.T0, "EB-2026-0001") with { Classement = new Classement(Categorie.Materiel, true) };
        var brouillon = Essais.Brouillon(2, Essais.T0.AddHours(1));
        ancienne.EcrireCommeAvantY1(validee);
        ancienne.EcrireCommeAvantY1(brouillon);
        const string contenus = "SELECT hex(Id) || '|' || Contenu FROM Fiches ORDER BY CreeeLe;";
        var avant = Lignes(ancienne, contenus);
        Assert.Equal(4L, ancienne.Scalaire("PRAGMA user_version;"));

        var migree = new DepotFichesSqlite(ancienne.Options);
        migree.Initialiser();

        Assert.Equal(6L, ancienne.Scalaire("PRAGMA user_version;"));
        Assert.Equal(2, avant.Count);
        Assert.Equal(avant, Lignes(ancienne, contenus));
        Assert.Equal(new FicheVersionnee(validee, 1), await migree.LireVersionnee(validee.Id, Essais.Annulation));
        using var neuve = new BaseTemporaire();
        Assert.Equal(Lignes(neuve, Structure), Lignes(ancienne, Structure));

        var reponse = Essais.Echanges(Essais.EchangeAgent("suite", Essais.T0.AddDays(20)));
        Assert.Equal(IssueEcriture.Ecrite, await migree.Remplacer(brouillon, 1, reponse, null, Essais.Annulation));
        Assert.Equal(new FicheVersionnee(brouillon, 2), await migree.LireVersionnee(brouillon.Id, Essais.Annulation));
    }

    /// <summary>
    /// Schéma 5 → 6 (lot HY13, DEB-Q453), celui de l'IIS local : échanges gardés, SANS modèle (rien n'est deviné), fiches et
    /// versions inchangées, structure égale à celle d'une base neuve ; la réponse suivante porte le sien, l'historique ancien
    /// reste lisible et la liste n'en tire que ce modèle.
    /// </summary>
    [Fact]
    public async Task Initialiser_migre_une_base_au_schema_5_echanges_gardes_sans_modele()
    {
        using var ancienne = new BaseTemporaire(5);
        var fiche = Essais.Brouillon(1, Essais.T0) with { Classement = new Classement(Categorie.Materiel, true) };
        var agent = Essais.EchangeAgent("avant HY13", Essais.T0);
        var reponse = Essais.EchangeIA("réponse d'avant HY13", Essais.T0.AddSeconds(3));
        ancienne.EcrireCommeAvantY1(fiche);
        ancienne.EcrireEchangesCommeAvantHY13(fiche.Id, agent, reponse);
        ancienne.Executer("UPDATE Fiches SET Version = 7;");
        const string contenus = "SELECT hex(Id) || '|' || Contenu FROM Fiches;";
        const string textes = "SELECT Rang || '|' || Auteur || '|' || Texte || '|' || Le FROM Echanges ORDER BY FicheId, Rang;";
        var avant = (Lignes(ancienne, contenus), Lignes(ancienne, textes));
        Assert.Equal(5L, ancienne.Scalaire("PRAGMA user_version;"));
        Assert.Equal(0L, ancienne.Scalaire("SELECT COUNT(*) FROM pragma_table_info('Echanges') WHERE name = 'Modele';"));

        var migree = new DepotFichesSqlite(ancienne.Options);
        migree.Initialiser();

        Assert.Equal(6L, ancienne.Scalaire("PRAGMA user_version;"));
        Assert.Equal(avant.Item1, Lignes(ancienne, contenus));
        Assert.Equal(avant.Item2, Lignes(ancienne, textes));
        Assert.Equal(new FicheVersionnee(fiche, 7), await migree.LireVersionnee(fiche.Id, Essais.Annulation));
        Assert.Equal(Essais.Echanges(agent, reponse), await migree.LireHistorique(fiche.Id, Essais.Annulation));
        using var neuve = new BaseTemporaire();
        Assert.Equal(Lignes(neuve, Structure), Lignes(ancienne, Structure));

        var suite = Essais.Echanges(
            Essais.EchangeAgent("suite", Essais.T0.AddDays(1)),
            Essais.EchangeIA("réponse", Essais.T0.AddDays(1).AddSeconds(2)) with { Modele = "gemma-4-31b-it" });
        Assert.Equal(IssueEcriture.Ecrite, await migree.Remplacer(fiche, 7, suite, null, Essais.Annulation));
        Assert.Equal(Essais.Echanges(agent, reponse, suite[0], suite[1]), await migree.LireHistorique(fiche.Id, Essais.Annulation));
        Assert.Equal(
            new[] { null, null, null, "gemma-4-31b-it" },
            (await migree.InstantsEchanges(Essais.Annulation)).Select(instant => instant.Modele).ToArray());
    }

    [Fact]
    public void Initialiser_leve_pour_une_base_d_une_autre_version()
    {
        using var essai = new BaseTemporaire();
        essai.Scalaire("PRAGMA user_version = 7;");

        Assert.Throws<InvalidOperationException>(() => new DepotFichesSqlite(essai.Options).Initialiser());
        Assert.Equal(7L, essai.Scalaire("PRAGMA user_version;"));
    }

    // --- Contrainte du cycle de vie ---

    [Fact]
    public async Task La_contrainte_du_schema_admet_exactement_les_paires_du_Domaine()
    {
        using var essai = new BaseTemporaire();
        var fiche = Essais.Brouillon(1, Essais.T0);
        await essai.Depot.Enregistrer(fiche, Essais.Echanges(), null, Essais.Annulation);
        var avants = new Statut?[] { null }.Concat(Enum.GetValues<Statut>().Select(statut => (Statut?)statut)).ToArray();
        var admisesParLeSchema = new List<string>();
        var admisesParLeDomaine = new List<string>();

        using var connexion = essai.Brute();
        foreach (var avant in avants)
        {
            foreach (var apres in Enum.GetValues<Statut>())
            {
                var paire = $"{avant?.ToString() ?? "aucun"} → {apres}";
                using var commande = connexion.CreateCommand();
                commande.CommandText = SchemaFiches.AjoutTransition;
                commande.Parameters.Add("$id", SqliteType.Blob).Value = fiche.Id;
                commande.Parameters.Add("$avant", SqliteType.Integer).Value = avant is { } statut ? (int)statut : DBNull.Value;
                commande.Parameters.Add("$apres", SqliteType.Integer).Value = (int)apres;
                commande.Parameters.Add("$acteur", SqliteType.Text).Value = "x";
                commande.Parameters.Add("$le", SqliteType.Integer).Value = Essais.TicksT0;
                try
                {
                    commande.ExecuteNonQuery();
                    admisesParLeSchema.Add(paire);
                }
                catch (SqliteException erreur) when (erreur.SqliteErrorCode == 19)
                {
                    // SQLITE_CONSTRAINT : paire refusée par la contrainte CHECK.
                }

                try
                {
                    Transitions.EtapeDe(new Transition(avant, apres, "x", Essais.T0));
                    admisesParLeDomaine.Add(paire);
                }
                catch (InvalidOperationException)
                {
                }
            }
        }

        Assert.Equal(30, avants.Length * Enum.GetValues<Statut>().Length);
        Assert.Equal(6, admisesParLeSchema.Count);
        Assert.Equal(admisesParLeDomaine, admisesParLeSchema);
    }

    // --- Plans de requête ---

    [Fact]
    public void Lister_parcourt_l_index_des_dates_sans_tri()
    {
        using var essai = new BaseTemporaire();

        var plan = Plan(essai, SchemaFiches.Liste);

        Assert.Contains(plan, etape => etape.Contains("USING INDEX IX_Fiches_CreeeLe", StringComparison.Ordinal));
        Assert.DoesNotContain(plan, etape => etape.Contains("TEMP B-TREE", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(SchemaFiches.Historique)]
    [InlineData(SchemaFiches.LectureTransitions)]
    public void Historique_et_transitions_se_lisent_par_la_cle_primaire_sans_tri(string requete)
    {
        using var essai = new BaseTemporaire();

        var plan = Plan(essai, requete);

        Assert.Contains(plan, etape => etape.Contains("USING PRIMARY KEY (FicheId=?)", StringComparison.Ordinal));
        Assert.DoesNotContain(plan, etape => etape.Contains("TEMP B-TREE", StringComparison.Ordinal));
    }

    [Fact]
    public void Les_instants_des_echanges_se_lisent_par_un_balayage_de_la_cle_primaire_sans_tri()
    {
        using var essai = new BaseTemporaire();

        var plan = Plan(essai, SchemaFiches.InstantsEchanges);

        Assert.Contains(plan, etape => etape.StartsWith("SCAN Echanges", StringComparison.Ordinal));
        Assert.DoesNotContain(plan, etape => etape.Contains("TEMP B-TREE", StringComparison.Ordinal));
    }

    private static List<string> Plan(BaseTemporaire essai, string requete)
    {
        using var connexion = essai.Brute();
        using var commande = connexion.CreateCommand();
        commande.CommandText = "EXPLAIN QUERY PLAN " + requete;
        commande.Parameters.Add("$id", SqliteType.Blob).Value = Essais.IdReference;
        var etapes = new List<string>();
        using var lecteur = commande.ExecuteReader();
        while (lecteur.Read())
        {
            etapes.Add(lecteur.GetString(3));
        }

        return etapes;
    }

    private static List<string> Lignes(BaseTemporaire essai, string requete)
    {
        using var connexion = essai.Brute();
        using var commande = connexion.CreateCommand();
        commande.CommandText = requete;
        var lignes = new List<string>();
        using var lecteur = commande.ExecuteReader();
        while (lecteur.Read())
        {
            lignes.Add(lecteur.GetString(0));
        }

        return lignes;
    }
}
