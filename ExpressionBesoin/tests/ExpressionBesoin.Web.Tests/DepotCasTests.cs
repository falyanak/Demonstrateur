using ExpressionBesoin.Web.Hebergement;

namespace ExpressionBesoin.Web.Tests;

/// <summary>
/// Dépôt des cas de sonde (lot E8, DEB-Q185), coquille éprouvée par ses E/S réelles dans un dossier temporaire : dossier
/// créé s'il manque, octets écrits tels quels, fichier existant jamais écrasé.
/// </summary>
public sealed class DepotCasTests : IDisposable
{
    private readonly string _racine = Path.Combine(Path.GetTempPath(), "DEB-cas-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_racine))
        {
            Directory.Delete(_racine, recursive: true);
        }
    }

    [Fact]
    public void Sans_dossier_indisponible() => Assert.False(new DepotCas(null).Disponible);

    [Fact]
    public void Refus_indisponible_code_stable() =>
        Assert.Equal("cas.depotIndisponible", DepotCas.Indisponible.Code);

    [Fact]
    public void Dossier_cree_puis_octets_ecrits_tels_quels()
    {
        var dossier = Path.Combine(_racine, "Sondes", "Cas");
        var depot = new DepotCas(dossier);
        byte[] octets = [0x7B, 0x0A, 0xC3, 0xA9, 0x7D];

        depot.Deposer(octets, "cas-sonde-20261121-100000.json");

        Assert.True(depot.Disponible);
        Assert.Equal(octets, File.ReadAllBytes(Path.Combine(dossier, "cas-sonde-20261121-100000.json")));
    }

    [Fact]
    public void Fichier_existant_jamais_ecrase()
    {
        var depot = new DepotCas(_racine);
        byte[] premier = [1, 2, 3];
        depot.Deposer(premier, "cas.json");

        Assert.Throws<IOException>(() => depot.Deposer(new byte[] { 9 }, "cas.json"));
        Assert.Equal(premier, File.ReadAllBytes(Path.Combine(_racine, "cas.json")));
    }
}
