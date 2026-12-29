using System.Buffers;
using System.Collections.Frozen;
using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;

namespace ExpressionBesoin.Infrastructure.Fiches;

/// <summary>
/// Contenu JSON d'une fiche, colonne <c>Contenu</c> du dépôt (DEB-Q12, DEB-Q28). Fonctions pures. Format version 1 :
/// rubriques indexées par leur code du <see cref="Catalogue"/> (jamais par l'ordinal de <see cref="Rubrique"/>),
/// énumérations par leur nom, instants en ISO 8601 ; seuls les champs différents de <see cref="Champ.Initial"/> et les
/// propriétés non nulles sont écrits ; classement de la demande (lot T3, DEB-Q196, DEB-Q211) facultatif, en dernier,
/// catégorie par son code du catalogue : sans migration, une fiche antérieure à T se lit sans classement. Qualification
/// d'un incident (lot U3, DEB-Q296) facultative, après le classement : faits connus par leur code et leur valeur des
/// consignes de relevé, faits demandés par leur code ; absente pour une demande, et pour toute fiche antérieure à U3, lue
/// sans migration. Login du créateur (lot Y1, DEB-Q306) facultatif, en dernier de l'en-tête (<c>enTete.creePar</c>) :
/// absent pour toute fiche antérieure à Y, lue sans lui, sans migration du contenu. Documents joints (lot PJ2, DEB-Q373,
/// DEB-Q396) facultatifs, en dernier : métadonnées seules (<c>nom</c>, <c>format</c>, <c>octets</c>, <c>sha256</c>,
/// <c>caracteres</c>), jamais le texte ; absents pour toute fiche ouverte par un message ou antérieure à PJ2.
/// Rubriques passées (lot HY17) facultatives, en dernier (<c>passees</c>) : leurs codes, dans l'ordre du catalogue ; absentes s'il n'y
/// en a aucune, ignorées d'une version antérieure du site. Écriture et lecture à la main (<see cref="Utf8JsonWriter"/>,
/// <see cref="JsonDocument"/>) : ni réflexion, ni code généré à couvrir.
/// </summary>
public static class CodecFiche
{
    /// <summary>Version du format, propriété <c>v</c>.</summary>
    public const int Version = 1;

    // Contenu stocké en base, jamais inséré dans une page : les accents et apostrophes restent lisibles et compacts.
    private static readonly JsonWriterOptions OptionsEcriture = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    /// <summary>Catégories par leur code exact (ordinal) : la lecture du stockage ne tolère aucune variante (lot T3).</summary>
    private static readonly FrozenDictionary<string, Categorie> CategoriesParCode =
        Categories.Toutes.ToFrozenDictionary(definition => definition.Code, definition => definition.Categorie, StringComparer.Ordinal);

    /// <summary>Faits par leur code exact (ordinal), comme les catégories (lot U3).</summary>
    private static readonly FrozenDictionary<string, Fait> FaitsParCode =
        FaitsIncident.Tous.ToFrozenDictionary(definition => definition.Code, definition => definition.Fait, StringComparer.Ordinal);

    public static string Encoder(FicheBesoin fiche)
    {
        var tampon = new ArrayBufferWriter<byte>(2048);
        var ecrivain = new Utf8JsonWriter(tampon, OptionsEcriture);
        try
        {
            Ecrire(ecrivain, fiche);
        }
        finally
        {
            ecrivain.Dispose();
        }

        return Encoding.UTF8.GetString(tampon.WrittenSpan);
    }

    /// <summary>
    /// Fiche relue. Un contenu illisible (JSON invalide, version, rubrique ou nom inconnus, propriété absente) lève
    /// <see cref="InvalidDataException"/> : c'est une panne du stockage, jamais un refus métier (DEB-Q22).
    /// </summary>
    public static FicheBesoin Decoder(string contenu)
    {
        try
        {
            var document = JsonDocument.Parse(contenu);
            try
            {
                return Lire(document.RootElement);
            }
            finally
            {
                document.Dispose();
            }
        }
        catch (Exception erreur)
        {
            throw new InvalidDataException("Contenu de fiche illisible : " + erreur.Message, erreur);
        }
    }

    private static void Ecrire(Utf8JsonWriter ecrivain, FicheBesoin fiche)
    {
        ecrivain.WriteStartObject();
        ecrivain.WriteNumber("v", Version);
        ecrivain.WriteString("id", fiche.Id);
        EcrireSiPresent(ecrivain, "numero", fiche.Numero);
        ecrivain.WriteString("statut", NomsEnum<Statut>.Nom(fiche.Statut));

        ecrivain.WriteStartObject("enTete");
        ecrivain.WriteString("demandeur", fiche.EnTete.Demandeur);
        ecrivain.WriteString("bureau", fiche.EnTete.Bureau);
        ecrivain.WriteString("valideur", fiche.EnTete.Valideur);
        ecrivain.WriteString("creeeLe", fiche.EnTete.CreeeLe);
        EcrireSiPresent(ecrivain, "creePar", fiche.EnTete.CreePar);
        ecrivain.WriteEndObject();

        ecrivain.WriteStartObject("champs");
        foreach (var definition in Catalogue.Toutes)
        {
            var champ = fiche.ChampDe(definition.Rubrique);
            if (champ != Champ.Initial)
            {
                EcrireChamp(ecrivain, definition.Code, champ);
            }
        }

        ecrivain.WriteEndObject();

        if (fiche.ConfirmeeLe is { } confirmeeLe)
        {
            ecrivain.WriteString("confirmeeLe", confirmeeLe);
        }

        ecrivain.WriteStartArray("decisions");
        foreach (var decision in fiche.Decisions)
        {
            ecrivain.WriteStartObject();
            ecrivain.WriteString("type", NomsEnum<TypeDecision>.Nom(decision.Type));
            ecrivain.WriteString("auteur", decision.Auteur);
            ecrivain.WriteString("le", decision.Le);
            EcrireSiPresent(ecrivain, "commentaire", decision.Commentaire);
            ecrivain.WriteEndObject();
        }

        ecrivain.WriteEndArray();
        if (fiche.Classement is { } classement)
        {
            ecrivain.WriteStartObject("classement");
            ecrivain.WriteString("categorie", Categories.Definition(classement.Categorie).Code);
            ecrivain.WriteBoolean("nette", classement.Nette);
            ecrivain.WriteEndObject();
        }

        if (fiche.Qualification is { } qualification)
        {
            EcrireQualification(ecrivain, qualification);
        }

        if (fiche.Documents is { } documents)
        {
            EcrireDocuments(ecrivain, documents);
        }

        if (fiche.Passees != default)
        {
            EcrirePassees(ecrivain, fiche.Passees);
        }

        ecrivain.WriteEndObject();
    }

    /// <summary>Documents joints (lot PJ2, DEB-Q396) : métadonnées dans l'ordre de l'envoi, toutes écrites.</summary>
    private static void EcrireDocuments(Utf8JsonWriter ecrivain, ListeImmuable<DocumentJoint> documents)
    {
        ecrivain.WriteStartArray("documents");
        foreach (var document in documents)
        {
            ecrivain.WriteStartObject();
            ecrivain.WriteString("nom", document.Nom);
            ecrivain.WriteString("format", document.Format);
            ecrivain.WriteNumber("octets", document.Octets);
            ecrivain.WriteString("sha256", document.Sha256);
            ecrivain.WriteNumber("caracteres", document.Caracteres);
            ecrivain.WriteEndObject();
        }

        ecrivain.WriteEndArray();
    }

    /// <summary>Rubriques passées (lot HY17) : codes du catalogue, dans son ordre.</summary>
    private static void EcrirePassees(Utf8JsonWriter ecrivain, RubriquesPassees passees)
    {
        ecrivain.WriteStartArray("passees");
        foreach (var definition in Catalogue.Toutes)
        {
            if (passees.Contient(definition.Rubrique))
            {
                ecrivain.WriteStringValue(definition.Code);
            }
        }

        ecrivain.WriteEndArray();
    }

    /// <summary>
    /// Qualification (lot U3, DEB-Q296) : <c>{ "faits": { code: valeur, … }, "demandes": [ code, … ] }</c>, faits connus
    /// seulement et dans l'ordre du catalogue, comme les champs (un fait inconnu n'est pas écrit).
    /// </summary>
    private static void EcrireQualification(Utf8JsonWriter ecrivain, Qualification qualification)
    {
        ecrivain.WriteStartObject("qualification");
        ecrivain.WriteStartObject("faits");
        foreach (var definition in FaitsIncident.Tous)
        {
            if (FaitsIncident.Valeur(qualification.Faits, definition.Fait) is { } valeur)
            {
                ecrivain.WriteString(definition.Code, valeur);
            }
        }

        ecrivain.WriteEndObject();
        ecrivain.WriteStartArray("demandes");
        foreach (var definition in FaitsIncident.Tous)
        {
            if (qualification.EstDemande(definition.Fait))
            {
                ecrivain.WriteStringValue(definition.Code);
            }
        }

        ecrivain.WriteEndArray();
        ecrivain.WriteEndObject();
    }

    private static void EcrireChamp(Utf8JsonWriter ecrivain, string code, Champ champ)
    {
        ecrivain.WriteStartObject(code);
        EcrireSiPresent(ecrivain, "valeur", champ.Valeur);
        if (champ.Origine != Origine.Vide)
        {
            ecrivain.WriteString("origine", NomsEnum<Origine>.Nom(champ.Origine));
        }

        if (champ.PropositionEnAttente is { } proposition)
        {
            ecrivain.WriteStartObject("proposition");
            ecrivain.WriteString("valeur", proposition.Valeur);
            ecrivain.WriteString("justification", proposition.Justification);
            ecrivain.WriteEndObject();
        }

        ecrivain.WriteEndObject();
    }

    private static void EcrireSiPresent(Utf8JsonWriter ecrivain, string nom, string? valeur)
    {
        if (valeur is not null)
        {
            ecrivain.WriteString(nom, valeur);
        }
    }

    private static FicheBesoin Lire(JsonElement racine)
    {
        var version = racine.GetProperty("v").GetInt32();
        if (version != Version)
        {
            throw new FormatException($"version {version} inconnue (attendue : {Version}).");
        }

        var enTete = racine.GetProperty("enTete");
        var champs = new Champ[Catalogue.Toutes.Length];
        Array.Fill(champs, Champ.Initial);
        foreach (var propriete in racine.GetProperty("champs").EnumerateObject())
        {
            if (!Catalogue.EssayerTrouver(propriete.Name, out var rubrique))
            {
                throw new FormatException($"rubrique « {propriete.Name} » inconnue.");
            }

            champs[(int)rubrique] = LireChamp(propriete.Value);
        }

        var decisions = new List<Decision>();
        foreach (var element in racine.GetProperty("decisions").EnumerateArray())
        {
            decisions.Add(new Decision(
                NomsEnum<TypeDecision>.Lire(element.GetProperty("type").GetString()),
                Texte(element, "auteur"),
                element.GetProperty("le").GetDateTimeOffset(),
                TexteOuNull(element, "commentaire")));
        }

        return new FicheBesoin(
            racine.GetProperty("id").GetGuid(),
            TexteOuNull(racine, "numero"),
            NomsEnum<Statut>.Lire(racine.GetProperty("statut").GetString()),
            new EnTete(
                Texte(enTete, "demandeur"),
                Texte(enTete, "bureau"),
                Texte(enTete, "valideur"),
                enTete.GetProperty("creeeLe").GetDateTimeOffset())
            {
                CreePar = enTete.TryGetProperty("creePar", out var creePar) ? Texte(creePar) : null,
            },
            ListeImmuable<Champ>.De(champs),
            racine.TryGetProperty("confirmeeLe", out var confirmeeLe) ? confirmeeLe.GetDateTimeOffset() : null,
            ListeImmuable<Decision>.De(decisions))
        {
            Classement = racine.TryGetProperty("classement", out var classement) ? LireClassement(classement) : null,
            Qualification = racine.TryGetProperty("qualification", out var qualification) ? LireQualification(qualification) : null,
            Documents = racine.TryGetProperty("documents", out var documents) ? LireDocuments(documents) : null,
            Passees = racine.TryGetProperty("passees", out var passees) ? LirePassees(passees) : default,
        };
    }

    /// <summary>Rubriques passées (lot HY17) par leur code, comme les champs ; code inconnu → exception (panne du stockage).</summary>
    private static RubriquesPassees LirePassees(JsonElement element)
    {
        var passees = default(RubriquesPassees);
        foreach (var code in element.EnumerateArray())
        {
            passees = Catalogue.EssayerTrouver(Texte(code), out var rubrique)
                ? passees.Avec(rubrique)
                : throw new FormatException($"rubrique passée « {code} » inconnue.");
        }

        return passees;
    }

    /// <summary>
    /// Documents joints (lot PJ2, DEB-Q396) : tableau d'objets aux cinq propriétés, toutes exigées ; tout écart lève (panne
    /// du stockage), comme le classement.
    /// </summary>
    internal static ListeImmuable<DocumentJoint> LireDocuments(JsonElement element)
    {
        var documents = new List<DocumentJoint>();
        foreach (var document in element.EnumerateArray())
        {
            documents.Add(new DocumentJoint(
                Texte(document, "nom"),
                Texte(document, "format"),
                document.GetProperty("octets").GetInt64(),
                Texte(document, "sha256"),
                document.GetProperty("caracteres").GetInt32()));
        }

        return ListeImmuable<DocumentJoint>.De(documents);
    }

    /// <summary>
    /// Classement (lot T3, DEB-Q211) : catégorie par son CODE exact du catalogue (<c>materiel</c>, casse comprise, comme les
    /// noms d'énumération), netteté booléenne ; tout écart lève (panne du stockage).
    /// </summary>
    private static Classement LireClassement(JsonElement element)
    {
        var code = Texte(element, "categorie");
        return CategoriesParCode.TryGetValue(code, out var categorie)
            ? new Classement(categorie, element.GetProperty("nette").GetBoolean())
            : throw new FormatException($"catégorie « {code} » inconnue.");
    }

    /// <summary>
    /// Qualification (lot U3, DEB-Q296) : faits par leur CODE exact et leur valeur exacte des consignes de relevé, faits
    /// demandés par leur code exact, sans doublon ; tout écart lève (panne du stockage), comme le classement.
    /// </summary>
    internal static Qualification LireQualification(JsonElement element)
    {
        Impact? impact = null;
        bool? bloque = null;
        bool? contournement = null;
        bool? securite = null;
        foreach (var propriete in element.GetProperty("faits").EnumerateObject())
        {
            var fait = TrouverFait(propriete.Name);
            var valeur = Texte(propriete.Value);
            var rang = FaitsIncident.Definition(fait).Valeurs.IndexOf(valeur);
            if (rang < 0)
            {
                throw new FormatException($"valeur « {valeur} » inconnue pour le fait « {propriete.Name} ».");
            }

            switch (fait)
            {
                case Fait.Impact:
                    impact = (Impact)rang;
                    break;
                case Fait.Bloque:
                    bloque = rang == 0;
                    break;
                case Fait.Contournement:
                    contournement = rang == 0;
                    break;
                default:
                    securite = rang == 0;
                    break;
            }
        }

        var lue = new Qualification(new Faits(impact, bloque, contournement, securite), FaitsDemandes.Aucun);
        foreach (var demande in element.GetProperty("demandes").EnumerateArray())
        {
            var code = Texte(demande);
            var fait = TrouverFait(code);
            lue = lue.EstDemande(fait) ? throw new FormatException($"fait demandé « {code} » en double.") : lue.AvecDemande(fait);
        }

        return lue;
    }

    private static Fait TrouverFait(string code) =>
        FaitsParCode.TryGetValue(code, out var fait) ? fait : throw new FormatException($"fait « {code} » inconnu.");

    /// <summary>
    /// Colonnes dénormalisées du classement (lot X1, DEB-Q274) : même code du catalogue que le JSON, netteté 1 ou 0 ;
    /// <c>(null, null)</c> sans classement. Pure ; écrite par le dépôt à chaque enregistrement.
    /// </summary>
    internal static (string? Categorie, long? Nette) ColonnesClassement(Classement? classement)
    {
        if (classement is null)
        {
            return (null, null);
        }

        return (Categories.Definition(classement.Categorie).Code, classement.Nette ? 1L : 0L);
    }

    /// <summary>
    /// Classement relu des colonnes de la liste, inverse de <see cref="ColonnesClassement"/> : <c>null</c> si les deux
    /// sont NULL ; code EXACT du catalogue (comme le JSON) et netteté 0 ou 1 sinon. Tout autre couple (une seule colonne
    /// remplie, code inconnu ou d'une autre casse, netteté hors de 0 et 1) lève <see cref="InvalidDataException"/> :
    /// panne du stockage, jamais devinée. Pure.
    /// </summary>
    internal static Classement? ClassementDesColonnes(string? categorie, long? nette)
    {
        if (categorie is null && nette is null)
        {
            return null;
        }

        if (categorie is not null
            && CategoriesParCode.TryGetValue(categorie, out var trouvee)
            && nette is { } valeur
            && valeur is 0L or 1L)
        {
            return new Classement(trouvee, valeur == 1L);
        }

        var texteNette = nette?.ToString(CultureInfo.InvariantCulture) ?? "NULL";
        throw new InvalidDataException($"Colonnes du classement illisibles : catégorie « {categorie ?? "NULL"} », netteté {texteNette}.");
    }

    private static Champ LireChamp(JsonElement element) =>
        new(
            TexteOuNull(element, "valeur"),
            element.TryGetProperty("origine", out var origine) ? NomsEnum<Origine>.Lire(origine.GetString()) : Origine.Vide,
            element.TryGetProperty("proposition", out var proposition)
                ? new Proposition(Texte(proposition, "valeur"), Texte(proposition, "justification"))
                : null);

    /// <summary>Texte d'un élément (lot U3) : nul → <see cref="FormatException"/> ; non textuel → exception de <see cref="JsonElement.GetString"/>.</summary>
    private static string Texte(JsonElement element) =>
        element.GetString() ?? throw new FormatException("texte nul.");

    private static string Texte(JsonElement element, string nom) =>
        element.GetProperty(nom).GetString() ?? throw new FormatException($"« {nom} » est nul.");

    private static string? TexteOuNull(JsonElement element, string nom) =>
        element.TryGetProperty(nom, out var valeur) ? valeur.GetString() : null;
}

/// <summary>
/// Noms exacts (casse comprise) des valeurs d'une énumération : aucun nombre ni combinaison « A, B » accepté à la
/// lecture, contrairement à <see cref="Enum.Parse{TEnum}(string)"/>.
/// </summary>
internal static class NomsEnum<T>
    where T : struct, Enum
{
    private static readonly FrozenDictionary<T, string> ParValeur =
        Enum.GetValues<T>().ToFrozenDictionary(valeur => valeur, valeur => valeur.ToString());

    private static readonly FrozenDictionary<string, T> ParNom =
        ParValeur.ToFrozenDictionary(paire => paire.Value, paire => paire.Key, StringComparer.Ordinal);

    public static string Nom(T valeur) => ParValeur[valeur];

    public static T Lire(string? nom) =>
        nom is not null && ParNom.TryGetValue(nom, out var valeur)
            ? valeur
            : throw new FormatException($"« {nom} » n'est pas une valeur de {typeof(T).Name}.");
}
