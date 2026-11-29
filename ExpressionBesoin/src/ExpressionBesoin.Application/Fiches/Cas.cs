using System.Collections.Immutable;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;

namespace ExpressionBesoin.Application.Fiches;

/// <summary>
/// Réponse de l'agent dans un dialogue : code de la rubrique questionnée par le message de l'application qui la
/// précède (<see cref="Dialogue.RubriqueQuestionnee"/>), <c>null</c> si aucune n'est reconnue (relance de fin, réponse
/// hors périmètre, message antérieur au lot A5).
/// </summary>
public sealed record ReponseAgent(string? Rubrique, string Texte);

/// <summary>
/// Cas de sonde (lot E3b, DEB-Q179) : un dialogue qui a abouti à une fiche complète et téléchargeable, donc VALIDÉE.
/// <paramref name="DemandeInitiale"/> : premier message de l'agent (vide si la fiche a été remplie sans dialogue) ;
/// <paramref name="Reponses"/> : ses messages suivants, chacun rangé sous la rubrique alors questionnée, pour qu'une sonde
/// rejoue l'agent quel que soit l'ordre des questions ; <paramref name="Echanges"/> : le dialogue complet, tel
/// qu'enregistré, comme référence. Le .docx n'en fait pas partie : il se régénère à l'octet près depuis la fiche (DEB-Q37).
/// </summary>
public sealed record CasSonde(
    FicheBesoin Fiche,
    string DemandeInitiale,
    ListeImmuable<ReponseAgent> Reponses,
    ListeImmuable<Echange> Echanges);

/// <summary>Décisions de l'export des cas de sonde (lot E3b, DEB-Q179), fonctions PURES.</summary>
public static class DecisionsCas
{
    /// <summary>Une fiche est un cas quand elle est validée : seule une fiche validée est téléchargeable (plan §5).</summary>
    public static bool EstUnCas(ResumeFiche resume) => resume.Statut == Statut.Validee;

    /// <summary>
    /// Cas d'une fiche et de son dialogue : un seul parcours ; chaque message de l'application fixe la rubrique
    /// questionnée, chaque message de l'agent après le premier y est rangé.
    /// </summary>
    public static CasSonde Construire(FicheBesoin fiche, ListeImmuable<Echange> echanges)
    {
        var demande = "";
        var premier = true;
        Rubrique? questionnee = null;
        var reponses = ImmutableArray.CreateBuilder<ReponseAgent>();
        foreach (var echange in echanges)
        {
            if (echange.Auteur == AuteurEchange.IA)
            {
                questionnee = Dialogue.RubriqueQuestionnee(echange.Texte);
            }
            else if (premier)
            {
                demande = echange.Texte;
                premier = false;
            }
            else
            {
                reponses.Add(new ReponseAgent(questionnee is { } rubrique ? Catalogue.Definition(rubrique).Code : null, echange.Texte));
            }
        }

        return new CasSonde(fiche, demande, ListeImmuable<ReponseAgent>.De(reponses), echanges);
    }
}
