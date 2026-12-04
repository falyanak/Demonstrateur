using ExpressionBesoin.Domain;

namespace ExpressionBesoin.Infrastructure.Reseau;

/// <summary>Passage des appels sortants (lot G1, DEB-Q241).</summary>
public enum ModeProxy
{
    /// <summary>Proxy du système de l'utilisateur (réglages Internet, variables <c>HTTP(S)_PROXY</c>) : le poste.</summary>
    Systeme,

    /// <summary>Connexion directe, sans proxy.</summary>
    Aucun,

    /// <summary>Proxy d'adresse fixée par l'environnement : les serveurs (DEB-Q245).</summary>
    Explicite,
}

/// <summary>Identifiants remis au proxy explicite (DEB-Q241) ; jamais un mot de passe lu dans un fichier.</summary>
public enum IdentifiantsProxy
{
    /// <summary>Aucun identifiant remis.</summary>
    Aucun,

    /// <summary>Identifiants Windows de l'identité qui exécute le site (pool IIS, ou session du développeur).</summary>
    Pool,
}

/// <summary>
/// Réglage du proxy sortant d'un environnement (lot G1, DEB-Q241), lu par une fonction pure (<c>CompositionReseau.Lire</c>,
/// Web) et appliqué par <see cref="TransportHttp.Creer"/>. Construit par ses trois fabriques seulement : <see cref="Adresse"/>
/// n'existe qu'en mode <see cref="ModeProxy.Explicite"/>. Une classe et non un record : l'adresse du proxy des serveurs est
/// une donnée d'infrastructure interne (DEB-Q245), qu'un <c>ToString</c> de record écrirait dans un journal.
/// </summary>
public sealed class ReglageProxy
{
    private ReglageProxy(ModeProxy mode, Uri? adresse, ListeImmuable<string> contournements, IdentifiantsProxy identifiants)
    {
        Mode = mode;
        Adresse = adresse;
        Contournements = contournements;
        Identifiants = identifiants;
    }

    /// <summary>Proxy du système, identifiants Windows de l'utilisateur remis au seul proxy (comportement d'avant G1).</summary>
    public static ReglageProxy Systeme { get; } = new(ModeProxy.Systeme, null, ListeImmuable<string>.Vide, IdentifiantsProxy.Pool);

    /// <summary>Connexion directe.</summary>
    public static ReglageProxy Aucun { get; } = new(ModeProxy.Aucun, null, ListeImmuable<string>.Vide, IdentifiantsProxy.Aucun);

    public ModeProxy Mode { get; }

    /// <summary>Adresse du proxy ; non nulle en mode <see cref="ModeProxy.Explicite"/> seulement.</summary>
    public Uri? Adresse { get; }

    /// <summary>Motifs d'hôte joints sans proxy (<see cref="Contournement"/>), en minuscules ; vides hors mode explicite.</summary>
    public ListeImmuable<string> Contournements { get; }

    public IdentifiantsProxy Identifiants { get; }

    /// <summary>
    /// Proxy explicite. Les contrôles (adresse http(s) absolue sans identifiants, motifs valides) sont faits par la lecture
    /// de la configuration, en amont.
    /// </summary>
    public static ReglageProxy Explicite(Uri adresse, ListeImmuable<string> contournements, IdentifiantsProxy identifiants) =>
        new(ModeProxy.Explicite, adresse, contournements, identifiants);
}
