using ExpressionBesoin.Application.Dictee;
using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Web.Hebergement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpressionBesoin.Web.Controllers;

/// <summary>Modèle de la vue Dialogue : fiche consultée par le front, dictée offerte ou non (lot S1, DEB-Q132).</summary>
public sealed record ModeleDialogue(Guid Fiche, bool Dictee);

/// <summary>
/// Modèle de l'accueil : ménage des démonstrations offert ou non (lot E3, DEB-Q148) ; dépôt des cas de sonde dans leur
/// dossier offert ou non (lot E8, DEB-Q185).
/// </summary>
public sealed record ModeleAccueil(bool Menage, bool Depot);

public sealed class HomeController(ServiceDictee dictee, ServiceMenage menage, DepotCas depot) : Controller
{
    /// <summary>
    /// Accueil, page Liste (F3) ; le bouton du ménage n'est rendu que s'il est permis (lot E3), avec l'attribut
    /// <c>data-depot</c> qui dit si les cas se déposent dans leur dossier (lot E8).
    /// </summary>
    public IActionResult Index() => View(new ModeleAccueil(menage.Permis, depot.Disponible));

    /// <summary>
    /// Page Dialogue d'une fiche (DEB-Q48) : <c>Home/Dialogue/{id}</c>, identifiant Guid non vide, sinon 404. La vue ne lit
    /// pas la fiche : le front la consulte par l'API (fiche inconnue → refus <c>fiche.introuvable</c> affiché). Elle dit
    /// seulement si la dictée est offerte (attribut <c>data-dictee</c>, lot S1).
    /// </summary>
    public IActionResult Dialogue(Guid? id) =>
        id is { } fiche && fiche != Guid.Empty ? View(new ModeleDialogue(fiche, dictee.Disponible)) : NotFound();

    /// <summary>Page d'erreur : anonyme (E5, DEB-Q166), elle doit s'afficher même quand l'identité manque.</summary>
    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View();
}
