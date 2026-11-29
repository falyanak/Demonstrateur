using ExpressionBesoin.Domain;

namespace ExpressionBesoin.Web.Hebergement;

/// <summary>
/// Dépôt des cas de sonde dans leur dossier du poste (lot E8, DEB-Q185) : COQUILLE sans décision, qui écrit un fichier dont
/// le nom et le contenu viennent des fonctions pures de <c>Api/Vues.cs</c> (<c>ExportCasVue</c>). Le dossier vient de
/// <c>Demonstration:DossierCas</c> (<c>appsettings.Localhost.json</c> seul, <see cref="CompositionFiches.DossierCas"/>) ;
/// absent : dépôt indisponible. Création EXCLUSIVE : un fichier existant n'est jamais écrasé (l'écriture lève, la route
/// répond 503). Écriture synchrone : quelques centaines de Ko au plus, sur le poste seulement.
/// </summary>
public sealed class DepotCas(string? dossier)
{
    public static readonly Refus Indisponible = new(
        "cas.depotIndisponible",
        "Dépôt des cas de sonde indisponible : aucun dossier configuré (Demonstration:DossierCas), poste de démonstration seulement.");

    public bool Disponible => dossier is not null;

    /// <summary>Dossier créé s'il manque, puis <paramref name="nom"/> écrit ; appelée seulement si <see cref="Disponible"/>.</summary>
    public void Deposer(ReadOnlySpan<byte> octets, string nom)
    {
        Directory.CreateDirectory(dossier!);
        using var flux = new FileStream(Path.Combine(dossier!, nom), FileMode.CreateNew, FileAccess.Write, FileShare.None);
        flux.Write(octets);
    }
}
