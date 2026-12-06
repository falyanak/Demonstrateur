using ExpressionBesoin.Domain;
using ExpressionBesoin.Infrastructure.Reseau;

namespace ExpressionBesoin.Web.Hebergement;

/// <summary>
/// Proxy sortant par environnement (lot G1, DEB-Q241, DEB-Q245, DEB-Q248) : section <see cref="CleSection"/> d'un
/// <c>appsettings.{environnement}.json</c>, jamais d'<c>appsettings.json</c> (comme <c>Fiches:Base</c>, DEB-Q55).
/// <see cref="Mode"/> = <see cref="Systeme"/> (poste), <see cref="Aucun"/> ou <see cref="Explicite"/> (serveurs) ; en mode
/// explicite, <see cref="Adresse"/> (fichier des secrets du serveur, <see cref="FichierSecrets"/>, DEB-Q299, ou variable
/// d'environnement <see cref="VariableAdresse"/> du pool ; jamais versionnée),
/// <see cref="Contournements"/> facultatifs (motifs d'hôte, <see cref="Contournement"/>) et <see cref="Identifiants"/>
/// (<see cref="Pool"/> ou <see cref="Aucun"/>). Lecture PURE (<see cref="Lire"/>) ; absente ou fautive → arrêt au
/// démarrage (<see cref="Reglage"/>), message qui ne cite jamais l'adresse (elle pourrait porter un compte).
/// </summary>
public static class CompositionReseau
{
    public const string CleSection = "Reseau:Proxy";

    public const string Mode = "Mode";

    public const string Adresse = "Adresse";

    public const string Contournements = "Contournements";

    public const string Identifiants = "Identifiants";

    public const string Systeme = "Systeme";

    public const string Aucun = "Aucun";

    public const string Explicite = "Explicite";

    public const string Pool = "Pool";

    /// <summary>Variable d'environnement de l'adresse sur un serveur (DEB-Q245), forme .NET de <c>Reseau:Proxy:Adresse</c>.</summary>
    public const string VariableAdresse = "Reseau__Proxy__Adresse";

    /// <summary>
    /// Réglage de la configuration finale ; refus → exception, le site ne démarre pas (appelé par la composition du
    /// transport, résolu par <see cref="CompositionFiches.Initialiser"/>).
    /// </summary>
    public static ReglageProxy Reglage(IConfiguration configuration) =>
        Lire(configuration.GetSection(CleSection).AsEnumerable(makePathsRelative: true)).Match(
            reglage => reglage,
            refus => throw new InvalidOperationException(refus.Message));

    /// <summary>
    /// Lecture PURE de la section : <paramref name="cles"/> = paires (chemin relatif à <see cref="CleSection"/>, valeur),
    /// une valeur nulle étant un nœud intermédiaire ou une clé absente. Clé inconnue, clé du mode explicite dans un autre
    /// mode, valeur fautive → refus. Casse des clés et des valeurs ignorée, espaces de bord retirés.
    /// </summary>
    public static Resultat<ReglageProxy> Lire(IEnumerable<KeyValuePair<string, string?>> cles)
    {
        string? mode = null;
        string? adresse = null;
        string? identifiants = null;
        var contournements = new List<(string Rang, string Valeur)>();
        foreach (var (cle, valeur) in cles)
        {
            if (valeur is null)
            {
                continue;
            }

            if (Egal(cle, Mode))
            {
                mode = valeur.Trim();
            }
            else if (Egal(cle, Adresse))
            {
                adresse = valeur.Trim();
            }
            else if (Egal(cle, Identifiants))
            {
                identifiants = valeur.Trim();
            }
            else if (Egal(cle, Contournements))
            {
                if (valeur.Trim().Length > 0)
                {
                    return Refuser("reseau.contournementsInvalides", Contournements, "liste de motifs d'hôte attendue (Contournements:0, Contournements:1…).");
                }
            }
            else if (RangDeContournement(cle) is { } rang)
            {
                contournements.Add((rang, valeur));
            }
            else
            {
                return Refuser("reseau.cleInconnue", cle, $"clé inconnue ; clés attendues : {Mode}, {Adresse}, {Contournements}, {Identifiants}.");
            }
        }

        if (Egal(mode, Systeme) || Egal(mode, Aucun))
        {
            var sansObjet = adresse is not null ? Adresse : identifiants is not null ? Identifiants : contournements.Count > 0 ? Contournements : null;
            return sansObjet is not null
                ? Refuser("reseau.cleSansObjet", sansObjet, $"sans objet en mode {mode} (seulement en mode {Explicite}) : la retirer, ou {Mode} = {Explicite}.")
                : Resultat.Succes(Egal(mode, Systeme) ? ReglageProxy.Systeme : ReglageProxy.Aucun);
        }

        if (!Egal(mode, Explicite))
        {
            return Refuser("reseau.modeInvalide", Mode, $"{Systeme}, {Aucun} ou {Explicite} attendu (reçu « {mode} ») ; voir appsettings.{{environnement}}.json.");
        }

        if (string.IsNullOrEmpty(adresse))
        {
            return Refuser("reseau.adresseAbsente", Adresse, $"adresse http(s) absolue du proxy attendue, posée sur le serveur dans le fichier des secrets ({FichierSecrets.Cle}) ou par la variable d'environnement {VariableAdresse} du pool (jamais dans un fichier versionné, DEB-Q245, DEB-Q299).");
        }

        if (!Uri.TryCreate(adresse, UriKind.Absolute, out var uri) || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
            || uri.PathAndQuery != "/" || uri.Fragment.Length > 0)
        {
            return Refuser("reseau.adresseInvalide", Adresse, $"adresse http(s) absolue du proxy attendue, sans chemin (valeur non citée) ; voir la variable {VariableAdresse}.");
        }

        if (uri.UserInfo.Length > 0)
        {
            return Refuser("reseau.adresseAvecCompte", Adresse, $"aucun compte dans l'adresse du proxy (valeur non citée) : {Identifiants} = {Pool}, identité qui exécute le site.");
        }

        if (!Egal(identifiants, Pool) && !Egal(identifiants, Aucun))
        {
            return Refuser("reseau.identifiantsInvalides", Identifiants, $"{Pool} (identité qui exécute le site) ou {Aucun} attendu (reçu « {identifiants} »).");
        }

        var motifs = new List<string>(contournements.Count);
        foreach (var (rang, valeur) in contournements.OrderBy(element => element.Rang.Length).ThenBy(element => element.Rang, StringComparer.Ordinal))
        {
            if (Contournement.Normaliser(valeur) is not { } motif)
            {
                return Refuser("reseau.motifInvalide", $"{Contournements}:{rang}", $"motif d'hôte attendu : nom exact (intranet.interne.fr) ou suffixe (*.interne.fr), lettres, chiffres, « - » et « . » (reçu « {valeur} »).");
            }

            motifs.Add(motif);
        }

        return Resultat.Succes(ReglageProxy.Explicite(uri, ListeImmuable<string>.De(motifs), Egal(identifiants, Pool) ? IdentifiantsProxy.Pool : IdentifiantsProxy.Aucun));
    }

    /// <summary>Rang d'une clé <c>Contournements:N</c> (chiffres seuls), sinon <c>null</c>.</summary>
    private static string? RangDeContournement(string cle)
    {
        var prefixe = Contournements + ":";
        if (!cle.StartsWith(prefixe, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var rang = cle[prefixe.Length..];
        return rang.Length > 0 && rang.All(char.IsAsciiDigit) ? rang : null;
    }

    private static bool Egal(string? lu, string attendu) => string.Equals(lu, attendu, StringComparison.OrdinalIgnoreCase);

    private static Resultat<ReglageProxy> Refuser(string code, string cle, string attente) =>
        Resultat<ReglageProxy>.Echec(new Refus(code, $"Configuration {CleSection}:{cle} : {attente}"));
}
