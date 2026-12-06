namespace ExpressionBesoin.Web.Tests;

/// <summary>Ménage des dossiers temporaires des tests (lot W3d, DEB-A20) : retenté, jamais une exception.</summary>
public sealed class MenageEssaiTests
{
    [Fact]
    public void Dossier_absent_rien_a_faire() =>
        Assert.True(MenageEssai.Supprimer(Path.Combine(Path.GetTempPath(), "deb-absent-" + Guid.NewGuid().ToString("N"))));

    [Fact]
    public void Dossier_present_supprime_avec_son_contenu()
    {
        var dossier = Directory.CreateTempSubdirectory("deb-menage-").FullName;
        File.WriteAllText(Path.Combine(dossier, "fiches.db"), "essai");

        Assert.Equal((true, false), (MenageEssai.Supprimer(dossier), Directory.Exists(dossier)));
    }

    /// <summary>Fichier tenu ouvert sans partage pendant tous les essais (Windows) : abandon sans exception, puis ménage.</summary>
    [Fact]
    public void Dossier_verrouille_abandon_sans_exception()
    {
        var dossier = Directory.CreateTempSubdirectory("deb-verrou-").FullName;
        var fichier = Path.Combine(dossier, "fiches.db");
        bool supprime;
        using (new FileStream(fichier, FileMode.Create, FileAccess.ReadWrite, FileShare.None))
        {
            supprime = MenageEssai.Supprimer(dossier, essais: 3, attente: TimeSpan.FromMilliseconds(10));
        }

        Assert.Equal((false, true), (supprime, File.Exists(fichier)));
        Assert.True(MenageEssai.Supprimer(dossier));
    }
}
