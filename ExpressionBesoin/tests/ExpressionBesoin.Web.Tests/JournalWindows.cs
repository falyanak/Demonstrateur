using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.EventLog;

namespace ExpressionBesoin.Web.Tests;

/// <summary>
/// Journal Application de Windows tenu hors des tests (lot HY8, DEB-HY3, DEB-T001) : sous Windows, l'hôte par défaut
/// d'ASP.NET Core y écrit tout avertissement et toute erreur ; les pannes VOULUES des tests y passeraient pour des pannes
/// du site. Seul ce fournisseur est retiré ; l'application, elle, le garde.
/// </summary>
internal static class JournalWindows
{
    /// <summary>Vrai pour l'inscription du fournisseur <c>EventLog</c>, telle que la pose <c>AddEventLog()</c>.</summary>
    public static bool EstInscription(ServiceDescriptor service) =>
        service.ServiceType == typeof(ILoggerProvider) && service.ImplementationType == typeof(EventLogLoggerProvider);

    public static void Retirer(IServiceCollection services)
    {
        foreach (var service in services.Where(EstInscription).ToArray())
        {
            services.Remove(service);
        }
    }
}
