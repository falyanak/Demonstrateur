using System.Text.Json;
using ExpressionBesoin.Application.Fiches;
using ExpressionBesoin.Domain;
using ExpressionBesoin.Domain.Fiches;
using ExpressionBesoin.Infrastructure.IA;

namespace ExpressionBesoin.Infrastructure.Tests.IA;

/// <summary>
/// Demande dédiée au résumé (lot HY15, DEB-Q457) : matière envoyée, schéma, requête réelle sur un faux fournisseur. La qualité du
/// texte rédigé ne se juge qu'avec l'IA réelle.
/// </summary>
public sealed class PromptResumeTests
{
    private const string Reponse = "{\"resume\":\"Un outil.\"}";

    private static readonly OptionsIA Options =
        new(new Uri("https://albert.test/v1"), "modele-essai", "cle-" + "essai") { Temperature = 0.1f };

    private static ContexteTour Contexte(ContexteIncident? incident = null) =>
        new(
            "résumé",
            ListeImmuable<Echange>.De([new Echange(AuteurEchange.IA, "Dialogue à ne pas envoyer.", Essais.T0)]),
            ListeImmuable<EtatRubrique>.De(
            [
                new EtatRubrique("application", "Application ou service concerné", true, "Classeur", "Remplacement"),
                new EtatRubrique("intitule", "Intitulé court", true, null, "Réservation"),
                new EtatRubrique("resume", "Résumé", true, null, "ancien résumé"),
                new EtatRubrique("difficultes", "Difficultés rencontrées", true, "Doublons\r\nRetards\nOublis", null),
                new EtatRubrique("exempleRepresentatif", "Exemple représentatif", false, null, null),
                new EtatRubrique("echeance", "Échéance", false, "neuf mois", null),
            ]),
            ListeImmuable<string>.Vide,
            "resume",
            ListeImmuable<string>.Vide)
        {
            ResumeDemande = true,
            Incident = incident,
        };

    [Fact]
    public void Demande_une_ligne_par_rubrique_remplie_valeur_retenue_d_abord()
    {
        Assert.Equal(
            "Rubriques de la fiche :\n"
            + "- Application ou service concerné : Classeur\n"
            + "- Intitulé court : Réservation\n"
            + "- Difficultés rencontrées : Doublons Retards Oublis\n"
            + "- Échéance : neuf mois\n",
            PromptResume.Demande(Contexte()));
    }

    /// <summary>Un seul appel, ni dialogue ni consignes ordinaires, schéma strict d'un seul champ obligatoire ; de même pour un incident.</summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Requete_dediee_au_resume(bool incident)
    {
        var faux = new FauxFournisseurIA(() => FauxFournisseurIA.Completion(Reponse));
        using var assistant = AssistantIAAlbert.Creer(Options, faux);
        var contexte = Contexte(incident ? new ContexteIncident(null, null) : null);

        Assert.Equal(Reponse, await assistant.Repondre(contexte, Essais.Annulation));

        using var corps = JsonDocument.Parse(Assert.Single(faux.Requetes).Corps!);
        var racine = corps.RootElement;
        Assert.Equal("modele-essai", racine.GetProperty("model").GetString());
        Assert.Equal(0.1, racine.GetProperty("temperature").GetDouble(), 3);
        Assert.Equal(
            new[] { ("system", PromptResume.Consignes), ("user", PromptResume.Demande(contexte)) },
            racine.GetProperty("messages").EnumerateArray()
                .Select(message => (message.GetProperty("role").GetString()!, message.GetProperty("content").GetString()!))
                .ToArray());
        var schema = racine.GetProperty("response_format").GetProperty("json_schema");
        Assert.Equal(("resume_fiche", true), (schema.GetProperty("name").GetString(), schema.GetProperty("strict").GetBoolean()));
        var forme = schema.GetProperty("schema");
        Assert.False(forme.GetProperty("additionalProperties").GetBoolean());
        Assert.Equal(new[] { "resume" }, forme.GetProperty("required").EnumerateArray().Select(nom => nom.GetString()).ToArray());
        Assert.Equal(new[] { "resume" }, forme.GetProperty("properties").EnumerateObject().Select(propriete => propriete.Name).ToArray());
    }
}
