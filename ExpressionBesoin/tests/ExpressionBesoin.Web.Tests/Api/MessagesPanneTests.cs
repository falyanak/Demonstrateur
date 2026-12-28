using ExpressionBesoin.Infrastructure.IA;
using ExpressionBesoin.Web.Api;

namespace ExpressionBesoin.Web.Tests.Api;

/// <summary>
/// Code et message d'une panne choisis par le serveur (lot K5, DEB-Q327, DEB-Q331, DEB-Q332) : table de vérité, heures de
/// Paris recalculées par réplique Python (zoneinfo), arrondi à la minute supérieure, jamais une heure fausse.
/// </summary>
public sealed class MessagesPanneTests
{
    private static readonly TimeZoneInfo Paris = TimeZoneInfo.FindSystemTimeZoneById("Europe/Paris");

    private static (string, string, int?, DateTimeOffset?) Champs(PanneVue vue) => (vue.Code, vue.Message, vue.DelaiSecondes, vue.RemiseAZero);

    private static DateTimeOffset? Instant(string? texte) =>
        texte is null ? null : DateTimeOffset.Parse(texte, System.Globalization.CultureInfo.InvariantCulture);

    [Theory]
    [InlineData(ClassePanne.QuotaMinute, 15000, null, true, "panne.quota", "Albert a reçu trop de demandes cette minute ; réessayer dans 15 s.", 15)]
    [InlineData(ClassePanne.QuotaMinute, 1200, null, true, "panne.quota", "Albert a reçu trop de demandes cette minute ; réessayer dans 2 s.", 2)]
    [InlineData(ClassePanne.QuotaMinute, null, null, true, "panne.quota", "Albert a reçu trop de demandes cette minute ; réessayer dans une minute.", null)]
    [InlineData(ClassePanne.QuotaJour, null, "2026-11-22T00:00:00+00:00", true, "panne.quota", "Quota du jour d'Albert épuisé ; il sera rétabli vers 01:00 (heure de Paris).", null)]
    [InlineData(ClassePanne.QuotaJour, null, "2026-11-22T00:00:00+00:00", false, "panne.quota", "Quota du jour d'Albert épuisé ; réessayer plus tard.", null)]
    [InlineData(ClassePanne.QuotaJour, null, null, true, "panne.quota", "Quota du jour d'Albert épuisé ; réessayer plus tard.", null)]
    [InlineData(ClassePanne.QuotaFenetreInconnue, null, null, true, "panne.quota", "Quota d'Albert atteint ; réessayer plus tard.", null)]
    [InlineData(ClassePanne.Saturation, 20000, null, true, "panne.saturation", "Le modèle d'Albert est saturé ; réessayer dans 20 s.", 20)]
    [InlineData(ClassePanne.Saturation, null, null, true, "panne.saturation", "Le modèle d'Albert est saturé ; réessayer dans quelques instants.", null)]
    [InlineData(ClassePanne.Reseau, null, null, true, "panne.reseau", "Albert est injoignable (réseau ou proxy) ; réessayer.", null)]
    [InlineData(ClassePanne.Fournisseur, null, null, true, "panne.fournisseur", "Albert est en panne ; votre message est conservé, réessayez plus tard.", null)]
    [InlineData(ClassePanne.Autre, 3000, "2026-11-22T00:00:00+00:00", true, "panne.technique", "Service momentanément indisponible ; réessayer.", null)]
    public void Code_et_message_par_classe(ClassePanne classe, int? delaiMs, string? remise, bool paris, string code, string message, int? delai)
    {
        var echec = new EchecAlbert(classe, delaiMs is { } ms ? TimeSpan.FromMilliseconds(ms) : null, Instant(remise));
        var attendue = classe == ClassePanne.Autre ? null : Instant(remise);

        Assert.Equal((code, message, delai, attendue), Champs(MessagesPanne.Decrire(echec, paris ? Paris : null)));
    }

    [Fact]
    public void Panne_sans_echec_d_albert_technique() =>
        Assert.Equal(
            ("panne.technique", "Service momentanément indisponible ; réessayer.", (int?)null, (DateTimeOffset?)null),
            Champs(MessagesPanne.Decrire(null, Paris)));

    [Theory]
    [InlineData(15000, 15)]
    [InlineData(10000, 10)]
    [InlineData(10001, 11)]
    [InlineData(1200, 2)]
    [InlineData(999, 1)]
    [InlineData(0, 1)]
    public void Secondes_arrondies_au_dessus_au_moins_une(int millisecondes, int secondes) =>
        Assert.Equal(secondes, MessagesPanne.Secondes(TimeSpan.FromMilliseconds(millisecondes)));

    /// <summary>Heure d'hiver (UTC+1), d'été (UTC+2), arrondi à la minute supérieure, passage à l'heure d'été du 29/03/2026.</summary>
    [Theory]
    [InlineData("2026-11-22T00:00:00+00:00", "01:00")]
    [InlineData("2026-12-17T23:00:30+00:00", "00:01")]
    [InlineData("2026-07-01T22:59:00+00:00", "00:59")]
    [InlineData("2026-07-01T22:58:00.0000001+00:00", "00:59")]
    [InlineData("2026-03-29T00:59:59+00:00", "02:00")]
    [InlineData("2026-03-29T01:00:00+00:00", "03:00")]
    public void Heure_de_paris_arrondie_a_la_minute_superieure(string instant, string heure) =>
        Assert.Equal(heure, MessagesPanne.Heure(Instant(instant)!.Value, Paris));

    [Fact]
    public void Fuseau_de_paris_puis_repli_windows_sinon_aucun()
    {
        var demandes = new List<string>();
        Assert.Same(Paris, MessagesPanne.FuseauParis(identifiant =>
        {
            demandes.Add(identifiant);
            return Paris;
        }));
        Assert.Equal(new[] { "Europe/Paris" }, demandes);

        demandes.Clear();
        Assert.Same(TimeZoneInfo.Utc, MessagesPanne.FuseauParis(identifiant =>
        {
            demandes.Add(identifiant);
            return identifiant == "Romance Standard Time" ? TimeZoneInfo.Utc : null;
        }));
        Assert.Equal(new[] { "Europe/Paris", "Romance Standard Time" }, demandes);

        Assert.Null(MessagesPanne.FuseauParis(_ => null));
    }

    [Fact]
    public void Fuseau_du_systeme_inconnu_sans_exception()
    {
        Assert.Null(PointsFiches.ChercherFuseau("Zone/Inexistante"));
        Assert.Equal(Paris.BaseUtcOffset, PointsFiches.ChercherFuseau("Europe/Paris")!.BaseUtcOffset);
    }

    [Fact]
    public void Codes() =>
        Assert.Equal(
            ("panne.quota", "panne.saturation", "panne.reseau", "panne.fournisseur", "Service momentanément indisponible ; réessayer."),
            (MessagesPanne.Quota, MessagesPanne.Saturation, MessagesPanne.Reseau, MessagesPanne.Fournisseur, MessagesPanne.MessageTechnique));
}
