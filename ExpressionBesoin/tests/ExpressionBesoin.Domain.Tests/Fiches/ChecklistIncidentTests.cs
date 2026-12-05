using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Domain.Tests.Fiches.Essais;
using static ExpressionBesoin.Domain.Tests.Fiches.EssaisIncident;

namespace ExpressionBesoin.Domain.Tests.Fiches;

/// <summary>Lot U2 : checklist des faits d'un incident en données (DEB-Q282, DEB-Q286), lecture et contrôle.</summary>
public sealed class ChecklistIncidentTests
{
    private const string FaitImpact = """{ "code": "impact", "libelle": "Personnes touchées", "question": "Qui est touché ?", "valeurs": ["personne", "service", "tous"] }""";

    private const string FaitBloque = """{ "code": "bloque", "libelle": "Travail bloqué", "question": "Êtes-vous bloqué ?", "valeurs": ["oui", "non"] }""";

    private const string FaitContournement = """{ "code": "contournement", "libelle": "Autre moyen", "question": "Avez-vous un autre moyen ?", "valeurs": ["oui", "non"] }""";

    private const string FaitSecurite = """{ "code": "securite", "libelle": "Sécurité", "question": "Soupçonnez-vous une attaque ?", "valeurs": ["oui", "non"] }""";

    private static string Checklist(params string[] faits) => "{ \"faits\": [ " + string.Join(", ", faits) + " ] }";

    private static string MessageAttendu(string detail) => "Checklist des faits d'un incident invalide : " + detail + ".";

    private static void Refusee(string json, string detail)
    {
        var resultat = ChecklistIncident.Lire(json);

        Assert.Equal("checklist.invalide", CodeRefus(resultat));
        Assert.Equal(MessageAttendu(detail), MessageRefus(resultat));
    }

    // --- Checklist du chantier U ---

    [Theory]
    [InlineData(Fait.Impact, "Personnes touchées", "Qui est touché par l'incident : vous seul, votre service, ou plusieurs services ?")]
    [InlineData(Fait.Bloque, "Travail bloqué", "L'incident vous empêche-t-il, vous ou vos collègues, de faire votre travail ?")]
    [InlineData(Fait.Contournement, "Solution de remplacement", "Avez-vous un autre moyen de faire ce travail en attendant la réparation ?")]
    [InlineData(Fait.Securite, "Sécurité", "Soupçonnez-vous une attaque, un piratage, une fraude ou un virus ?")]
    public void Checklist_U_libelle_et_question_de_chaque_fait(Fait fait, string libelle, string question)
    {
        Assert.Equal(libelle, ChecklistU.Libelle(fait));
        Assert.Equal(question, ChecklistU.QuestionType(fait));
    }

    [Fact]
    public void Ordre_codes_et_valeurs_libres_casse_ignoree()
    {
        var json = Checklist(
            FaitSecurite,
            """{ "code": "CONTOURNEMENT", "libelle": "Autre moyen", "question": "Avez-vous un autre moyen ?", "valeurs": ["NON", "Oui"], "aide": "ignorée" }""",
            FaitBloque,
            FaitImpact);

        var checklist = Valeur(ChecklistIncident.Lire(json));

        Assert.Equal("Autre moyen", checklist.Libelle(Fait.Contournement));
        Assert.Equal("Soupçonnez-vous une attaque ?", checklist.QuestionType(Fait.Securite));
    }

    // --- Refus ---

    [Fact]
    public void Texte_qui_n_est_pas_du_JSON_refuse()
    {
        var resultat = ChecklistIncident.Lire("faits : impact");

        Assert.Equal("checklist.jsonInvalide", CodeRefus(resultat));
        Assert.StartsWith("La checklist des faits n'est pas un JSON valide : ", MessageRefus(resultat), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("""{ "description": "sans faits" }""")]
    [InlineData("""{ "faits": { "impact": [] } }""")]
    public void Racine_ou_faits_mal_formes_refuses(string json)
    {
        Refusee(json, "la racine doit être un objet dont « faits » est un tableau");
    }

    [Fact]
    public void Fait_qui_n_est_pas_un_objet_refuse()
    {
        Refusee(Checklist(FaitImpact, "\"bloque\""), "fait n° 2 : un fait doit être un objet");
    }

    [Theory]
    [InlineData("""{ "libelle": "Urgence", "question": "Est-ce urgent ?", "valeurs": [] }""")]
    [InlineData("""{ "code": "urgence", "libelle": "Urgence", "question": "Est-ce urgent ?", "valeurs": [] }""")]
    public void Code_absent_ou_inconnu_refuse(string fait)
    {
        Refusee(Checklist(FaitImpact, fait), "fait n° 2 : code absent ou inconnu (impact, bloque, contournement, securite)");
    }

    [Fact]
    public void Fait_en_double_refuse()
    {
        Refusee(Checklist(FaitImpact, FaitBloque, FaitImpact), "fait n° 3 : fait « impact » en double");
    }

    [Theory]
    [InlineData("""{ "code": "bloque", "question": "Êtes-vous bloqué ?", "valeurs": ["oui", "non"] }""")]
    [InlineData("""{ "code": "bloque", "libelle": "  ", "question": "Êtes-vous bloqué ?", "valeurs": ["oui", "non"] }""")]
    public void Libelle_absent_ou_vide_refuse(string fait)
    {
        Refusee(Checklist(fait), "fait n° 1 : « bloque » : libellé absent ou vide");
    }

    [Fact]
    public void Libelle_d_une_rubrique_refuse()
    {
        Refusee(
            Checklist("""{ "code": "impact", "libelle": "Utilisateurs ou services concernés", "question": "Qui est touché ?", "valeurs": ["personne", "service", "tous"] }"""),
            "fait n° 1 : « impact » : libellé « Utilisateurs ou services concernés » déjà porté par une rubrique");
    }

    [Theory]
    [InlineData("""{ "code": "securite", "libelle": "Sécurité", "valeurs": ["oui", "non"] }""")]
    [InlineData("""{ "code": "securite", "libelle": "Sécurité", "question": "Soupçonnez-vous une attaque", "valeurs": ["oui", "non"] }""")]
    [InlineData("""{ "code": "securite", "libelle": "Sécurité", "question": "Je demande. Soupçonnez-vous une attaque ?", "valeurs": ["oui", "non"] }""")]
    public void Question_type_absente_ou_invalide_refusee(string fait)
    {
        Refusee(Checklist(fait), "fait n° 1 : « securite » : question type absente ou invalide (une seule phrase terminée par « ? », 200 caractères au plus)");
    }

    [Fact]
    public void Question_type_d_une_rubrique_refusee()
    {
        Refusee(
            Checklist("""{ "code": "impact", "libelle": "Personnes touchées", "question": "Qui est concerné : vous seul, votre bureau, d'autres services ?", "valeurs": ["personne", "service", "tous"] }"""),
            "fait n° 1 : « impact » : question type confondue avec celle d'une rubrique");
    }

    [Theory]
    [InlineData("""{ "code": "bloque", "libelle": "Travail bloqué", "question": "Êtes-vous bloqué ?" }""")]
    [InlineData("""{ "code": "bloque", "libelle": "Travail bloqué", "question": "Êtes-vous bloqué ?", "valeurs": "oui, non" }""")]
    public void Valeurs_absentes_ou_hors_tableau_refusees(string fait)
    {
        Refusee(Checklist(fait), "fait n° 1 : « bloque » : « valeurs » doit être un tableau (oui, non)");
    }

    [Theory]
    [InlineData("""["oui", "peut-être"]""", "valeur inconnue « peut-être » (attendues : oui, non)")]
    [InlineData("""["oui", 1]""", "valeur inconnue « 1 » (attendues : oui, non)")]
    [InlineData("""["oui", "OUI", "non"]""", "valeur « OUI » en double")]
    [InlineData("""["oui"]""", "valeurs manquantes (attendues : oui, non)")]
    [InlineData("""[]""", "valeurs manquantes (attendues : oui, non)")]
    public void Valeurs_differentes_de_celles_du_code_refusees(string valeurs, string detail)
    {
        var fait = """{ "code": "bloque", "libelle": "Travail bloqué", "question": "Êtes-vous bloqué ?", "valeurs": """ + valeurs + " }";

        Refusee(Checklist(fait), "fait n° 1 : « bloque » : " + detail);
    }

    [Fact]
    public void Faits_absents_refuses()
    {
        Refusee(Checklist(FaitBloque, FaitSecurite), "faits absents : impact, contournement");
        Refusee(Checklist(), "faits absents : impact, bloque, contournement, securite");
    }
}
