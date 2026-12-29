namespace ExpressionBesoin.Infrastructure.Fiches;

/// <summary>
/// Mise à niveau d'une base (<see cref="SchemaFiches.Planifier"/>) : <paramref name="Script"/> exécuté dans une
/// transaction, précédé du passage en mode WAL pour une base neuve (<paramref name="PoserWal"/>, hors transaction).
/// </summary>
internal sealed record PlanSchema(bool PoserWal, string Script);

/// <summary>
/// Schéma SQLite des fiches et texte des requêtes (DEB-Q12, DEB-Q29). Données pures, rejouées dans les tests sur le
/// schéma de production. Aucun identifiant entre guillemets doubles (et leur lecture comme chaîne est désactivée à
/// l'ouverture : <see cref="Sqlite.ConnexionsSqlite"/>).
/// </summary>
internal static class SchemaFiches
{
    /// <summary>
    /// Version du schéma, <c>PRAGMA user_version</c> : 1 au lot I1, 2 au lot L1 (table <c>Transitions</c>), 3 au lot X1
    /// (colonnes du classement, DEB-Q274), 4 au lot Y1 (colonne du login du créateur, DEB-Q306), 5 au lot CE1 (colonne de la
    /// version de la fiche, DEB-Q423), 6 au lot HY13 (colonne du modèle d'un échange, DEB-Q453).
    /// </summary>
    public const long Version = 6;

    /// <summary>
    /// Tables du schéma 1, INCHANGÉES depuis I1 (une base migrée et une base neuve ont le même schéma, vérifié par test).
    /// <c>Fiches</c> : colonnes de liste dénormalisées (lues par <c>Lister</c> sans désérialiser) et contenu JSON
    /// (<see cref="CodecFiche"/>) ; <c>Id</c> en BLOB de 16 octets, instants en ticks UTC. <c>Echanges</c> : rangée par
    /// (fiche, rang), sans rowid, pour lire un historique d'un seul parcours de plage.
    /// </summary>
    public const string TablesSchema1 = """
        CREATE TABLE Fiches (
            Id          BLOB    NOT NULL PRIMARY KEY,
            Numero      TEXT,
            Intitule    TEXT,
            Demandeur   TEXT    NOT NULL,
            Statut      INTEGER NOT NULL CHECK (Statut BETWEEN 0 AND 4),
            CreeeLe     INTEGER NOT NULL,
            ConfirmeeLe INTEGER,
            Contenu     TEXT    NOT NULL
        ) STRICT;
        CREATE UNIQUE INDEX IX_Fiches_Numero ON Fiches (Numero);
        CREATE INDEX IX_Fiches_CreeeLe ON Fiches (CreeeLe);
        CREATE TABLE Echanges (
            FicheId BLOB    NOT NULL REFERENCES Fiches (Id) ON DELETE CASCADE,
            Rang    INTEGER NOT NULL,
            Auteur  INTEGER NOT NULL CHECK (Auteur IN (0, 1)),
            Texte   TEXT    NOT NULL,
            Le      INTEGER NOT NULL,
            PRIMARY KEY (FicheId, Rang)
        ) STRICT, WITHOUT ROWID;
        """;

    /// <summary>
    /// Cycle de vie (DEB-Q74) : une ligne par changement de statut, rangée par (fiche, rang) comme <c>Echanges</c> ;
    /// statuts en entiers (<c>Avant</c> NULL à la création), instant en ticks UTC, aucun texte libre (DEB-Q66). La
    /// contrainte n'admet que les six transitions du cycle (0 Brouillon, 1 Soumise, 2 Validee, 3 ACompleter, 4 Refusee) :
    /// les mêmes paires que <c>Transitions.EtapeDe</c> du Domaine, vérifié par test sur les trente paires possibles.
    /// Comparaisons par <c>IS</c>, jamais par <c>=</c> : avec <c>Avant</c> NULL, <c>Avant = 0</c> vaut NULL, et une
    /// contrainte CHECK évaluée à NULL est SATISFAITE (création suivie de n'importe quel statut admise : relevé par la
    /// réplique sqlite3 du lot).
    /// </summary>
    public const string TableTransitions = """
        CREATE TABLE Transitions (
            FicheId BLOB    NOT NULL REFERENCES Fiches (Id) ON DELETE CASCADE,
            Rang    INTEGER NOT NULL,
            Avant   INTEGER,
            Apres   INTEGER NOT NULL,
            Acteur  TEXT    NOT NULL,
            Le      INTEGER NOT NULL,
            PRIMARY KEY (FicheId, Rang),
            CHECK ((Avant IS NULL AND Apres = 0)
                OR (Avant IS 0 AND Apres = 1)
                OR (Avant IS 1 AND Apres IN (2, 3, 4))
                OR (Avant IS 3 AND Apres = 0))
        ) STRICT, WITHOUT ROWID;
        """;

    /// <summary>
    /// Colonnes de liste du classement (lot X1, DEB-Q274), dénormalisées comme les autres (<c>Lister</c> ne désérialise
    /// rien) : <c>Categorie</c>, code du catalogue (<c>CodecFiche.ColonnesClassement</c>), <c>CategorieNette</c> 0 ou 1 ;
    /// NULL toutes deux sans classement. Ajoutées par <c>ALTER TABLE</c>, à la création comme à la migration : SQLite
    /// réécrit le texte de la table d'une seule façon, une base neuve et une base migrée ont donc le même schéma par
    /// construction (vérifié par test, comme DEB-Q76).
    /// </summary>
    public const string ColonnesClassement = """
        ALTER TABLE Fiches ADD COLUMN Categorie TEXT;
        ALTER TABLE Fiches ADD COLUMN CategorieNette INTEGER;
        """;

    /// <summary>
    /// Colonnes du classement remplies depuis le contenu JSON (format de <c>CodecFiche</c> : <c>classement</c> facultatif,
    /// <c>categorie</c> par son code, <c>nette</c> booléen, lu 1 ou 0 par <c>json_extract</c>) ; une fiche sans classement
    /// garde NULL. Le contenu n'est écrit que par <c>CodecFiche</c> ; la conduite de <c>json_extract</c> sur un contenu
    /// illisible n'est pas un contrat (le SQLite embarqué n'a pas levé, mesure de X1) : un tel contenu lèverait de toute
    /// façon à la lecture de la fiche (<c>CodecFiche.Decoder</c>, panne du stockage).
    /// </summary>
    public const string RemplissageClassement = """
        UPDATE Fiches SET
            Categorie = json_extract(Contenu, '$.classement.categorie'),
            CategorieNette = json_extract(Contenu, '$.classement.nette');
        """;

    /// <summary>
    /// Colonne de liste du login du créateur (lot Y1, DEB-Q306), dénormalisée comme celles du classement : <c>CreePar</c>,
    /// texte de <c>EnTete.CreePar</c>, NULL sans login (fiche antérieure à Y). Ajoutée par <c>ALTER TABLE</c> à la
    /// création comme à la migration, après les colonnes du classement : même schéma par construction.
    /// </summary>
    public const string ColonneCreePar = "ALTER TABLE Fiches ADD COLUMN CreePar TEXT;";

    /// <summary>
    /// Colonne du login remplie depuis le contenu JSON (format de <c>CodecFiche</c> : <c>enTete.creePar</c> facultatif) ;
    /// une fiche sans login garde NULL, ce qui est le cas de toute fiche écrite avant Y (DEB-Q306).
    /// </summary>
    public const string RemplissageCreePar = "UPDATE Fiches SET CreePar = json_extract(Contenu, '$.enTete.creePar');";

    /// <summary>
    /// Version de la fiche (lot CE1, DEB-Q423) : 1 à la création, plus un à chaque écriture ; condition de
    /// <see cref="Remplacement"/>. La valeur par défaut donne 1 aux fiches d'une base migrée, sans réécrire leur contenu.
    /// </summary>
    public const string ColonneVersion = "ALTER TABLE Fiches ADD COLUMN Version INTEGER NOT NULL DEFAULT 1;";

    /// <summary>
    /// Modèle d'IA d'un échange (lot HY13, DEB-Q453, <c>Echange.Modele</c>) : NULL pour un message de l'agent, une réponse sans
    /// IA et tout échange d'une base migrée (jamais deviné). Lu avec les instants, sans le texte.
    /// </summary>
    public const string ColonneModele = "ALTER TABLE Echanges ADD COLUMN Modele TEXT;";

    /// <summary>Base neuve : schéma courant complet, par le même chemin que la migration (aucune ligne à remplir).</summary>
    public const string Creation =
        TablesSchema1 + TableTransitions + ColonnesClassement + ColonneCreePar + ColonneVersion + ColonneModele + "PRAGMA user_version = 6;";

    /// <summary>Base au schéma 5 (lot HY13, DEB-Q453) : colonne du modèle ajoutée, aucune donnée réécrite.</summary>
    public const string Migration5Vers6 = ColonneModele + "PRAGMA user_version = 6;";

    /// <summary>Base au schéma 4 (lot CE1, DEB-Q423) : colonne de la version ajoutée, puis la migration 5 → 6, aucune donnée réécrite.</summary>
    public const string Migration4Vers6 = ColonneVersion + Migration5Vers6;

    /// <summary>
    /// Base au schéma 3 (lot Y1, DEB-Q306) : colonne du login ajoutée puis remplie d'après le contenu, puis la migration
    /// 4 → 6, dans la même transaction, données gardées.
    /// </summary>
    public const string Migration3Vers6 = ColonneCreePar + RemplissageCreePar + Migration4Vers6;

    /// <summary>
    /// Base au schéma 2 (DEB-Q274) : colonnes du classement ajoutées puis remplies d'après le contenu, puis la migration
    /// 3 → 6, dans la même transaction, données gardées.
    /// </summary>
    public const string Migration2Vers6 = ColonnesClassement + RemplissageClassement + Migration3Vers6;

    /// <summary>
    /// Base au schéma 1 (DEB-Q76) : la table du cycle de vie s'ajoute, sans reconstitution des transitions passées (le
    /// cycle de vie d'une fiche existante commence à la migration), puis la migration 2 → 6, dans la même transaction.
    /// </summary>
    public const string Migration1Vers6 = TableTransitions + Migration2Vers6;

    public const string LectureVersion = "PRAGMA user_version;";

    /// <summary>Persistant dans le fichier : posé une fois, à la création, hors transaction.</summary>
    public const string ModeWal = "PRAGMA journal_mode = WAL;";

    public const string Lecture = "SELECT Contenu, Version FROM Fiches WHERE Id = $id;";

    /// <summary>Création (lot CE1) : INSERT seul, version 1 par défaut ; un identifiant déjà pris est refusé par la clé primaire.</summary>
    public const string Insertion = """
        INSERT INTO Fiches (Id, Numero, Intitule, Demandeur, Statut, CreeeLe, ConfirmeeLe, Contenu, Categorie, CategorieNette, CreePar)
        VALUES ($id, $numero, $intitule, $demandeur, $statut, $creeeLe, $confirmeeLe, $contenu, $categorie, $categorieNette, $creePar);
        """;

    /// <summary>
    /// Remplacement CONDITIONNEL (lot CE1, DEB-Q423) : aucune ligne si la fiche n'est plus à <c>$versionLue</c> ou n'existe
    /// plus ; le nombre de lignes est lu par l'adaptateur.
    /// </summary>
    public const string Remplacement = """
        UPDATE Fiches SET
            Numero = $numero,
            Intitule = $intitule,
            Demandeur = $demandeur,
            Statut = $statut,
            CreeeLe = $creeeLe,
            ConfirmeeLe = $confirmeeLe,
            Contenu = $contenu,
            Categorie = $categorie,
            CategorieNette = $categorieNette,
            CreePar = $creePar,
            Version = Version + 1
        WHERE Id = $id AND Version = $versionLue;
        """;

    /// <summary>Rang suivant calculé dans la même instruction (un agrégat sans GROUP BY rend toujours une ligne).</summary>
    public const string AjoutEchange = """
        INSERT INTO Echanges (FicheId, Rang, Auteur, Texte, Le, Modele)
        SELECT $id, COALESCE(MAX(Rang), 0) + 1, $auteur, $texte, $le, $modele FROM Echanges WHERE FicheId = $id;
        """;

    public const string Historique = "SELECT Auteur, Texte, Le, Modele FROM Echanges WHERE FicheId = $id ORDER BY Rang;";

    /// <summary>Rang suivant calculé dans la même instruction, comme <see cref="AjoutEchange"/>.</summary>
    public const string AjoutTransition = """
        INSERT INTO Transitions (FicheId, Rang, Avant, Apres, Acteur, Le)
        SELECT $id, COALESCE(MAX(Rang), 0) + 1, $avant, $apres, $acteur, $le FROM Transitions WHERE FicheId = $id;
        """;

    public const string LectureTransitions = "SELECT Avant, Apres, Acteur, Le FROM Transitions WHERE FicheId = $id ORDER BY Rang;";

    /// <summary>Plus récente d'abord ; à date égale, la dernière insérée. Parcours inverse de l'index, sans tri.</summary>
    public const string Liste = """
        SELECT Id, Numero, Intitule, Demandeur, Statut, CreeeLe, ConfirmeeLe, Categorie, CategorieNette, CreePar
        FROM Fiches ORDER BY CreeeLe DESC, rowid DESC;
        """;

    /// <summary>
    /// Instants et modèles de tous les échanges, sans le texte (chantier TC, DEB-Q354 ; lot HY13) : balayage de la clé primaire
    /// <c>(FicheId, Rang)</c>, déjà rangée ainsi (table <c>WITHOUT ROWID</c>) : aucun tri ajouté, échanges d'une fiche
    /// contigus et dans l'ordre (précondition de <c>TempsCumule.Des</c>).
    /// </summary>
    public const string InstantsEchanges = "SELECT FicheId, Auteur, Le, Modele FROM Echanges ORDER BY FicheId, Rang;";

    /// <summary>MAX en collation BINARY : ordre ordinal, comme l'exige <c>IDepotFiches.DernierNumero</c>.</summary>
    public const string DernierNumero = "SELECT MAX(Numero) FROM Fiches;";

    /// <summary>
    /// Ménage (lot E3, DEB-Q148), première instruction : les tables qui référencent les fiches, explicitement, sans
    /// dépendre de la cascade des clés étrangères.
    /// </summary>
    public const string SuppressionDependances = "DELETE FROM Transitions; DELETE FROM Echanges;";

    /// <summary>Ménage, seconde instruction, dans la même transaction : son nombre de lignes = fiches supprimées.</summary>
    public const string SuppressionFiches = "DELETE FROM Fiches;";

    /// <summary>
    /// Version lue → mise à niveau (DEB-Q76, DEB-Q274, DEB-Q306, DEB-Q423, DEB-Q453) : 0 (base neuve) → création, mode WAL ; 1 à 5 →
    /// migration ; <see cref="Version"/> → rien (<c>null</c>) ; toute autre valeur (base d'une version inconnue, plus
    /// récente par exemple) lève, plutôt que d'écrire dans un schéma inconnu. Suite de tests plutôt qu'un <c>switch</c> (lot A7b) :
    /// sur un <c>long</c>, le compilateur traduit le <c>switch</c> en un contrôle d'intervalle puis une table de saut dont
    /// la sortie par défaut est inatteignable, comptée comme une branche jamais parcourue (5 sur 6 au rapport).
    /// </summary>
    public static PlanSchema? Planifier(long versionLue)
    {
        if (versionLue == 0)
        {
            return new PlanSchema(true, Creation);
        }

        if (versionLue == 1)
        {
            return new PlanSchema(false, Migration1Vers6);
        }

        if (versionLue == 2)
        {
            return new PlanSchema(false, Migration2Vers6);
        }

        if (versionLue == 3)
        {
            return new PlanSchema(false, Migration3Vers6);
        }

        if (versionLue == 4)
        {
            return new PlanSchema(false, Migration4Vers6);
        }

        if (versionLue == 5)
        {
            return new PlanSchema(false, Migration5Vers6);
        }

        if (versionLue == Version)
        {
            return null;
        }

        throw new InvalidOperationException(
            $"Base de fiches au schéma {versionLue} : seuls les schémas 1 à {Version} sont connus de cette version.");
    }
}
