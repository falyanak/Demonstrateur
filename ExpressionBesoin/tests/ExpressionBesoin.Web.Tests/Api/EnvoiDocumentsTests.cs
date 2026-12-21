using System.Text;
using ExpressionBesoin.Application.Documents;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Web.Api;
using Microsoft.AspNetCore.Http;
using Microsoft.Net.Http.Headers;
using static ExpressionBesoin.Web.Tests.Api.EssaisApi;

namespace ExpressionBesoin.Web.Tests.Api;

/// <summary>
/// Lot PJ2 (DEB-Q398) : analyse d'un corps multipart déjà lu, sans hôte. Corps écrits octet par octet dans le test (fins de
/// ligne CRLF de la RFC 7578), jamais produits par le code testé.
/// </summary>
public sealed class EnvoiDocumentsTests
{
    private const string Delimiteur = "----limite7MA4YWxk";

    private const string Type = "multipart/form-data; boundary=" + Delimiteur;

    /// <summary>Corps multipart : sections (en-têtes, contenu), puis le délimiteur final ; <paramref name="fin"/> faux : tronqué.</summary>
    internal static byte[] Corps(IEnumerable<(string EnTetes, byte[] Contenu)> sections, bool fin = true)
    {
        using var flux = new MemoryStream();
        foreach (var (enTetes, contenu) in sections)
        {
            flux.Write(Encoding.UTF8.GetBytes($"--{Delimiteur}\r\n{enTetes}\r\n\r\n"));
            flux.Write(contenu);
            flux.Write("\r\n"u8);
        }

        if (fin)
        {
            flux.Write(Encoding.UTF8.GetBytes($"--{Delimiteur}--\r\n"));
        }

        return flux.ToArray();
    }

    internal static (string, byte[]) Fichier(string nom, string contenu) =>
        ($"Content-Disposition: form-data; name=\"documents\"; filename=\"{nom}\"\r\nContent-Type: text/plain", Encoding.UTF8.GetBytes(contenu));

    private static async Task<IReadOnlyList<FichierRecu>> Fichiers(string? type, byte[] corps) =>
        (await EnvoiDocuments.Analyser(type, corps, Annulation)).Match(fichiers => fichiers, refus => throw new InvalidOperationException(refus.Message));

    private static async Task<Refus> Refuse(string? type, byte[] corps) =>
        (await EnvoiDocuments.Analyser(type, corps, Annulation)).Match(_ => throw new InvalidOperationException("succès inattendu"), refus => refus);

    // --- Lecture de la requête (Lire) : taille annoncée ou non, sans hôte ---

    /// <summary>Plafond de 1 000 octets pour la requête entière ; les autres limites ne servent pas ici.</summary>
    private static readonly LimitesDocuments Limites = new(1_000, 6_000, 3, 1_000, 1_000, 1_000);

    /// <summary>Requête sans hôte : corps, taille annoncée (<c>null</c> : envoi par morceaux), type multipart.</summary>
    private static HttpRequest Requete(byte[] corps, long? annonces)
    {
        var contexte = new DefaultHttpContext();
        contexte.Request.Body = new MemoryStream(corps);
        contexte.Request.ContentLength = annonces;
        contexte.Request.ContentType = Type;
        return contexte.Request;
    }

    private static async Task<Resultat<IReadOnlyList<FichierRecu>>> Lire(byte[] corps, long? annonces) =>
        await EnvoiDocuments.Lire(Requete(corps, annonces), Limites, Annulation);

    [Fact]
    public async Task Taille_annoncee_au_dela_du_plafond_refusee_avant_lecture()
    {
        var corps = new MemoryStream(new byte[1_001]);
        var contexte = new DefaultHttpContext();
        contexte.Request.Body = corps;
        contexte.Request.ContentLength = 1_001;
        contexte.Request.ContentType = Type;

        var refus = (await EnvoiDocuments.Lire(contexte.Request, Limites, Annulation)).Match(_ => throw new InvalidOperationException("succès inattendu"), refus => refus);

        Assert.Equal(("document.envoiTropLourd", "envoi de 1\u00A0001 octets pour 1\u00A0000 au plus, refusé avant lecture."), (refus.Code, refus.Message));
        Assert.Equal(0, corps.Position);
    }

    [Fact]
    public async Task Sans_taille_annoncee_au_dela_du_plafond_arrete_au_plafond()
    {
        var refus = (await Lire(new byte[1_001], null)).Match(_ => throw new InvalidOperationException("succès inattendu"), refus => refus);

        Assert.Equal(("document.envoiTropLourd", "envoi de plus de 1\u00A0000 octets, arrêté au plafond."), (refus.Code, refus.Message));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Sous_le_plafond_lu_en_entier_taille_annoncee_ou_non(bool annoncee)
    {
        var corps = Corps([Fichier("a.txt", "Texte")]);

        var fichiers = (await Lire(corps, annoncee ? corps.Length : null)).Match(fichiers => fichiers, refus => throw new InvalidOperationException(refus.Message));

        Assert.Equal("a.txt", Assert.Single(fichiers).Nom);
        Assert.Equal("Texte"u8.ToArray(), fichiers[0].Octets.ToArray());
    }

    [Fact]
    public async Task Fichiers_dans_l_ordre_champs_et_sections_sans_disposition_ignores()
    {
        var corps = Corps([
            Fichier("besoin.txt", "Imprimante en panne"),
            ("Content-Disposition: form-data; name=\"commentaire\"", "texte libre"u8.ToArray()),
            ("Content-Type: text/plain", "sans disposition"u8.ToArray()),
            Fichier("réunion.md", "# Réunion\r\nSuite"),
        ]);

        var fichiers = await Fichiers(Type, corps);

        Assert.Equal(new[] { "besoin.txt", "réunion.md" }, fichiers.Select(fichier => fichier.Nom).ToArray());
        Assert.Equal("Imprimante en panne"u8.ToArray(), fichiers[0].Octets.ToArray());
        Assert.Equal(Encoding.UTF8.GetBytes("# Réunion\r\nSuite"), fichiers[1].Octets.ToArray());
    }

    [Fact]
    public async Task Type_insensible_a_la_casse_delimiteur_entre_guillemets_aucun_fichier()
    {
        var fichiers = await Fichiers($"Multipart/Form-Data; boundary=\"{Delimiteur}\"", Corps([]));

        Assert.Empty(fichiers);
    }

    [Theory]
    [InlineData(null, "envoi illisible : type multipart/form-data attendu.")]
    [InlineData("application/json", "envoi illisible : type multipart/form-data attendu.")]
    [InlineData("pas un type", "envoi illisible : type multipart/form-data attendu.")]
    [InlineData("multipart/form-data", "envoi illisible : délimiteur multipart absent.")]
    [InlineData("multipart/form-data; boundary=\"\"", "envoi illisible : délimiteur multipart absent.")]
    public async Task Type_de_contenu_refuse(string? type, string message)
    {
        var refus = await Refuse(type, Corps([Fichier("a.txt", "a")]));

        Assert.Equal(("document.envoiInvalide", message), (refus.Code, refus.Message));
    }

    /// <summary>Fin manquante (IOException du lecteur) et en-têtes au-delà de sa limite de 16 (InvalidDataException).</summary>
    [Fact]
    public async Task Forme_mal_formee_refusee()
    {
        var enTetes = string.Join("\r\n", Enumerable.Range(1, 20).Select(rang => $"X-Entete-{rang}: {rang}"));

        var tronque = await Refuse(Type, Corps([Fichier("a.txt", "a")], fin: false));
        var vide = await Refuse(Type, []);
        var tropDEnTetes = await Refuse(Type, Corps([(enTetes, "a"u8.ToArray())]));

        Assert.Equal(("document.envoiInvalide", "envoi illisible : forme multipart mal formée."), (tronque.Code, tronque.Message));
        Assert.Equal("document.envoiInvalide", vide.Code);
        Assert.Equal("document.envoiInvalide", tropDEnTetes.Code);
    }

    /// <summary>Une annulation n'est pas une forme mal formée : elle se propage (filtre de l'exception).</summary>
    [Fact]
    public async Task Annulation_propagee()
    {
        using var source = new CancellationTokenSource();
        await source.CancelAsync();

        Func<Task> appel = async () => await EnvoiDocuments.Analyser(Type, Corps([Fichier("a.txt", "a")]), source.Token);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(appel);
    }

    [Theory]
    [InlineData("form-data; name=\"f\"; filename=\"a.txt\"", "a.txt")]
    [InlineData("form-data; name=\"f\"; filename=a.txt", "a.txt")]
    [InlineData("form-data; name=\"f\"; filename=\"a.txt\"; filename*=UTF-8''r%C3%A9union.txt", "réunion.txt")]
    public void Nom_donne_par_le_navigateur_filename_etoile_prefere(string disposition, string attendu) =>
        Assert.Equal(attendu, EnvoiDocuments.NomDe(ContentDispositionHeaderValue.Parse(disposition)));
}
