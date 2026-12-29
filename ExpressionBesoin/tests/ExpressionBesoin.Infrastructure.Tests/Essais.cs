using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;
using ExpressionBesoin.Infrastructure.Fiches;
using ExpressionBesoin.Infrastructure.Sqlite;
using Microsoft.Data.Sqlite;

namespace ExpressionBesoin.Infrastructure.Tests;

/// <summary>Données d'essai fictives et aides communes aux tests de l'Infrastructure.</summary>
internal static class Essais
{
    /// <summary>20/11/2026 9 h UTC ; ticks recalculés hors .NET (réplique Python) : <see cref="TicksT0"/>.</summary>
    public static readonly DateTimeOffset T0 = new(2026, 11, 20, 9, 0, 0, TimeSpan.Zero);

    public const long TicksT0 = 639307620000000000;

    /// <summary>Identifiant de la fiche de référence ; octets BLOB attendus (ordre de <c>Guid.ToByteArray</c>) :</summary>
    public static readonly Guid IdReference = new("6f1c2b3a-0000-4000-8000-0000000000c1");

    public const string OctetsIdReference = "3A2B1C6F0000004080000000000000C1";

    public static CancellationToken Annulation => TestContext.Current.CancellationToken;

    public static Guid IdNumero(int numero) => new($"6f1c2b3a-0000-4000-8000-{numero:x12}");

    public static EnTete EnTeteFictif(DateTimeOffset creeeLe) => new("Camille Martin", "Bureau 1A", "Dominique Bernard", creeeLe);

    public static T Valeur<T>(Resultat<T> resultat) =>
        resultat.Match(valeur => valeur, refus => throw new InvalidOperationException("Refus inattendu : " + refus.Code));

    public static FicheBesoin Brouillon(int numero, DateTimeOffset creeeLe) => Fiche.Creer(IdNumero(numero), EnTeteFictif(creeeLe));

    /// <summary>
    /// Brouillon complet : rubriques obligatoires saisies (« valeur de &lt;code&gt; »), solution envisagée acceptée de
    /// l'IA, contraintes saisies.
    /// </summary>
    public static FicheBesoin Complete(int numero, DateTimeOffset creeeLe)
    {
        var fiche = Brouillon(numero, creeeLe);
        foreach (var definition in Catalogue.Toutes)
        {
            if (definition.Obligatoire)
            {
                fiche = Valeur(Fiche.ModifierChamp(fiche, definition.Rubrique, "valeur de " + definition.Code));
            }
        }

        fiche = Valeur(Fiche.AppliquerPropositions(
            fiche,
            ListeImmuable<PropositionRubrique>.Vide.Ajouter(
                new PropositionRubrique(Rubrique.SolutionEnvisagee, new Proposition("Portail unique", "citée par l'agent")))));
        fiche = Valeur(Fiche.AccepterProposition(fiche, Rubrique.SolutionEnvisagee));
        return Valeur(Fiche.ModifierChamp(fiche, Rubrique.Contraintes, "Avant juin"));
    }

    public static FicheBesoin Soumise(int numero, DateTimeOffset creeeLe, string numeroFiche) =>
        Valeur(Cycle.Soumettre(Complete(numero, creeeLe), true, numeroFiche, creeeLe.AddHours(1)));

    public static FicheBesoin Validee(int numero, DateTimeOffset creeeLe, string numeroFiche) =>
        Valeur(Cycle.Decider(Soumise(numero, creeeLe, numeroFiche), TypeDecision.Valider, "Dominique Bernard", null, creeeLe.AddHours(2)));

    /// <summary>
    /// Retour pour complément, reprise, puis une proposition de l'IA en attente : liste de décisions avec commentaire,
    /// numéro gardé, rubrique « Proposée ».
    /// </summary>
    public static FicheBesoin Reprise(int numero, DateTimeOffset creeeLe, string numeroFiche)
    {
        var fiche = Valeur(Cycle.Decider(
            Soumise(numero, creeeLe, numeroFiche), TypeDecision.DemanderComplements, "Dominique Bernard", "Chiffrer", creeeLe.AddHours(2)));
        fiche = Valeur(Cycle.Reprendre(fiche));
        return Valeur(Fiche.AppliquerPropositions(
            fiche,
            ListeImmuable<PropositionRubrique>.Vide.Ajouter(
                new PropositionRubrique(Rubrique.Echeance, new Proposition("Juin 2027", "saison des contrôles")))));
    }

    /// <summary>
    /// Fiche de référence du format JSON, construite champ par champ (le codec ne juge pas la cohérence métier) :
    /// guillemets, apostrophes, accents, saut de ligne, fraction de seconde.
    /// </summary>
    public static FicheBesoin Reference()
    {
        var champs = ListeImmuable<Champ>.De(Enumerable.Repeat(Champ.Initial, Catalogue.Toutes.Length))
            .Remplacer((int)Rubrique.Application, new Champ("Outil de contrôle \"Vigie\"", Origine.Manuelle, null))
            .Remplacer((int)Rubrique.Intitule, new Champ("Contrôle e-commerce", Origine.AccepteeIA, null))
            .Remplacer((int)Rubrique.Difficultes, new Champ(null, Origine.Vide, new Proposition("Délais d'instruction", "cité par l'agent")));
        return new FicheBesoin(
            IdReference,
            "EB-2026-0007",
            Statut.ACompleter,
            EnTeteFictif(T0),
            champs,
            new DateTimeOffset(2026, 11, 20, 10, 15, 30, 500, TimeSpan.Zero),
            ListeImmuable<Decision>.Vide.Ajouter(new Decision(
                TypeDecision.DemanderComplements, "Dominique Bernard", T0.AddHours(2), "Préciser le volume\nde dossiers")));
    }

    /// <summary>JSON de <see cref="Reference"/>, écrit à la main (pas recopié de la sortie du codec).</summary>
    public const string JsonReference =
        """{"v":1,"id":"6f1c2b3a-0000-4000-8000-0000000000c1","numero":"EB-2026-0007","statut":"ACompleter","enTete":{"demandeur":"Camille Martin","bureau":"Bureau 1A","valideur":"Dominique Bernard","creeeLe":"2026-11-20T09:00:00+00:00"},"champs":{"application":{"valeur":"Outil de contrôle \"Vigie\"","origine":"Manuelle"},"intitule":{"valeur":"Contrôle e-commerce","origine":"AccepteeIA"},"difficultes":{"proposition":{"valeur":"Délais d'instruction","justification":"cité par l'agent"}}},"confirmeeLe":"2026-11-20T10:15:30.5+00:00","decisions":[{"type":"DemanderComplements","auteur":"Dominique Bernard","le":"2026-11-20T11:00:00+00:00","commentaire":"Préciser le volume\nde dossiers"}]}""";

    /// <summary>JSON du brouillon vierge <c>Brouillon(1, T0)</c> : propriétés nulles et champs initiaux omis.</summary>
    public const string JsonBrouillonVierge =
        """{"v":1,"id":"6f1c2b3a-0000-4000-8000-000000000001","statut":"Brouillon","enTete":{"demandeur":"Camille Martin","bureau":"Bureau 1A","valideur":"Dominique Bernard","creeeLe":"2026-11-20T09:00:00+00:00"},"champs":{},"decisions":[]}""";

    public static Echange EchangeAgent(string texte, DateTimeOffset le) => new(AuteurEchange.Agent, texte, le);

    public static Echange EchangeIA(string texte, DateTimeOffset le) => new(AuteurEchange.IA, texte, le);

    public static ListeImmuable<Echange> Echanges(params Echange[] echanges) => ListeImmuable<Echange>.De(echanges);
}

/// <summary>
/// Mise en place des essais (lot CE1) : écrit un état quel qu'il soit, par les deux opérations du port, à la version courante.
/// Réservé aux tests : la production dit toujours d'après quelle version elle écrit.
/// </summary>
internal static class EcritureEssais
{
    public static async Task Enregistrer(
        this DepotFichesSqlite depot,
        FicheBesoin fiche,
        ListeImmuable<Echange> echanges,
        Transition? transition,
        CancellationToken annulation)
    {
        if (await depot.LireVersionnee(fiche.Id, annulation) is { } lue)
        {
            Assert.Equal(IssueEcriture.Ecrite, await depot.Remplacer(fiche, lue.Version, echanges, transition, annulation));
            return;
        }

        await depot.Creer(fiche, transition, annulation);
        if (echanges.Count > 0)
        {
            Assert.Equal(IssueEcriture.Ecrite, await depot.Remplacer(fiche, FicheVersionnee.Premiere, echanges, null, annulation));
        }
    }
}

/// <summary>
/// Base SQLite neuve au schéma de PRODUCTION (<see cref="DepotFichesSqlite.Initialiser"/>), dans un fichier temporaire
/// supprimé à la fin du test ; sans réservoir de connexions, pour que le fichier se libère.
/// </summary>
internal sealed class BaseTemporaire : IDisposable
{
    public BaseTemporaire()
        : this(SchemaFiches.Version)
    {
    }

    /// <summary>
    /// <paramref name="schema"/> : <see cref="SchemaFiches.Version"/> → base neuve par <see cref="DepotFichesSqlite.Initialiser"/> ;
    /// 1 → base du lot I1 (tables d'origine) ; 2 → base du lot L1 (table <c>Transitions</c> en plus, sans les colonnes du
    /// classement de X1) ; 3 → base du lot X1 (colonnes du classement, sans celle du login de Y1) ; 4 → base du lot Y1 (sans la
    /// colonne de la version de CE1) ; 5 → base du lot CE1 (sans la colonne du modèle de HY13). Une base ancienne est
    /// écrite en mode WAL SANS <see cref="DepotFichesSqlite.Initialiser"/> : point de départ d'une migration (DEB-Q76,
    /// DEB-Q274, DEB-Q306) ; ses fiches s'écrivent par <see cref="EcrireCommeAvantX1"/> (schémas 1 et 2) ou
    /// <see cref="EcrireCommeAvantY1"/> (schémas 3 à 5).
    /// </summary>
    public BaseTemporaire(long schema)
    {
        Depot = new DepotFichesSqlite(Options);
        if (schema == SchemaFiches.Version)
        {
            Depot.Initialiser();
            return;
        }

        Executer(SchemaFiches.ModeWal);
        Executer(schema switch
        {
            1 => SchemaFiches.TablesSchema1 + "PRAGMA user_version = 1;",
            2 => SchemaFiches.TablesSchema1 + SchemaFiches.TableTransitions + "PRAGMA user_version = 2;",
            3 => SchemaFiches.TablesSchema1 + SchemaFiches.TableTransitions + SchemaFiches.ColonnesClassement + "PRAGMA user_version = 3;",
            4 => SchemaFiches.TablesSchema1 + SchemaFiches.TableTransitions + SchemaFiches.ColonnesClassement + SchemaFiches.ColonneCreePar
                + "PRAGMA user_version = 4;",
            5 => SchemaFiches.TablesSchema1 + SchemaFiches.TableTransitions + SchemaFiches.ColonnesClassement + SchemaFiches.ColonneCreePar
                + SchemaFiches.ColonneVersion + "PRAGMA user_version = 5;",
            _ => throw new ArgumentOutOfRangeException(nameof(schema), schema, "Base ancienne : schéma 1 à 5."),
        });
    }

    /// <summary>
    /// Écriture d'une fiche et de ses échanges telle que la faisaient les versions d'avant X1 (schémas 1 et 2) : requête
    /// d'alors, recopiée ici (celle de <see cref="SchemaFiches.Insertion"/> nomme désormais les colonnes du classement).
    /// </summary>
    public void EcrireCommeAvantX1(FicheBesoin fiche, params Echange[] echanges)
    {
        var resume = ResumeFiche.De(fiche);
        using var connexion = Brute();
        using var commande = connexion.CreateCommand();
        commande.CommandText = """
            INSERT INTO Fiches (Id, Numero, Intitule, Demandeur, Statut, CreeeLe, ConfirmeeLe, Contenu)
            VALUES ($id, $numero, $intitule, $demandeur, $statut, $creeeLe, $confirmeeLe, $contenu);
            """;
        commande.Parameters.Add("$id", SqliteType.Blob).Value = resume.Id;
        commande.Parameters.Add("$numero", SqliteType.Text).Value = (object?)resume.Numero ?? DBNull.Value;
        commande.Parameters.Add("$intitule", SqliteType.Text).Value = (object?)resume.Intitule ?? DBNull.Value;
        commande.Parameters.Add("$demandeur", SqliteType.Text).Value = resume.Demandeur;
        commande.Parameters.Add("$statut", SqliteType.Integer).Value = (int)resume.Statut;
        commande.Parameters.Add("$creeeLe", SqliteType.Integer).Value = resume.CreeeLe.UtcTicks;
        commande.Parameters.Add("$confirmeeLe", SqliteType.Integer).Value =
            resume.ConfirmeeLe is { } confirmeeLe ? confirmeeLe.UtcTicks : DBNull.Value;
        commande.Parameters.Add("$contenu", SqliteType.Text).Value = CodecFiche.Encoder(fiche);
        commande.ExecuteNonQuery();
        EcrireEchangesCommeAvantHY13(fiche.Id, echanges);
    }

    /// <summary>
    /// Écriture d'échanges telle que la faisaient les versions d'avant HY13 (schémas 1 à 5) : requête d'alors, recopiée ici
    /// (celle de <see cref="SchemaFiches.AjoutEchange"/> nomme désormais la colonne du modèle).
    /// </summary>
    public void EcrireEchangesCommeAvantHY13(Guid id, params Echange[] echanges)
    {
        using var connexion = Brute();
        using var ajout = connexion.CreateCommand();
        ajout.CommandText = """
            INSERT INTO Echanges (FicheId, Rang, Auteur, Texte, Le)
            SELECT $id, COALESCE(MAX(Rang), 0) + 1, $auteur, $texte, $le FROM Echanges WHERE FicheId = $id;
            """;
        ajout.Parameters.Add("$id", SqliteType.Blob).Value = id;
        var auteur = ajout.Parameters.Add("$auteur", SqliteType.Integer);
        var texte = ajout.Parameters.Add("$texte", SqliteType.Text);
        var le = ajout.Parameters.Add("$le", SqliteType.Integer);
        foreach (var echange in echanges)
        {
            auteur.Value = (int)echange.Auteur;
            texte.Value = echange.Texte;
            le.Value = echange.Le.UtcTicks;
            ajout.ExecuteNonQuery();
        }
    }

    /// <summary>
    /// Écriture d'une fiche telle que la faisaient les versions de X1 à Y0 (schéma 3) : requête d'alors, recopiée ici
    /// (celle de <see cref="SchemaFiches.Insertion"/> nomme désormais la colonne du login) ; contenu du codec courant, qui
    /// porte <c>enTete.creePar</c> si l'en-tête a un login.
    /// </summary>
    public void EcrireCommeAvantY1(FicheBesoin fiche)
    {
        var resume = ResumeFiche.De(fiche);
        var (categorie, nette) = CodecFiche.ColonnesClassement(resume.Classement);
        using var connexion = Brute();
        using var commande = connexion.CreateCommand();
        commande.CommandText = """
            INSERT INTO Fiches (Id, Numero, Intitule, Demandeur, Statut, CreeeLe, ConfirmeeLe, Contenu, Categorie, CategorieNette)
            VALUES ($id, $numero, $intitule, $demandeur, $statut, $creeeLe, $confirmeeLe, $contenu, $categorie, $categorieNette);
            """;
        commande.Parameters.Add("$id", SqliteType.Blob).Value = resume.Id;
        commande.Parameters.Add("$numero", SqliteType.Text).Value = (object?)resume.Numero ?? DBNull.Value;
        commande.Parameters.Add("$intitule", SqliteType.Text).Value = (object?)resume.Intitule ?? DBNull.Value;
        commande.Parameters.Add("$demandeur", SqliteType.Text).Value = resume.Demandeur;
        commande.Parameters.Add("$statut", SqliteType.Integer).Value = (int)resume.Statut;
        commande.Parameters.Add("$creeeLe", SqliteType.Integer).Value = resume.CreeeLe.UtcTicks;
        commande.Parameters.Add("$confirmeeLe", SqliteType.Integer).Value =
            resume.ConfirmeeLe is { } confirmeeLe ? confirmeeLe.UtcTicks : DBNull.Value;
        commande.Parameters.Add("$contenu", SqliteType.Text).Value = CodecFiche.Encoder(fiche);
        commande.Parameters.Add("$categorie", SqliteType.Text).Value = (object?)categorie ?? DBNull.Value;
        commande.Parameters.Add("$categorieNette", SqliteType.Integer).Value = (object?)nette ?? DBNull.Value;
        commande.ExecuteNonQuery();
    }

    public string Chemin { get; } = Path.Combine(Path.GetTempPath(), $"deb-i1-{Guid.NewGuid():N}.db");

    public OptionsSqlite Options => new(Chemin, Pooling: false);

    public DepotFichesSqlite Depot { get; }

    /// <summary>Connexion brute, hors adaptateur, pour lire ce qui est réellement stocké.</summary>
    public SqliteConnection Brute()
    {
        var connexion = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = Chemin, Pooling = false }.ToString());
        connexion.Open();
        return connexion;
    }

    public object? Scalaire(string sql)
    {
        using var connexion = Brute();
        using var commande = connexion.CreateCommand();
        commande.CommandText = sql;
        return commande.ExecuteScalar();
    }

    /// <summary>Toutes les instructions de <paramref name="sql"/>, hors adaptateur.</summary>
    public void Executer(string sql)
    {
        using var connexion = Brute();
        using var commande = connexion.CreateCommand();
        commande.CommandText = sql;
        commande.ExecuteNonQuery();
    }

    public void Dispose()
    {
        foreach (var suffixe in new[] { "", "-wal", "-shm" })
        {
            File.Delete(Chemin + suffixe);
        }
    }
}
