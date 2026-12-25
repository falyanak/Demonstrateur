import { describe, expect, it } from "vitest";
import referenceConsultation from "./contrats/consultation-reference.json?raw";
import { lireConsultation, type ConsultationVue, type DroitsVue, type Statut } from "../src/core/contrats.ts";
import { CIBLE_MESSAGE } from "../src/features/dialogue/dictee.ts";
import { documentsOfferts, limitesAcharger, peutJoindre } from "../src/features/dialogue/documents.ts";
import { estDepassee, ETAT_INITIAL, peutModifier, reduire, type EtatDialogue } from "../src/features/dialogue/etat.ts";
import { actions, bandeauLectureSeule, boutonDictee, choixCategorie, peutEnregistrer, peutEnvoyerMessage } from "../src/features/dialogue/vue.ts";

// Fiche d'une autre personne (lot AC2, DEB-Q435) : le droit vient du serveur, la page n'offre plus que la lecture.

const AUTRE: DroitsVue = { modifier: false, creePar: "ESSAI\\camille" };
const MOI: DroitsVue = { modifier: true, creePar: "ESSAI\\moi" };
const reference = lireConsultation(JSON.parse(referenceConsultation));
const consultation = (droits: DroitsVue, statut: Statut = "Brouillon"): ConsultationVue => ({
  ...reference,
  historique: [],
  fiche: { ...reference.fiche, statut, modifiable: statut === "Brouillon", complete: true },
  droits,
});
const ouvrir = (droits: DroitsVue, statut?: Statut): EtatDialogue => ({
  ...reduire(ETAT_INITIAL, { type: "consultation", consultation: consultation(droits, statut) }),
  confirme: true,
  message: "Bonjour",
  brouillons: { resume: "R" },
  categories: [{ code: "materiel", libelle: "Matériel" }],
});

describe("lecture seule (lot AC2)", () => {
  it.each(["Brouillon", "Soumise", "ACompleter", "Validee", "Refusee"] as const)("fiche d'une autre personne, %s : seul le document validé reste offert", (statut) => {
    expect(actions(ouvrir(AUTRE, statut))).toEqual({ dialoguer: false, editer: false, soumettre: false, decider: false, reprendre: false, telecharger: statut === "Validee" });
  });

  it.each([[AUTRE, false], [MOI, true]] as const)("droits %o : commandes d'un brouillon %s", (droits, ouvert) => {
    const etat = ouvrir(droits);
    expect([
      peutModifier(etat),
      actions(etat).soumettre,
      peutEnvoyerMessage(etat),
      peutEnregistrer(etat, "resume"),
      boutonDictee(etat, CIBLE_MESSAGE).actif,
      choixCategorie(etat) !== null,
      documentsOfferts(etat),
      peutJoindre(etat),
      limitesAcharger(etat),
    ]).toEqual(Array.from({ length: 9 }, () => ouvert));
  });

  it("bandeau : créateur nommé ; aucun pour soi, ni sans fiche", () => {
    expect(bandeauLectureSeule(ouvrir(AUTRE))).toBe("Lecture seule : fiche créée par ESSAI\\camille. Seul son créateur peut la modifier.");
    expect(bandeauLectureSeule(ouvrir({ modifier: false, creePar: null }))).toBe("Lecture seule : fiche créée par une autre personne. Seul son créateur peut la modifier.");
    expect(bandeauLectureSeule(ouvrir(MOI))).toBeNull();
    expect(bandeauLectureSeule({ ...ETAT_INITIAL, droits: AUTRE })).toBeNull();
    expect(peutModifier(ETAT_INITIAL)).toBe(false);
  });

  it("droits repris à chaque relecture, gardés par une réponse d'action", () => {
    const etat = ouvrir(MOI);
    expect(reduire(etat, { type: "fiche", fiche: consultation(MOI).fiche }).droits).toEqual(MOI);
    expect(reduire(etat, { type: "relue", consultation: consultation(AUTRE) }).droits).toEqual(AUTRE);
    const erreur = { code: "fiche.autreAuteur", message: "m" };
    expect(estDepassee({ type: "refus", erreur })).toBe(true);
    const depassee = reduire(etat, { type: "depassee", consultation: consultation(AUTRE), erreur });
    expect([depassee.droits, depassee.erreur, depassee.message]).toEqual([AUTRE, erreur, "Bonjour"]);
  });
});
