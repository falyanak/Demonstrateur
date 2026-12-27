using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.EventLog;

namespace ExpressionBesoin.Web.Tests;

/// <summary>
/// Aucun test Web n'écrit au journal Application de Windows (lot HY8, DEB-HY3) : retrait du seul fournisseur
/// <c>EventLog</c>, puis fournisseurs de l'application composée par <see cref="UsineWeb"/>. Le second test ne mord que sous
/// Windows, seul système où l'hôte par défaut inscrit ce fournisseur.
/// </summary>
public sealed class JournalWindowsTests(UsineWeb usine) : IClassFixture<UsineWeb>
{
    [Fact]
    public void Retirer_ote_le_journal_de_Windows_et_garde_tout_le_reste()
    {
        var services = new ServiceCollection();
        services.AddLogging(journal => journal.AddConsole());
        // Inscription écrite comme la pose AddEventLog(), dont l'appel direct est réservé à Windows (CA1416).
        services.AddSingleton(typeof(ILoggerProvider), typeof(EventLogLoggerProvider));
        services.AddLogging(journal => journal.AddDebug());
        var attendus = services.Where(service => service.ImplementationType != typeof(EventLogLoggerProvider)).ToArray();
        Assert.Equal(attendus.Length + 1, services.Count);

        JournalWindows.Retirer(services);

        Assert.Equal(attendus, services.ToArray());
    }

    [Fact]
    public void Application_composee_par_l_usine_sans_journal_de_Windows_mais_avec_les_autres()
    {
        var fournisseurs = usine.Services.GetServices<ILoggerProvider>().Select(fournisseur => fournisseur.GetType().Name).ToArray();

        Assert.DoesNotContain("EventLogLoggerProvider", fournisseurs);
        Assert.Contains("ConsoleLoggerProvider", fournisseurs);
    }
}
