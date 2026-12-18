using System.Collections;
using ExpressionBesoin.Domain.Fiches;

namespace ExpressionBesoin.Domain.Tests.Fiches;

/// <summary>
/// Lot HP2 (chantier HP, DEB-Q342, DEB-Q343, DEB-Q345, DEB-Q350) : note d'un message de l'application, règle du
/// disjoncteur et réponse fixe. Attendus calculés par une réplique Python indépendante (hors dépôt, <c>replique_hp2.py</c> :
/// balayage de l'historique du plus ancien au plus récent, le code lit à rebours).
/// </summary>
public sealed class ToursHorsPerimetreTests
{
    private const string Separateur = Dialogue.Separateur;

    private const string TeteClassementManquant = Triage.ClassementManquant + Separateur;

    /// <summary>Notes décrites du plus ANCIEN au plus récent (« H », « F », « O » séparés par des espaces) ; rendues à rebours.</summary>
    private static NoteTour[] DuPlusRecent(string description) =>
        [.. description
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(note => note switch
            {
                "H" => NoteTour.HorsPerimetre,
                "F" => NoteTour.ReponseFixe,
                _ => NoteTour.Autre,
            })
            .Reverse()];

    /// <summary>Suite de notes qui compte celles qui ont été LUES (le disjoncteur s'arrête dès que la décision est connue).</summary>
    private sealed class NotesComptees(NoteTour[] notes) : IEnumerable<NoteTour>
    {
        public int Lues { get; private set; }

        public IEnumerator<NoteTour> GetEnumerator()
        {
            foreach (var note in notes)
            {
                Lues++;
                yield return note;
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    // --- Note d'un message de l'application ---

    [Theory]
    [InlineData(Dialogue.HorsPerimetre)]
    [InlineData(Dialogue.HorsPerimetre + Separateur + "Adressez-vous aux services généraux.")]
    [InlineData(TeteClassementManquant + Dialogue.HorsPerimetre)]
    [InlineData(TeteClassementManquant + Dialogue.HorsPerimetre + Separateur + "x")]
    public void Noter_hors_perimetre_par_la_marque_en_tete(string message) =>
        Assert.Equal(NoteTour.HorsPerimetre, ToursHorsPerimetre.Noter(message));

    [Theory]
    [InlineData(ToursHorsPerimetre.ReponseFixe)]
    [InlineData(ToursHorsPerimetre.PhraseReponseFixe)]
    [InlineData(ToursHorsPerimetre.PhraseReponseFixe + " suite")]
    public void Noter_reponse_fixe_par_sa_phrase_de_tete(string message) =>
        Assert.Equal(NoteTour.ReponseFixe, ToursHorsPerimetre.Noter(message));

    [Theory]
    [InlineData("")]
    [InlineData("Autre")]
    [InlineData(TeteClassementManquant + "Autre")]
    [InlineData(" " + Dialogue.HorsPerimetre)]
    [InlineData("cette demande ne relève pas du service informatique.")]
    [InlineData("Cette demande ne relève pas du service informatique : adressez-vous")]
    [InlineData(Triage.ClassementManquant + Dialogue.HorsPerimetre)]
    [InlineData(TeteClassementManquant + ToursHorsPerimetre.PhraseReponseFixe)]
    [InlineData(Triage.QuestionPerimetre)]
    public void Noter_autre_sans_marque_exacte_en_tete(string message) =>
        Assert.Equal(NoteTour.Autre, ToursHorsPerimetre.Noter(message));

    [Fact]
    public void Noter_refuse_un_message_nul() =>
        Assert.Throws<ArgumentNullException>(() => ToursHorsPerimetre.Noter(null!));

    // --- Disjoncteur (table de vérité, plan-v4 §7.2) ---

    [Theory]
    [InlineData("", 2, false)]
    [InlineData("O", 2, false)]
    [InlineData("H", 2, false)]
    [InlineData("H H", 2, true)]
    [InlineData("F", 2, false)]
    [InlineData("F H", 2, true)]
    [InlineData("H H F H", 2, true)]
    [InlineData("H O H", 2, false)]
    [InlineData("O H H", 2, true)]
    [InlineData("H H F", 2, false)]
    [InlineData("F O H", 2, false)]
    [InlineData("F F H", 2, true)]
    [InlineData("H H H", 3, true)]
    [InlineData("H H", 3, false)]
    [InlineData("F H", 3, true)]
    [InlineData("O H H H", 3, true)]
    [InlineData("H", 1, true)]
    [InlineData("F", 1, false)]
    [InlineData("O", 1, false)]
    public void Disjoncter_selon_la_fin_de_l_historique(string notes, int seuil, bool attendu) =>
        Assert.Equal(attendu, ToursHorsPerimetre.Disjoncter(DuPlusRecent(notes), seuil));

    [Theory]
    [InlineData("O O O H H", 2, 2)]
    [InlineData("H H H O", 2, 1)]
    [InlineData("O F H", 2, 2)]
    [InlineData("H H H H H", 3, 3)]
    [InlineData("O O H", 2, 2)]
    public void Disjoncter_ne_lit_que_les_notes_necessaires(string notes, int seuil, int lues)
    {
        var comptees = new NotesComptees(DuPlusRecent(notes));

        ToursHorsPerimetre.Disjoncter(comptees, seuil);

        Assert.Equal(lues, comptees.Lues);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Disjoncter_refuse_un_seuil_inferieur_a_un(int seuil) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => ToursHorsPerimetre.Disjoncter(DuPlusRecent("H"), seuil));

    [Fact]
    public void Disjoncter_refuse_des_notes_nulles() =>
        Assert.Throws<ArgumentNullException>(() => ToursHorsPerimetre.Disjoncter(null!, 2));

    // --- Réponse fixe et seuil (DEB-Q345, DEB-Q350) ---

    [Fact]
    public void Seuil_mesure_deux_tours() => Assert.Equal(2, ToursHorsPerimetre.Seuil);

    [Fact]
    public void Reponse_fixe_texte_exact_de_DEB_Q345() =>
        Assert.Equal(
            "Ce message, comme les précédents, ne semble pas concerner le service informatique : il n'a pas été transmis à "
            + "l'assistant. Décrivez le besoin informatique de votre demande (équipement, logiciel, application, compte, réseau "
            + "ou téléphone) ; votre prochain message sera lu par l'assistant.",
            ToursHorsPerimetre.ReponseFixe);

    // --- Marque posée par Dialogue, reconnue ici (aller-retour) ---

    [Theory]
    [InlineData("")]
    [InlineData("Cela ne relève pas du service informatique.")]
    [InlineData(Dialogue.HorsPerimetre + " Adressez-vous ailleurs.")]
    public void Message_marque_par_Dialogue_note_hors_perimetre(string texte) =>
        Assert.Equal(NoteTour.HorsPerimetre, ToursHorsPerimetre.Noter(Dialogue.MarquerHorsPerimetre(texte)));
}
