using ExpressionBesoin.Domain;

namespace ExpressionBesoin.Web.Hebergement;

/// <summary>
/// Fichier des secrets d'un serveur (lot W3, DEB-Q299) : fichier JSON HORS du dépôt et hors des versions livrées, dans un
/// dossier à part tenu par les administrateurs du serveur (droits : lecture pour l'identité du pool) ; il porte l'adresse
/// du proxy (<c>Reseau:Proxy:Adresse</c>) et la clé de l'IA (<c>ALBERT_API_KEY</c>) sous les clés mêmes de la
/// configuration. Son chemin, qui n'est pas un secret, est donné par <see cref="Cle"/> dans un
/// <c>appsettings.{environnement}.json</c> ; absent → aucun fichier lu. Fichier absent au chemin donné → rien de lu : le
/// site s'arrête alors sur l'adresse ou la clé manquante, message explicite. Les variables d'environnement gardent la
/// priorité (IIS local : variables du pool, DEB-Q261). Lecture du chemin PURE (<see cref="Chemin"/>), coquille
/// <see cref="Ajouter"/> sans décision ; aucune valeur du fichier n'est jamais citée.
/// </summary>
public static class FichierSecrets
{
    public const string Cle = "Hebergement:FichierSecrets";

    /// <summary>
    /// Chemin du fichier : absent ou blanc → <c>null</c> (aucun fichier) ; sinon chemin ABSOLU (lecteur ou partage) d'un
    /// fichier <c>.json</c>, espaces de bord retirés ; tout autre texte → refus <c>secrets.cheminInvalide</c>. Pure.
    /// </summary>
    public static Resultat<string?> Chemin(string? valeur)
    {
        if (string.IsNullOrWhiteSpace(valeur))
        {
            return Resultat.Succes<string?>(null);
        }

        var chemin = valeur.Trim();
        return Path.IsPathFullyQualified(chemin) && chemin.EndsWith(".json", StringComparison.OrdinalIgnoreCase)
            ? Resultat.Succes<string?>(chemin)
            : new Refus("secrets.cheminInvalide", $"Configuration {Cle} : chemin absolu d'un fichier .json attendu (reçu « {chemin} »).");
    }

    /// <summary>
    /// Ajoute à <paramref name="constructeur"/> le fichier désigné par <paramref name="lue"/>, puis de nouveau les
    /// variables d'environnement, pour qu'elles l'emportent sur lui ; aucun chemin → rien n'est ajouté ; chemin fautif →
    /// exception, le site ne démarre pas (appelé par <c>Program</c> avant la composition).
    /// </summary>
    public static void Ajouter(IConfigurationBuilder constructeur, IConfiguration lue)
    {
        var chemin = Chemin(lue[Cle]).Match(c => c, refus => throw new InvalidOperationException(refus.Message));
        if (chemin is null)
        {
            return;
        }

        constructeur.AddJsonFile(chemin, optional: true, reloadOnChange: false);
        constructeur.AddEnvironmentVariables();
    }
}
