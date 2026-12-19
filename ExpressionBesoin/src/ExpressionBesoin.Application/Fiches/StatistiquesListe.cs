using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;

namespace ExpressionBesoin.Application.Fiches;

/// <summary>
/// Statistiques des fiches (chantier GR, DEB-Q360 à DEB-Q362) : <c>ParStatut</c> indexé par l'ordinal de
/// <see cref="Statut"/> (ordre du cycle), <c>ParCategorie</c> par l'ordinal de <see cref="Categorie"/> (ordre du
/// catalogue), <c>SansCategorie</c> pour les fiches sans classement. Listes à égalité structurelle
/// (<see cref="ListeImmuable{T}"/>) : deux statistiques égales se comparent égales.
/// </summary>
public sealed record StatistiquesFiches(
    int Total,
    int Brouillons,
    int Terminees,
    ListeImmuable<int> ParStatut,
    ListeImmuable<int> ParCategorie,
    int SansCategorie,
    long? TempsMoyenValideesMs,
    int ValideesMesurees);

/// <summary>
/// Statistiques de la page Liste (chantier GR, DEB-Q365) : repli PUR, en UNE passe, sur les lignes de
/// <see cref="ServiceFiches.Lister"/> ; aucune requête de plus, une seule règle du temps (celle de TC,
/// <see cref="TempsCumule"/>). Toutes les fiches comptent, incidents compris, filtres de la grille ignorés (DEB-Q363,
/// DEB-Q364).
/// </summary>
public static class StatistiquesListe
{
    /// <summary>Nombre de statuts : taille de <see cref="StatistiquesFiches.ParStatut"/>.</summary>
    public static readonly int NombreStatuts = Enum.GetValues<Statut>().Length;

    /// <summary>
    /// Comptes et temps moyen : brouillons = statut <see cref="Statut.Brouillon"/> seul (<see cref="Statut.ACompleter"/>
    /// compté à part) ; terminées = <see cref="Statut.Validee"/> ou <see cref="Statut.Refusee"/>, les deux statuts sans
    /// transition sortante (DEB-Q360) ; catégorie comptée que le classement soit net ou non (DEB-Q361) ; temps moyen =
    /// moyenne des temps cumulés NON NULS des fiches validées (un temps de 0 compte), arrondi à l'entier, moitié vers le
    /// haut ; <c>null</c> sans validée mesurée (DEB-Q362).
    /// </summary>
    public static StatistiquesFiches De(IEnumerable<LigneListe> lignes)
    {
        var parStatut = new int[NombreStatuts];
        var parCategorie = new int[Categories.Toutes.Length];
        var sansCategorie = 0;
        var total = 0;
        Int128 somme = 0;
        var mesurees = 0;
        foreach (var ligne in lignes)
        {
            total++;
            var resume = ligne.Resume;
            parStatut[(int)resume.Statut]++;
            if (resume.Classement is { } classement)
            {
                parCategorie[(int)classement.Categorie]++;
            }
            else
            {
                sansCategorie++;
            }

            if (resume.Statut == Statut.Validee && ligne.TempsCumuleMs is long temps)
            {
                somme += temps;
                mesurees++;
            }
        }

        return new StatistiquesFiches(
            total,
            parStatut[(int)Statut.Brouillon],
            parStatut[(int)Statut.Validee] + parStatut[(int)Statut.Refusee],
            ListeImmuable<int>.De(parStatut),
            ListeImmuable<int>.De(parCategorie),
            sansCategorie,
            Moyenne(somme, mesurees),
            mesurees);
    }

    /// <summary>
    /// Moyenne entière de durées positives ou nulles, moitié vers le haut : <c>(2 × somme + n) / (2 n)</c> en entiers
    /// sur 128 bits (aucun débordement, aucune virgule flottante) ; <c>null</c> pour <paramref name="nombre"/> nul.
    /// </summary>
    internal static long? Moyenne(Int128 somme, int nombre) =>
        nombre == 0 ? null : (long)((2 * somme + nombre) / (2 * (Int128)nombre));
}
