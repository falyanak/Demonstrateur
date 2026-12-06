namespace ExpressionBesoin.Web.Tests;

/// <summary>
/// Ménage des dossiers temporaires des tests (lot W3d, DEB-A20) : sous Windows, un programme tiers (antivirus,
/// indexation) peut ouvrir un instant un fichier tout juste écrit (<c>fiches.db</c>) ; la suppression est retentée, puis
/// abandonnée sans exception : le dossier reste dans <c>%TEMP%</c>, sans effet sur les résultats (ménage, pas un
/// comportement sous test). Mesure : 1 erreur de nettoyage sur 21 passages de la suite Web
/// (<c>PointsCategorieTests</c>, <c>UsineMenage</c>, « fiches.db … used by another process »).
/// </summary>
internal static class MenageEssai
{
    /// <summary>Essais de suppression avant abandon.</summary>
    public const int Essais = 10;

    /// <summary>Attente entre deux essais.</summary>
    public static readonly TimeSpan Attente = TimeSpan.FromMilliseconds(100);

    /// <summary>
    /// Supprime <paramref name="chemin"/> et son contenu ; vrai s'il n'existe plus (absent dès le départ compris), faux
    /// s'il est resté verrouillé à chacun des <paramref name="essais"/>. Ne lève jamais d'<see cref="IOException"/> ni
    /// d'<see cref="UnauthorizedAccessException"/>.
    /// </summary>
    public static bool Supprimer(string chemin, int essais = Essais, TimeSpan? attente = null)
    {
        for (var essai = 1; essai <= essais; essai++)
        {
            try
            {
                if (Directory.Exists(chemin))
                {
                    Directory.Delete(chemin, recursive: true);
                }

                return true;
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                if (essai < essais)
                {
                    Thread.Sleep(attente ?? Attente);
                }
            }
        }

        return !Directory.Exists(chemin);
    }
}
