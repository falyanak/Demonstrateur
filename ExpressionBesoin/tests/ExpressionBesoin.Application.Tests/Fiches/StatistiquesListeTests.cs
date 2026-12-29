using System.Globalization;
using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;

namespace ExpressionBesoin.Application.Tests.Fiches;

/// <summary>
/// Chantier GR (DEB-Q360 à DEB-Q362, DEB-Q365) : table de vérité des statistiques de la liste
/// (<see cref="StatistiquesListe"/>). Attendus calculés par une réplique Python indépendante (hors dépôt,
/// <c>replique_gr1.py</c> : comptes par statut et par catégorie, moyenne en fractions exactes arrondie moitié vers le
/// haut), les mêmes cas que l'oracle de la sonde GR0.
/// </summary>
public sealed class StatistiquesListeTests
{
    private static readonly DateTimeOffset Le = new(2026, 12, 19, 10, 0, 0, TimeSpan.Zero);

    private static readonly string[] Statuts = ["B", "S", "V", "A", "R"];

    /// <summary>
    /// Lignes décrites par « statut:catégorie:temps » séparés par des espaces : statut B, S, V, A ou R (ordre du cycle) ;
    /// catégorie par son ordinal, suffixe « n » pour un classement net, « - » sans classement ; temps en ms ou « - »
    /// (données de théorie sérialisables).
    /// </summary>
    private static LigneListe[] Lignes(string description) =>
        [.. description
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select((element, rang) =>
            {
                var parties = element.Split(':');
                var statut = (Statut)Array.IndexOf(Statuts, parties[0]);
                var classement = parties[1] == "-"
                    ? null
                    : new Classement((Categorie)int.Parse(parties[1].TrimEnd('n'), CultureInfo.InvariantCulture), parties[1].EndsWith('n'));
                long? temps = parties[2] == "-" ? null : long.Parse(parties[2], CultureInfo.InvariantCulture);
                var resume = new ResumeFiche(new Guid(rang + 1, 0, 0, new byte[8]), null, null, "Agent", statut, Le, null, classement, null);
                return new LigneListe(resume, temps, ListeImmuable<string>.Vide);
            })];

    /// <summary>Statistiques rendues en texte : chaque champ lu, dans l'ordre du record.</summary>
    private static string Rendu(StatistiquesFiches statistiques)
    {
        var moyenne = statistiques.TempsMoyenValideesMs is long valeur ? valeur.ToString(CultureInfo.InvariantCulture) : "null";
        return string.Create(
            CultureInfo.InvariantCulture,
            $"total={statistiques.Total} brouillons={statistiques.Brouillons} terminees={statistiques.Terminees} statuts={string.Join(',', statistiques.ParStatut)} categories={string.Join(',', statistiques.ParCategorie)}|{statistiques.SansCategorie} moyenne={moyenne} mesurees={statistiques.ValideesMesurees}");
    }

    // --- Table de vérité ---

    [Theory]
    [InlineData("", "total=0 brouillons=0 terminees=0 statuts=0,0,0,0,0 categories=0,0,0,0,0,0,0|0 moyenne=null mesurees=0")]
    [InlineData("B:-:- S:-:- V:-:- A:-:- R:-:-", "total=5 brouillons=1 terminees=2 statuts=1,1,1,1,1 categories=0,0,0,0,0,0,0|5 moyenne=null mesurees=0")]
    [InlineData("B:2:- V:2n:- S:6:- B:-:- R:0n:-", "total=5 brouillons=2 terminees=2 statuts=2,1,1,0,1 categories=1,0,2,0,0,0,1|1 moyenne=null mesurees=0")]
    public void De_compte_par_statut_et_par_categorie(string description, string attendu) =>
        Assert.Equal(attendu, Rendu(StatistiquesListe.De(Lignes(description))));

    [Theory]
    [InlineData("V:-:1000 V:-:1001", "total=2 brouillons=0 terminees=2 statuts=0,0,2,0,0 categories=0,0,0,0,0,0,0|2 moyenne=1001 mesurees=2")]
    [InlineData("V:-:1 V:-:1 V:-:2", "total=3 brouillons=0 terminees=3 statuts=0,0,3,0,0 categories=0,0,0,0,0,0,0|3 moyenne=1 mesurees=3")]
    [InlineData("V:-:1 V:-:2 V:-:2", "total=3 brouillons=0 terminees=3 statuts=0,0,3,0,0 categories=0,0,0,0,0,0,0|3 moyenne=2 mesurees=3")]
    [InlineData("V:-:2 V:-:3", "total=2 brouillons=0 terminees=2 statuts=0,0,2,0,0 categories=0,0,0,0,0,0,0|2 moyenne=3 mesurees=2")]
    public void De_arrondit_la_moyenne_moitie_vers_le_haut(string description, string attendu) =>
        Assert.Equal(attendu, Rendu(StatistiquesListe.De(Lignes(description))));

    [Theory]
    [InlineData("V:-:- V:-:3000", "total=2 brouillons=0 terminees=2 statuts=0,0,2,0,0 categories=0,0,0,0,0,0,0|2 moyenne=3000 mesurees=1")]
    [InlineData("V:-:- V:-:-", "total=2 brouillons=0 terminees=2 statuts=0,0,2,0,0 categories=0,0,0,0,0,0,0|2 moyenne=null mesurees=0")]
    [InlineData("V:-:0 V:-:1", "total=2 brouillons=0 terminees=2 statuts=0,0,2,0,0 categories=0,0,0,0,0,0,0|2 moyenne=1 mesurees=2")]
    [InlineData("V:-:0", "total=1 brouillons=0 terminees=1 statuts=0,0,1,0,0 categories=0,0,0,0,0,0,0|1 moyenne=0 mesurees=1")]
    public void De_moyenne_les_seules_validees_mesurees_un_zero_compte(string description, string attendu) =>
        Assert.Equal(attendu, Rendu(StatistiquesListe.De(Lignes(description))));

    [Fact]
    public void De_ignore_le_temps_des_autres_statuts() =>
        Assert.Equal(
            "total=5 brouillons=1 terminees=2 statuts=1,1,1,1,1 categories=0,0,0,0,0,0,0|5 moyenne=10 mesurees=1",
            Rendu(StatistiquesListe.De(Lignes("B:-:99999 R:-:50000 S:-:7 A:-:8 V:-:10"))));

    [Theory]
    [InlineData("V:-:4611686018427387905 V:-:4611686018427387907", "total=2 brouillons=0 terminees=2 statuts=0,0,2,0,0 categories=0,0,0,0,0,0,0|2 moyenne=4611686018427387906 mesurees=2")]
    [InlineData("V:-:9223372036854775807 V:-:9223372036854775807 V:-:9223372036854775807", "total=3 brouillons=0 terminees=3 statuts=0,0,3,0,0 categories=0,0,0,0,0,0,0|3 moyenne=9223372036854775807 mesurees=3")]
    public void De_additionne_sans_debordement_ni_virgule_flottante(string description, string attendu) =>
        Assert.Equal(attendu, Rendu(StatistiquesListe.De(Lignes(description))));

    // --- Forme du résultat ---

    [Fact]
    public void De_rend_un_compte_par_statut_et_par_categorie_du_catalogue()
    {
        var statistiques = StatistiquesListe.De([]);

        Assert.Equal((5, 7), (statistiques.ParStatut.Count, statistiques.ParCategorie.Count));
        Assert.Equal(5, StatistiquesListe.NombreStatuts);
    }

    [Fact]
    public void De_egale_un_record_de_memes_valeurs() =>
        Assert.Equal(
            new StatistiquesFiches(
                5, 2, 2, ListeImmuable<int>.De([2, 1, 1, 0, 1]), ListeImmuable<int>.De([1, 0, 2, 0, 0, 0, 1]), 1, null, 0),
            StatistiquesListe.De(Lignes("B:2:- V:2n:- S:6:- B:-:- R:0n:-")));

    [Fact]
    public void De_parcourt_les_lignes_une_seule_fois()
    {
        var lignes = new EnumerableCompte(Lignes("B:-:- V:-:10 R:0:-"));

        var statistiques = StatistiquesListe.De(lignes);

        Assert.Equal((1, 3), (lignes.Parcours, statistiques.Total));
    }

    // --- Moyenne ---

    [Theory]
    [InlineData("0", 0, null)]
    [InlineData("5", 2, 3L)]
    [InlineData("4", 2, 2L)]
    [InlineData("7", 3, 2L)]
    [InlineData("27670116110564327421", 3, 9223372036854775807L)]
    public void Moyenne_entiere_moitie_vers_le_haut_null_sans_valeur(string somme, int nombre, long? attendu) =>
        Assert.Equal(attendu, StatistiquesListe.Moyenne(Int128.Parse(somme, CultureInfo.InvariantCulture), nombre));

    /// <summary>Énumérable qui compte ses parcours.</summary>
    private sealed class EnumerableCompte(IEnumerable<LigneListe> lignes) : IEnumerable<LigneListe>
    {
        public int Parcours { get; private set; }

        public IEnumerator<LigneListe> GetEnumerator()
        {
            Parcours++;
            return lignes.GetEnumerator();
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
