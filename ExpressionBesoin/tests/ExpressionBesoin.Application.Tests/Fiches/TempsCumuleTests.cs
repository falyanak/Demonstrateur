using System.Collections.Immutable;
using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain;
using static ExpressionBesoin.Application.Tests.Fiches.Essais;

namespace ExpressionBesoin.Application.Tests.Fiches;

/// <summary>
/// Chantier TC (DEB-Q353, DEB-Q354) : temps cumulé par fiche, table de vérité de la règle pure (<see cref="TempsCumule"/>),
/// puis égalité avec la somme des durées de <see cref="DureesTour"/> (une seule règle, même valeur que les bulles).
/// Attendus calculés par une réplique Python indépendante (hors dépôt, <c>replique_tc1.py</c> : regroupement par fiche,
/// paires consécutives, division entière tour par tour, puis somme).
/// </summary>
public sealed class TempsCumuleTests
{
    private static readonly DateTimeOffset Base = new(2026, 12, 19, 10, 0, 0, TimeSpan.Zero);

    /// <summary>Fiche désignée par un chiffre dans les descriptions.</summary>
    private static Guid IdFiche(char chiffre) => new($"6f1c2b3a-0000-4000-8000-00000000000{chiffre}");

    /// <summary>
    /// Instants décrits par « fiche auteur : ticks » séparés par des espaces (« 1A:0 1I:42000000 » : fiche 1, agent à
    /// <see cref="Base"/>, application 4,2 s plus tard) : données de théorie sérialisables.
    /// </summary>
    private static InstantEchange[] Instants(string description) =>
        [.. description
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(element =>
            {
                var auteur = element[1] == 'A' ? AuteurEchange.Agent : AuteurEchange.IA;
                var ticks = long.Parse(element[3..], System.Globalization.CultureInfo.InvariantCulture);
                return new InstantEchange(IdFiche(element[0]), auteur, Base.AddTicks(ticks));
            })];

    /// <summary>Résultat rendu en « fiche=ms » séparés par des espaces, fiches dans l'ordre de leur chiffre.</summary>
    private static string Rendu(IReadOnlyDictionary<Guid, long> temps) =>
        string.Join(' ', "123456789"
            .Where(chiffre => temps.ContainsKey(IdFiche(chiffre)))
            .Select(chiffre => $"{chiffre}={temps[IdFiche(chiffre)].ToString(System.Globalization.CultureInfo.InvariantCulture)}"));

    // --- Table de vérité ---

    [Theory]
    [InlineData("", "")]
    [InlineData("1A:0", "")]
    [InlineData("1A:0 1I:42000000", "1=4200")]
    [InlineData("1A:0 1I:42000000 1A:100000000 1I:112000000", "1=5400")]
    [InlineData("1A:0 1I:0", "1=0")]
    [InlineData("1A:0 1I:30000000000000", "1=3000000000")]
    public void Des_additionne_les_durees_de_tour_de_chaque_fiche(string description, string attendu) =>
        Assert.Equal(attendu, Rendu(TempsCumule.Des(Instants(description))));

    [Fact]
    public void Des_tronque_chaque_tour_avant_l_addition_jamais_la_somme() =>
        // Deux tours de 9 999 ticks : 0 ms chacun, donc 0 (la somme des ticks, 19 998, donnerait 1 ms).
        Assert.Equal("1=0", Rendu(TempsCumule.Des(Instants("1A:0 1I:9999 1A:20000 1I:29999"))));

    [Theory]
    [InlineData("1I:5000000", "")]
    [InlineData("1A:0 1I:10000 1I:30000", "1=1")]
    [InlineData("1A:0 1A:10000 1I:30000", "1=2")]
    public void Des_ne_compte_qu_une_reponse_qui_suit_immediatement_l_agent(string description, string attendu) =>
        Assert.Equal(attendu, Rendu(TempsCumule.Des(Instants(description))));

    [Theory]
    [InlineData("1A:50000 1I:0", "")]
    [InlineData("1A:50000 1I:0 1A:60000 1I:80000", "1=2")]
    public void Des_ignore_un_ecart_negatif(string description, string attendu) =>
        Assert.Equal(attendu, Rendu(TempsCumule.Des(Instants(description))));

    [Theory]
    [InlineData("1A:0 1I:20000 2A:0 2I:70000", "1=2 2=7")]
    [InlineData("1A:0 2I:30000", "")]
    [InlineData("2A:0 2I:70000 1A:0 1I:20000", "1=2 2=7")]
    public void Des_ne_forme_jamais_une_paire_a_cheval_sur_deux_fiches(string description, string attendu) =>
        Assert.Equal(attendu, Rendu(TempsCumule.Des(Instants(description))));

    // --- Une seule règle : égalité avec la somme des bulles ---

    [Theory]
    [InlineData("1A:0 1I:42000000 1A:100000000 1I:112000000")]
    [InlineData("1A:0 1I:9999 1A:20000 1I:29999")]
    [InlineData("1I:5000000 1A:6000000 1I:6500000 1I:9000000 1A:9000000")]
    [InlineData("1A:50000 1I:0 1A:60000 1I:80000")]
    [InlineData("1A:0 1A:10000 1I:30000")]
    public void Des_egale_la_somme_des_durees_de_DureesTour(string description)
    {
        var instants = Instants(description);
        var echanges = ListeImmuable<Echange>.De([.. instants.Select(instant => new Echange(instant.Auteur, "texte", instant.Le))]);
        var durees = DureesTour.DesEchanges(echanges).Where(duree => duree is not null).Select(duree => duree!.Value).ToArray();

        var temps = TempsCumule.Des(instants);

        Assert.Equal(durees.Length == 0 ? "" : "1=" + durees.Sum().ToString(System.Globalization.CultureInfo.InvariantCulture), Rendu(temps));
    }

    // --- Jointure aux résumés ---

    [Fact]
    public void Joindre_garde_l_ordre_des_resumes_et_rend_null_pour_une_fiche_sans_temps()
    {
        var premier = ResumeFiche.De(Validee() with { Id = IdFiche('1') });
        var second = ResumeFiche.De(Validee() with { Id = IdFiche('2') });
        var troisieme = ResumeFiche.De(Validee() with { Id = IdFiche('3') });
        var temps = new Dictionary<Guid, long> { [IdFiche('3')] = 0L, [IdFiche('1')] = 5400L, [IdFiche('9')] = 7L };

        // Lot HY13 : modèles joints de même, indépendamment du temps ; liste vide pour une fiche sans modèle connu.
        var modeles = new Dictionary<Guid, ListeImmuable<string>>
        {
            [IdFiche('2')] = ListeImmuable<string>.De(["m1", "m2"]),
            [IdFiche('3')] = ListeImmuable<string>.De(["m2"]),
            [IdFiche('9')] = ListeImmuable<string>.De(["m9"]),
        };

        var lignes = TempsCumule.Joindre(ImmutableArray.Create(premier, second, troisieme), temps, modeles);

        Assert.Equal(
            new[]
            {
                new LigneListe(premier, 5400L, ListeImmuable<string>.Vide),
                new LigneListe(second, null, ListeImmuable<string>.De(["m1", "m2"])),
                new LigneListe(troisieme, 0L, ListeImmuable<string>.De(["m2"])),
            },
            lignes.ToArray());
    }

    [Fact]
    public void Joindre_sans_resume_rend_une_liste_vide() =>
        Assert.Empty(TempsCumule.Joindre(
            ImmutableArray<ResumeFiche>.Empty,
            new Dictionary<Guid, long> { [IdFiche('1')] = 1L },
            new Dictionary<Guid, ListeImmuable<string>> { [IdFiche('1')] = ListeImmuable<string>.De(["m1"]) }));
}
