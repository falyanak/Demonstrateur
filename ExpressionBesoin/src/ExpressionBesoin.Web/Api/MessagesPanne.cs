using System.Globalization;
using ExpressionBesoin.Infrastructure.IA;

namespace ExpressionBesoin.Web.Api;

/// <summary>
/// Corps d'une réponse 503 (DEB-Q22, DEB-Q327) : code de la classe, message à l'agent, délai avant de réessayer (secondes)
/// et instant UTC de remise à zéro du quota du jour, <c>null</c> quand ils sont inconnus.
/// </summary>
public sealed record PanneVue(string Code, string Message, int? DelaiSecondes, DateTimeOffset? RemiseAZero);

/// <summary>
/// Code et message d'une panne, choisis par le SERVEUR (DEB-Q50 : aucune règle dans le front), fonctions PURES
/// (DEB-Q327, DEB-Q331, DEB-Q332) : un code par classe (<c>panne.quota</c>, <c>panne.saturation</c>,
/// <c>panne.reseau</c>, <c>panne.fournisseur</c> depuis DEB-Q449 ; <c>panne.technique</c> inchangé pour le reste) ; délai arrondi à la seconde supérieure (au moins
/// 1 s) ; heure de remise à zéro du jour à l'heure de Paris, arrondie à la minute supérieure, pour l'affichage seulement ;
/// fuseau ou instant inconnu → message sans heure, jamais une heure fausse.
/// </summary>
public static class MessagesPanne
{
    public const string Quota = "panne.quota";

    public const string Saturation = "panne.saturation";

    public const string Reseau = "panne.reseau";

    public const string Fournisseur = "panne.fournisseur";

    public const string MessageTechnique = "Service momentanément indisponible ; réessayer.";

    /// <summary>Fuseau de l'affichage (DEB-Q332) : identifiant IANA, puis son équivalent Windows.</summary>
    public static readonly string[] FuseauxParis = ["Europe/Paris", "Romance Standard Time"];

    public static PanneVue Decrire(EchecAlbert? echec, TimeZoneInfo? fuseau) =>
        echec switch
        {
            { Classe: ClassePanne.QuotaMinute, Delai: { } delai } e =>
                Vue(Quota, $"Albert a reçu trop de demandes cette minute ; réessayer dans {Secondes(delai)} s.", e),
            { Classe: ClassePanne.QuotaMinute } e =>
                Vue(Quota, "Albert a reçu trop de demandes cette minute ; réessayer dans une minute.", e),
            { Classe: ClassePanne.QuotaJour, RemiseAZero: { } remise } e when fuseau is { } zone =>
                Vue(Quota, $"Quota du jour d'Albert épuisé ; il sera rétabli vers {Heure(remise, zone)} (heure de Paris).", e),
            { Classe: ClassePanne.QuotaJour } e =>
                Vue(Quota, "Quota du jour d'Albert épuisé ; réessayer plus tard.", e),
            { Classe: ClassePanne.QuotaFenetreInconnue } e =>
                Vue(Quota, "Quota d'Albert atteint ; réessayer plus tard.", e),
            { Classe: ClassePanne.Saturation, Delai: { } delai } e =>
                Vue(Saturation, $"Le modèle d'Albert est saturé ; réessayer dans {Secondes(delai)} s.", e),
            { Classe: ClassePanne.Saturation } e =>
                Vue(Saturation, "Le modèle d'Albert est saturé ; réessayer dans quelques instants.", e),
            { Classe: ClassePanne.Reseau } e =>
                Vue(Reseau, "Albert est injoignable (réseau ou proxy) ; réessayer.", e),
            { Classe: ClassePanne.Fournisseur } e =>
                Vue(Fournisseur, "Albert est en panne ; votre message est conservé, réessayez plus tard.", e),
            _ => new PanneVue(StatutHttp.Panne, MessageTechnique, null, null),
        };

    /// <summary>Premier fuseau trouvé par <paramref name="chercher"/> parmi <see cref="FuseauxParis"/> ; aucun → <c>null</c>.</summary>
    public static TimeZoneInfo? FuseauParis(Func<string, TimeZoneInfo?> chercher)
    {
        foreach (var identifiant in FuseauxParis)
        {
            if (chercher(identifiant) is { } fuseau)
            {
                return fuseau;
            }
        }

        return null;
    }

    /// <summary>Secondes entières avant de réessayer : arrondi supérieur, au moins 1.</summary>
    internal static int Secondes(TimeSpan delai) => Math.Max(1, (int)Math.Ceiling(delai.TotalSeconds));

    /// <summary>Heure locale <c>HH:mm</c> de <paramref name="instant"/>, arrondie à la minute SUPÉRIEURE (« vers 01:00 »).</summary>
    internal static string Heure(DateTimeOffset instant, TimeZoneInfo fuseau)
    {
        var locale = TimeZoneInfo.ConvertTime(instant, fuseau);
        var debordement = locale.Ticks % TimeSpan.TicksPerMinute;
        return locale.AddTicks((TimeSpan.TicksPerMinute - debordement) % TimeSpan.TicksPerMinute).ToString("HH:mm", CultureInfo.InvariantCulture);
    }

    private static PanneVue Vue(string code, string message, EchecAlbert echec) =>
        new(code, message, echec.Delai is { } delai ? Secondes(delai) : null, echec.RemiseAZero);
}
