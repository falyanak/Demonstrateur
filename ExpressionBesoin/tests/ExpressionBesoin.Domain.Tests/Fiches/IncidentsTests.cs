using ExpressionBesoin.Domain.Fiches;
using static ExpressionBesoin.Domain.Tests.Fiches.Essais;
using static ExpressionBesoin.Domain.Tests.Fiches.EssaisIncident;
using static ExpressionBesoin.Domain.Tests.Fiches.EssaisTriage;

namespace ExpressionBesoin.Domain.Tests.Fiches;

/// <summary>
/// Lot U2 : incident reconnu au classement (DEB-Q280), prochain fait (DEB-Q285, DEB-Q289), question et relance avant les
/// rubriques (DEB-Q290, DEB-Q293), fusion des relevés (DEB-Q291), catégorie changée (DEB-Q292). Tables du prochain fait
/// calculées par la réplique Python indépendante (<c>verification\replique_u2.py</c>).
/// </summary>
public sealed class IncidentsTests
{
    private static char CodeFait(Fait? fait) => fait is { } f ? "IBCS"[(int)f] : '-';

    // --- Prochain fait : 16 ensembles de faits demandés × 108 combinaisons ---

    [Theory]
    [InlineData(0, "IIIIIIIIIIIIIIIIIIIIIIIIIIIB-BB-BB-BC-CS-----S--S--S--B-BB-BB-BC-CS-----S--S--S--B-BB-BB-BC-CS-----S--S--S--")]
    [InlineData(1, "B-BB-BB-BC-CS-----S--S--S--B-BB-BB-BC-CS-----S--S--S--B-BB-BB-BC-CS-----S--S--S--B-BB-BB-BC-CS-----S--S--S--")]
    [InlineData(2, "IIIIIIIIIIIIIIIIIIIIIIIIIIIS--S--S--C-CS-----S--S--S--S--S--S--C-CS-----S--S--S--S--S--S--C-CS-----S--S--S--")]
    [InlineData(3, "S--S--S--C-CS-----S--S--S--S--S--S--C-CS-----S--S--S--S--S--S--C-CS-----S--S--S--S--S--S--C-CS-----S--S--S--")]
    [InlineData(4, "IIIIIIIIIIIIIIIIIIIIIIIIIIIB-BB-BB-BS--S-----S--S--S--B-BB-BB-BS--S-----S--S--S--B-BB-BB-BS--S-----S--S--S--")]
    [InlineData(5, "B-BB-BB-BS--S-----S--S--S--B-BB-BB-BS--S-----S--S--S--B-BB-BB-BS--S-----S--S--S--B-BB-BB-BS--S-----S--S--S--")]
    [InlineData(6, "IIIIIIIIIIIIIIIIIIIIIIIIIIIS--S--S--S--S-----S--S--S--S--S--S--S--S-----S--S--S--S--S--S--S--S-----S--S--S--")]
    [InlineData(7, "S--S--S--S--S-----S--S--S--S--S--S--S--S-----S--S--S--S--S--S--S--S-----S--S--S--S--S--S--S--S-----S--S--S--")]
    [InlineData(8, "IIIIIIIIIIIIIIIIIIIIIIIIIIIB-BB-BB-BC-C---------------B-BB-BB-BC-C---------------B-BB-BB-BC-C---------------")]
    [InlineData(9, "B-BB-BB-BC-C---------------B-BB-BB-BC-C---------------B-BB-BB-BC-C---------------B-BB-BB-BC-C---------------")]
    [InlineData(10, "IIIIIIIIIIIIIIIIIIIIIIIIIII---------C-C------------------------C-C------------------------C-C---------------")]
    [InlineData(11, "---------C-C------------------------C-C------------------------C-C------------------------C-C---------------")]
    [InlineData(12, "IIIIIIIIIIIIIIIIIIIIIIIIIIIB-BB-BB-B------------------B-BB-BB-B------------------B-BB-BB-B------------------")]
    [InlineData(13, "B-BB-BB-B------------------B-BB-BB-B------------------B-BB-BB-B------------------B-BB-BB-B------------------")]
    [InlineData(14, "IIIIIIIIIIIIIIIIIIIIIIIIIII---------------------------------------------------------------------------------")]
    [InlineData(15, "------------------------------------------------------------------------------------------------------------")]
    public void Prochain_fait_des_108_combinaisons(int demandes, string attendus)
    {
        var obtenus = string.Concat(Combinaisons().Select(faits => CodeFait(Incidents.ProchainFait(new Qualification(faits, (FaitsDemandes)demandes)))));

        Assert.Equal(attendus, obtenus);
    }

    [Fact]
    public void Ordre_des_faits_celui_de_l_enumeration()
    {
        Assert.Equal(new[] { Fait.Impact, Fait.Bloque, Fait.Contournement, Fait.Securite }, Incidents.OrdreFaits.ToArray());
        Assert.Equal(Enum.GetValues<Fait>(), Incidents.OrdreFaits.ToArray());
    }

    [Fact]
    public void Aucun_fait_pour_une_demande()
    {
        Assert.Null(Incidents.ProchainFait(null));
    }

    [Fact]
    public void Fait_inconnu_leve()
    {
        Assert.Equal("fait", Assert.Throws<ArgumentOutOfRangeException>(() => Incidents.EstNecessaire(Faits.Aucun, (Fait)9)).ParamName);
        Assert.Equal("fait", Assert.Throws<ArgumentOutOfRangeException>(() => Faits.Aucun.EstConnu((Fait)9)).ParamName);
    }

    // --- Qualification initiale (DEB-Q280) ---

    [Theory]
    [InlineData(Nature.Incident, Perimetre.Oui, true)]
    [InlineData(Nature.Incident, Perimetre.Incertain, true)]
    [InlineData(Nature.Incident, Perimetre.Non, false)]
    [InlineData(Nature.Demande, Perimetre.Oui, false)]
    [InlineData(Nature.Demande, Perimetre.Incertain, false)]
    [InlineData(Nature.Demande, Perimetre.Non, false)]
    public void Seul_un_incident_dans_le_perimetre_est_qualifie(Nature nature, Perimetre perimetre, bool qualifie)
    {
        var qualification = Incidents.QualificationInitiale(new ClassementDemande(perimetre, Categorie.AssistancePoste) { Nature = nature });

        if (qualifie)
        {
            Assert.Same(Qualification.Vide, qualification);
        }
        else
        {
            Assert.Null(qualification);
        }
    }

    [Fact]
    public void Nature_de_la_fiche_tiree_de_sa_qualification()
    {
        Assert.Equal(Nature.Demande, Brouillon().Nature);
        Assert.Equal(Nature.Incident, Incident(Faits.Aucun).Nature);
        Assert.Null(Brouillon().Qualification);
    }

    // --- Question d'un fait ---

    [Fact]
    public void Question_type_de_la_checklist_sans_candidate()
    {
        Assert.Equal(
            "Personnes touchées : Qui est touché par l'incident : vous seul, votre service, ou plusieurs services ?",
            Incidents.Question(Fait.Impact, ChecklistU, null));
    }

    [Fact]
    public void Candidate_valide_posee_sans_ses_blancs()
    {
        Assert.Equal(
            "Travail bloqué : Pouvez-vous encore saisir vos dossiers ?",
            Incidents.Question(Fait.Bloque, ChecklistU, "  Pouvez-vous encore saisir vos dossiers ?  "));
    }

    [Theory]
    [InlineData("")]
    [InlineData("Je note. Avez-vous un autre moyen ?")]
    [InlineData("Avez-vous un autre moyen")]
    public void Candidate_invalide_remplacee_par_la_question_type(string candidate)
    {
        Assert.Equal(
            "Solution de remplacement : Avez-vous un autre moyen de faire ce travail en attendant la réparation ?",
            Incidents.Question(Fait.Contournement, ChecklistU, candidate));
    }

    [Fact]
    public void Question_d_un_fait_jamais_prise_pour_une_rubrique()
    {
        foreach (var fait in Incidents.OrdreFaits)
        {
            Assert.Null(Dialogue.RubriqueQuestionnee("Bien noté." + Dialogue.Separateur + Incidents.Question(fait, ChecklistU, null)));
        }
    }

    // --- Relance (DEB-Q289, DEB-Q290, DEB-Q293) ---

    [Fact]
    public void Incident_le_fait_passe_avant_les_rubriques_et_est_note_demande()
    {
        var fiche = Incident(new Faits(Impact.Service, null, null, null));

        var (relance, apres) = Incidents.Relancer(fiche, ListeImmuable<QuestionCandidate>.Vide, GrilleT1, ChecklistU, null);

        Assert.Equal("Travail bloqué : L'incident vous empêche-t-il, vous ou vos collègues, de faire votre travail ?", relance);
        Assert.Equal(new Qualification(new Faits(Impact.Service, null, null, null), FaitsDemandes.Bloque), apres.Qualification);
        Assert.Equal(fiche.Champs, apres.Champs);
    }

    [Fact]
    public void Incident_sans_fait_a_demander_relance_des_rubriques_fiche_inchangee()
    {
        var fiche = Incident(new Faits(Impact.Tous, null, null, true));

        var (relance, apres) = Incidents.Relancer(fiche, ListeImmuable<QuestionCandidate>.Vide, GrilleT1, ChecklistU, "Question ignorée ?");

        Assert.Equal(Dialogue.Relance(fiche, ListeImmuable<QuestionCandidate>.Vide, GrilleT1), relance);
        Assert.Same(fiche, apres);
    }

    [Fact]
    public void Demande_relance_des_rubriques_fiche_inchangee()
    {
        var fiche = Brouillon();

        var (relance, apres) = Incidents.Relancer(fiche, ListeImmuable<QuestionCandidate>.Vide, GrilleT1, ChecklistU, null);

        Assert.Equal("Application ou service concerné : Quelle application ou quel équipement est concerné ?", relance);
        Assert.Same(fiche, apres);
    }

    [Fact]
    public void Parcours_l_agent_ignore_un_fait_demande_une_fois_puis_a_qualifier()
    {
        // Comme U-I18 et U-I19 (DEB-Q289) : chaque fait n'est demandé qu'une fois ; sans réponse, « à qualifier ».
        var fiche = Incidents.AvecReleves(Incident(Faits.Aucun), new Faits(Impact.Personne, null, null, null));
        var questions = new List<string>();
        for (var tour = 0; tour < 6; tour++)
        {
            var (relance, apres) = Incidents.Relancer(fiche, ListeImmuable<QuestionCandidate>.Vide, GrilleT1, ChecklistU, null);
            if (ReferenceEquals(apres, fiche))
            {
                break;
            }

            questions.Add(relance[..relance.IndexOf(Dialogue.SeparateurLibelle, StringComparison.Ordinal)]);
            fiche = Incidents.AvecReleves(apres, tour == 0 ? new Faits(null, true, null, null) : Faits.Aucun);
        }

        Assert.Equal(new[] { "Travail bloqué", "Solution de remplacement", "Sécurité" }, questions.ToArray());
        Assert.Equal(Priorite.AQualifier, Priorites.De(fiche));
        Assert.Null(Incidents.ProchainFait(fiche.Qualification));
    }

    // --- Fusion des relevés (DEB-Q291) et catégorie changée (DEB-Q292) ---

    [Fact]
    public void Releves_fusionnes_sur_un_incident_ignores_sur_une_demande()
    {
        var demande = Brouillon();
        Assert.Same(demande, Incidents.AvecReleves(demande, new Faits(Impact.Tous, true, false, false)));

        var incident = Incidents.AvecReleves(Incident(new Faits(Impact.Personne, null, null, null), FaitsDemandes.Impact), new Faits(Impact.Tous, true, null, null));
        Assert.Equal(new Qualification(new Faits(Impact.Tous, true, null, null), FaitsDemandes.Impact), incident.Qualification);
    }

    [Fact]
    public void Changer_de_categorie_garde_la_qualification()
    {
        var fiche = Classee(Categorie.AssistancePoste, false) with { Qualification = new Qualification(new Faits(Impact.Service, true, null, null), FaitsDemandes.Bloque) };

        var changee = Valeur(Fiche.ChangerCategorie(fiche, Categorie.ReseauTelephonie));

        Assert.Equal(new Classement(Categorie.ReseauTelephonie, true), changee.Classement);
        Assert.Same(fiche.Qualification, changee.Qualification);
        Assert.Equal(Nature.Incident, changee.Nature);
    }
}
