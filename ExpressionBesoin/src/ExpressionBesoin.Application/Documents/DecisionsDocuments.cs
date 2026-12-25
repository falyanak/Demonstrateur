using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Unicode;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;

namespace ExpressionBesoin.Application.Documents;

/// <summary>
/// Décisions PURES sur les documents joints (lot PJ1b, plan-v5 §3.2) : format reconnu par les premiers octets (DEB-Q387 ;
/// PDF refusé pour l'instant, DEB-Q390),
/// décodage d'un texte (UTF-8 strict, UTF-16 avec BOM, repli Windows-1252 par table, DEB-Q384), normalisation du texte
/// remis à l'IA et comptage des caractères (DEB-Q383, DEB-Q379), limites (DEB-Q378 à DEB-Q381). Les refus d'un fichier
/// ne citent pas son nom : <see cref="LectureDocuments"/> le place en tête. Aucune troncature (DEB-Q380).
/// </summary>
public static class DecisionsDocuments
{
    public const string CodeAucunFichier = "document.aucunFichier";
    public const string CodeTropDeFichiers = "document.tropDeFichiers";
    public const string CodeFormatNonReconnu = "document.formatNonReconnu";
    public const string CodeEncodageInconnu = "document.encodageInconnu";
    public const string CodeIllisible = "document.illisible";
    public const string CodeArchiveTropGrande = "document.archiveTropGrande";
    public const string CodeTropLourd = "document.tropLourd";
    public const string CodeTexteVide = "document.texteVide";
    public const string CodeTropLong = "document.tropLong";
    public const string CodeEnvoiTropLourd = "document.envoiTropLourd";
    public const string CodeEnvoiInvalide = "document.envoiInvalide";
    public const string CodeFicheDialoguee = "document.ficheDialoguee";

    /// <summary>
    /// Début de la mention d'un document dans l'historique (DEB-Q395) : une ligne par fichier, « Document joint : nom
    /// (N caractères) ». Le texte du document n'y entre jamais (DEB-Q370).
    /// </summary>
    public const string PrefixeMention = "Document joint : ";

    /// <summary>Une page = 3 000 caractères, espaces comprises (DEB-Q381) : unité citée par les messages.</summary>
    public const int CaracteresParPage = 3_000;

    /// <summary>Longueur la plus grande d'un nom affiché (messages, métadonnées).</summary>
    public const int NomMax = 120;

    /// <summary>Nom affiché d'un fichier sans nom utilisable.</summary>
    public const string NomParDefaut = "document";

    private const string FormatsAcceptes = "formats acceptés : txt, md, docx";

    /// <summary>Octets 0x80 à 0x9F de Windows-1252 ; <c>\0</c> : octet non défini (0x81, 0x8D, 0x8F, 0x90, 0x9D).</summary>
    private const string Windows1252Haut =
        "\u20AC\0\u201A\u0192\u201E\u2026\u2020\u2021\u02C6\u2030\u0160\u2039\u0152\0\u017D\0" +
        "\0\u2018\u2019\u201C\u201D\u2022\u2013\u2014\u02DC\u2122\u0161\u203A\u0153\0\u017E\u0178";

    /// <summary>Nombres des messages : groupes de trois chiffres séparés par une espace insécable (« 6 000 »).</summary>
    private static readonly NumberFormatInfo Nombres = new() { NumberGroupSeparator = "\u00A0", NumberDecimalDigits = 0 };

    private static ReadOnlySpan<byte> EnTetePdf => "%PDF-"u8;

    private static ReadOnlySpan<byte> EnTeteZip => [0x50, 0x4B, 0x03, 0x04];

    private static ReadOnlySpan<byte> BomUtf8 => [0xEF, 0xBB, 0xBF];

    private static ReadOnlySpan<byte> BomUtf16Petit => [0xFF, 0xFE];

    private static ReadOnlySpan<byte> BomUtf16Grand => [0xFE, 0xFF];

    /// <summary>Nombre écrit pour un message : <c>8420</c> → « 8 420 » (espace insécable).</summary>
    public static string Nombre(long valeur) => valeur.ToString("N0", Nombres);

    /// <summary>
    /// Nom affiché : dernier segment d'un chemin (« / » ou « \ »), caractères de contrôle retirés, bords retirés,
    /// <see cref="NomMax"/> caractères au plus ; vide → <see cref="NomParDefaut"/>.
    /// </summary>
    public static string NomAffiche(string? nom)
    {
        var court = nom ?? "";
        var separateur = court.LastIndexOfAny(['/', '\\']);
        if (separateur >= 0)
        {
            court = court[(separateur + 1)..];
        }

        court = string.Concat(court.Where(caractere => !char.IsControl(caractere))).Trim();
        if (court.Length == 0)
        {
            return NomParDefaut;
        }

        return court.Length <= NomMax ? court : court[..NomMax];
    }

    /// <summary>
    /// Format (DEB-Q387) : <c>%PDF-</c> → PDF, refusé pour l'instant (DEB-Q390), quelle que soit l'extension ;
    /// <c>PK\x03\x04</c> → docx, quelle que soit l'extension ; sinon texte, seulement avec l'extension <c>.txt</c> ou
    /// <c>.md</c> (casse ignorée) ; autre chose → refus.
    /// </summary>
    public static Resultat<FormatDocument> Reconnaitre(string nom, ReadOnlySpan<byte> octets)
    {
        if (octets.StartsWith(EnTetePdf))
        {
            return FormatNonReconnu("PDF non accepté pour l'instant");
        }

        if (octets.StartsWith(EnTeteZip))
        {
            return Resultat.Succes(FormatDocument.Docx);
        }

        return Extension(nom) switch
        {
            ".txt" => Resultat.Succes(FormatDocument.Txt),
            ".md" => Resultat.Succes(FormatDocument.Md),
            _ => FormatNonReconnu("format non reconnu"),
        };
    }

    /// <summary>Extension en minuscules, point compris (« .txt »), ou chaîne vide.</summary>
    internal static string Extension(string nom)
    {
        var point = nom.LastIndexOf('.');
        return point < 0 ? "" : nom[point..].ToLowerInvariant();
    }

    /// <summary>
    /// Texte d'un fichier txt ou md (DEB-Q384) : BOM UTF-8, UTF-16 petit ou grand boutiste → décodage strict ; sans BOM,
    /// UTF-8 strict, sinon Windows-1252 (table pure ; octet non défini → refus). Caractère de contrôle autre que
    /// tabulation, sauts de ligne et de page → contenu binaire, refusé.
    /// </summary>
    public static Resultat<string> Decoder(ReadOnlySpan<byte> octets)
    {
        string? texte;
        if (octets.StartsWith(BomUtf8))
        {
            texte = Utf8Strict(octets[BomUtf8.Length..]);
        }
        else if (octets.StartsWith(BomUtf16Petit))
        {
            texte = Utf16Strict(octets[BomUtf16Petit.Length..], grosBoutiste: false);
        }
        else if (octets.StartsWith(BomUtf16Grand))
        {
            texte = Utf16Strict(octets[BomUtf16Grand.Length..], grosBoutiste: true);
        }
        else
        {
            texte = Utf8Strict(octets) ?? Windows1252(octets);
        }

        if (texte is null)
        {
            return new Refus(CodeEncodageInconnu, "texte illisible (encodage inconnu) : enregistrer le fichier en UTF-8.");
        }

        return ContenuBinaire(texte) ? FormatNonReconnu("contenu binaire, format non reconnu") : Resultat.Succes(texte);
    }

    private static string? Utf8Strict(ReadOnlySpan<byte> octets) => Utf8.IsValid(octets) ? Encoding.UTF8.GetString(octets) : null;

    private static string? Utf16Strict(ReadOnlySpan<byte> octets, bool grosBoutiste)
    {
        if (octets.Length % 2 != 0)
        {
            return null;
        }

        try
        {
            return new UnicodeEncoding(grosBoutiste, byteOrderMark: false, throwOnInvalidBytes: true).GetString(octets);
        }
        catch (DecoderFallbackException)
        {
            return null;
        }
    }

    /// <summary>Windows-1252 par table : 0x80 à 0x9F selon <see cref="Windows1252Haut"/>, le reste comme Latin-1.</summary>
    internal static string? Windows1252(ReadOnlySpan<byte> octets)
    {
        var caracteres = new char[octets.Length];
        for (var rang = 0; rang < octets.Length; rang++)
        {
            var octet = octets[rang];
            var caractere = octet is >= 0x80 and <= 0x9F ? Windows1252Haut[octet - 0x80] : (char)octet;
            if (caractere == '\0' && octet != 0)
            {
                return null;
            }

            caracteres[rang] = caractere;
        }

        return new string(caracteres);
    }

    private static bool ContenuBinaire(string texte)
    {
        foreach (var caractere in texte)
        {
            if ((caractere < ' ' && caractere is not ('\t' or '\n' or '\r' or '\f')) || caractere == '\u007F')
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Texte remis à l'IA (DEB-Q383) : lignes gardées (CRLF, CR, saut de page, séparateurs Unicode → LF), suites de blancs
    /// d'une ligne réduites à une espace, bords des lignes retirés, lignes vides successives réduites à une, aucune en
    /// tête ni en fin. Ne change que des blancs : <see cref="Compter"/> rend le même compte avant et après.
    /// </summary>
    public static string Normaliser(string texte)
    {
        var lignes = new List<string>();
        var ligne = new StringBuilder();
        var blanc = false;
        for (var rang = 0; rang < texte.Length; rang++)
        {
            var caractere = texte[rang];
            if (FinDeLigne(caractere))
            {
                if (caractere == '\r' && rang + 1 < texte.Length && texte[rang + 1] == '\n')
                {
                    rang++;
                }

                lignes.Add(ligne.ToString());
                ligne.Clear();
                blanc = false;
            }
            else if (char.IsWhiteSpace(caractere))
            {
                blanc = ligne.Length > 0;
            }
            else
            {
                if (blanc)
                {
                    ligne.Append(' ');
                    blanc = false;
                }

                ligne.Append(caractere);
            }
        }

        lignes.Add(ligne.ToString());
        var sortie = new StringBuilder(texte.Length);
        var videEnAttente = false;
        foreach (var lue in lignes)
        {
            if (lue.Length == 0)
            {
                videEnAttente = sortie.Length > 0;
                continue;
            }

            if (sortie.Length > 0)
            {
                sortie.Append(videEnAttente ? "\n\n" : "\n");
            }

            sortie.Append(lue);
            videEnAttente = false;
        }

        return sortie.ToString();
    }

    private static bool FinDeLigne(char caractere) =>
        caractere is '\n' or '\r' or '\f' or '\v' or '\u0085' or '\u2028' or '\u2029';

    /// <summary>
    /// Caractères comptés (DEB-Q379, convention de la sonde PJ0) : toute suite de blancs compte pour une espace, bords
    /// exclus ; sans allocation.
    /// </summary>
    public static int Compter(string texte)
    {
        var total = 0;
        var blanc = false;
        foreach (var caractere in texte)
        {
            if (char.IsWhiteSpace(caractere))
            {
                blanc = total > 0;
                continue;
            }

            if (blanc)
            {
                total++;
                blanc = false;
            }

            total++;
        }

        return total;
    }

    /// <summary>Empreinte SHA-256 des octets reçus, en hexadécimal majuscule (métadonnées, DEB-Q373).</summary>
    public static string Empreinte(ReadOnlySpan<byte> octets) => Convert.ToHexString(SHA256.HashData(octets));

    /// <summary>Nombre de fichiers d'un envoi : 1 à <see cref="LimitesDocuments.FichiersMax"/> (DEB-Q374).</summary>
    public static Refus? VerifierNombre(int fichiers, LimitesDocuments limites)
    {
        if (fichiers <= 0)
        {
            return new Refus(CodeAucunFichier, $"aucun document reçu : joindre de 1 à {limites.FichiersMax} fichiers ({FormatsAcceptes}).");
        }

        return fichiers > limites.FichiersMax
            ? new Refus(CodeTropDeFichiers, $"{Nombre(fichiers)} fichiers joints pour {Nombre(limites.FichiersMax)} au plus.")
            : null;
    }

    /// <summary>Octets d'un fichier, au plus le plafond de son format (DEB-Q378), avant toute lecture.</summary>
    public static Refus? VerifierOctets(FormatDocument format, long octets, LimitesDocuments limites)
    {
        var max = limites.OctetsMax(format);
        return octets > max
            ? new Refus(CodeTropLourd, $"{Nombre(octets)} octets pour {Nombre(max)} au plus ({Libelle(format)}).")
            : null;
    }

    /// <summary>Texte vide après extraction : refusé.</summary>
    public static Refus? VerifierTexte(int caracteres) =>
        caracteres > 0 ? null : new Refus(CodeTexteVide, "aucun texte lu : le document est vide.");

    /// <summary>Caractères de l'envoi entier, au plus <see cref="LimitesDocuments.CaracteresMax"/> (DEB-Q379, DEB-Q380).</summary>
    public static Refus? VerifierCaracteres(long total, LimitesDocuments limites) =>
        total > limites.CaracteresMax
            ? new Refus(
                CodeTropLong,
                $"{Nombre(total)} caractères pour {Nombre(limites.CaracteresMax)} au plus (une page : {Nombre(CaracteresParPage)} caractères).")
            : null;

    /// <summary>
    /// Requête entière au-delà de <see cref="LimitesDocuments.OctetsMaxEnvoi"/> (DEB-Q379, DEB-Q397 : 413) :
    /// <paramref name="octets"/> = taille annoncée, ou <c>null</c> pour un envoi sans taille annoncée arrêté au plafond.
    /// </summary>
    public static Refus EnvoiTropLourd(long? octets, LimitesDocuments limites) =>
        new(
            CodeEnvoiTropLourd,
            octets is { } annonces
                ? $"envoi de {Nombre(annonces)} octets pour {Nombre(limites.OctetsMaxEnvoi)} au plus, refusé avant lecture."
                : $"envoi de plus de {Nombre(limites.OctetsMaxEnvoi)} octets, arrêté au plafond.");

    /// <summary>Requête qui n'est pas un envoi de fichiers lisible (DEB-Q398) : forme multipart attendue.</summary>
    public static Refus EnvoiInvalide(string motif) => new(CodeEnvoiInvalide, $"envoi illisible : {motif}.");

    /// <summary>Documents joints seulement avant le premier message (DEB-Q374, DEB-Q397 : 422).</summary>
    public static Refus FicheDialoguee() =>
        new(CodeFicheDialoguee, "les documents se joignent avant le premier message ; cette fiche a déjà un dialogue.");

    /// <summary>
    /// Mention de l'envoi dans l'historique (DEB-Q395) : une ligne par document, dans l'ordre reçu,
    /// <see cref="PrefixeMention"/> puis le nom affiché et ses caractères comptés.
    /// </summary>
    public static string Mention(EnvoiLu envoi) =>
        string.Join('\n', envoi.Documents.Select(document => $"{PrefixeMention}{document.Nom} ({Nombre(document.Caracteres)} caractères)"));

    private const string FinMention = " caractères)";

    /// <summary>
    /// Message de l'historique tel que l'IA le lit (lot AC3, DEB-A37, DEB-Q438) : dans la mention d'un envoi, chaque nom de
    /// fichier est remplacé par le rang du document (« Document joint n° 1 (5 822 caractères) ») ; tout autre message est
    /// rendu tel quel, y compris celui d'un agent qui commencerait par « Document joint : ». L'historique ENREGISTRÉ et la
    /// page gardent les noms.
    /// </summary>
    public static string PourIA(string texte)
    {
        if (!EstMention(texte))
        {
            return texte;
        }

        var lignes = texte.Split('\n');
        for (var rang = 0; rang < lignes.Length; rang++)
        {
            if (TailleMentionnee(lignes[rang]) is not { } taille)
            {
                return texte;
            }

            lignes[rang] = $"Document joint n° {rang + 1}{taille}";
        }

        return string.Join('\n', lignes);
    }

    /// <summary>
    /// Fin « (5 822 caractères) » d'une ligne écrite par <see cref="Mention"/>, espace de tête comprise ; <c>null</c> pour
    /// toute autre ligne. Cherchée depuis la droite : un nom peut contenir des parenthèses.
    /// </summary>
    private static string? TailleMentionnee(string ligne)
    {
        var debut = ligne.LastIndexOf(" (", StringComparison.Ordinal);
        return EstMention(ligne) && debut >= PrefixeMention.Length && ligne.EndsWith(FinMention, StringComparison.Ordinal)
            && ligne[(debut + 2)..^FinMention.Length].All(caractere => char.IsAsciiDigit(caractere) || caractere == '\u00A0')
                ? ligne[debut..]
                : null;
    }

    /// <summary>Vrai pour un message de l'agent qui mentionne un envoi : ce n'est pas une demande à classer (DEB-Q394).</summary>
    public static bool EstMention(string texte) => texte.StartsWith(PrefixeMention, StringComparison.Ordinal);

    /// <summary>Métadonnées conservées de l'envoi (DEB-Q373, DEB-Q396) : tout sauf le texte.</summary>
    public static ListeImmuable<DocumentJoint> Metadonnees(EnvoiLu envoi) =>
        ListeImmuable<DocumentJoint>.De(envoi.Documents.Select(document =>
            new DocumentJoint(document.Nom, Libelle(document.Format), document.Octets, document.Sha256, document.Caracteres)));

    /// <summary>
    /// Texte soumis au classifieur (DEB-Q375, révisée par DEB-Q409) : les documents encadrés comme pour l'assistant
    /// (<see cref="EncadrementDocuments"/>), jamais leur texte nu, que le classifieur prendrait pour un message de l'agent.
    /// </summary>
    public static string TexteClassement(IEnumerable<DocumentExtrait> documents) =>
        EncadrementDocuments.Encadrer(documents, EncadrementDocuments.ConsigneLecture);

    /// <summary>Refus d'un fichier illisible (extracteurs).</summary>
    public static Refus Illisible(string motif) => new(CodeIllisible, $"fichier illisible : {motif}.");

    /// <summary>Docx trop gros une fois décompressé (garde contre les bombes ZIP, plan-v5 §3.2).</summary>
    public static Refus ArchiveTropGrande(string motif) => new(CodeArchiveTropGrande, $"archive refusée : {motif}.");

    /// <summary>Refus d'un nom déjà affiché : le nom en tête, puis le motif.</summary>
    public static Refus Prefixer(string nomAffiche, Refus refus) => new(refus.Code, $"« {nomAffiche} » : {refus.Message}");

    public static string Libelle(FormatDocument format) => format switch
    {
        FormatDocument.Txt => "txt",
        FormatDocument.Md => "md",
        FormatDocument.Docx => "docx",
        _ => throw new ArgumentOutOfRangeException(nameof(format), format, "Format inconnu."),
    };

    private static Refus FormatNonReconnu(string motif) => new(CodeFormatNonReconnu, $"{motif} ; {FormatsAcceptes}.");
}
