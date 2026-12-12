import { describe, expect, it } from "vitest";
import reference from "./contrats/fiche-reference.json?raw";
import referenceConsultation from "./contrats/consultation-reference.json?raw";
import referenceTour from "./contrats/tour-reference.json?raw";
import { lireConsultation, lireFiche, lireTour, type FicheVue, type Statut } from "../src/core/contrats.ts";
import { ecranPour, ETAT_INITIAL, reduire, type EtatDialogue, type LigneDialogue } from "../src/features/dialogue/etat.ts";
import { dernierMessageAssistant } from "../src/features/dialogue/vue.ts";

// Maquette « par étapes » (E2) : règle d'écran (DEB-Q144), bascule après un tour (DEB-Q145), choix de l'agent, bandeau.
// Les références portent une fiche ACompleter dont la prochaine rubrique est « difficultes ».

const fiche = (statut: Statut, prochaineRubrique: string | null): FicheVue => ({ ...lireFiche(JSON.parse(reference)), statut, prochaineRubrique });
const consultation = (statut: Statut, prochaineRubrique: string | null) => {
  const lue = lireConsultation(JSON.parse(referenceConsultation));
  return { ...lue, fiche: { ...lue.fiche, statut, prochaineRubrique } };
};
const tour = (statut: Statut, prochaineRubrique: string | null) => {
  const lu = lireTour(JSON.parse(referenceTour));
  return { ...lu, fiche: { ...lu.fiche, statut, prochaineRubrique } };
};
const erreur = { code: "message.vide", message: "Le message de l'agent est vide." };

describe("ecranPour (DEB-Q144)", () => {
  it.each([
    ["Brouillon", "difficultes", "dialogue"],
    ["Brouillon", "resume", "dialogue"],
    ["Brouillon", null, "fiche"],
    ["Soumise", null, "fiche"],
    ["Soumise", "difficultes", "fiche"],
    ["ACompleter", "difficultes", "fiche"],
    ["Validee", null, "fiche"],
    ["Refusee", "difficultes", "fiche"],
  ] as const)("%s, prochaine rubrique %s → %s", (statut, prochaine, attendu) => {
    expect(ecranPour(fiche(statut, prochaine))).toBe(attendu);
  });
});

describe("reduire : écran", () => {
  it("état initial : écran du dialogue", () => {
    expect(ETAT_INITIAL.ecran).toBe("dialogue");
  });

  it.each([
    ["fiche", "Brouillon", "difficultes", "dialogue"],
    ["dialogue", "Brouillon", null, "fiche"],
    ["dialogue", "Soumise", null, "fiche"],
    ["dialogue", "ACompleter", "difficultes", "fiche"],
  ] as const)("consultation (ouverture) depuis %s : %s, prochaine %s → %s", (depart, statut, prochaine, attendu) => {
    const etat = reduire({ ...ETAT_INITIAL, ecran: depart, attente: true }, { type: "consultation", consultation: consultation(statut, prochaine) });
    expect(etat.ecran).toBe(attendu);
  });

  it.each([
    ["dialogue", "Brouillon", "difficultes", "dialogue"],
    ["dialogue", "Brouillon", null, "fiche"],
    ["fiche", "Brouillon", "difficultes", "dialogue"],
  ] as const)("tour depuis %s : %s, prochaine %s → %s (bascule automatique, DEB-Q145)", (depart, statut, prochaine, attendu) => {
    const avant: EtatDialogue = { ...ETAT_INITIAL, fiche: fiche("Brouillon", "difficultes"), ecran: depart, message: "m", attente: true };
    expect(reduire(avant, { type: "tour", envoye: "m", tour: tour(statut, prochaine) }).ecran).toBe(attendu);
  });

  // Jamais après une autre action : rejeter le résumé sur l'écran 2 n'y renvoie pas l'agent à l'écran 1 (DEB-Q144).
  it.each([
    ["fiche (rejet du résumé)", { type: "fiche", fiche: fiche("Brouillon", "resume") } as const],
    ["relue (reprise)", { type: "relue", consultation: consultation("Brouillon", "difficultes") } as const],
    ["nonRelue", { type: "nonRelue", fiche: fiche("Brouillon", "difficultes"), erreur } as const],
    ["refus", { type: "refus", erreur } as const],
    ["brouillon", { type: "brouillon", code: "resume", texte: "R" } as const],
  ])("%s : l'écran 2 reste l'écran 2", (_nom, evenement) => {
    const avant: EtatDialogue = { ...ETAT_INITIAL, fiche: fiche("Brouillon", null), ecran: "fiche", attente: true };
    expect(reduire(avant, evenement).ecran).toBe("fiche");
  });

  it.each([
    ["dialogue", "fiche"],
    ["fiche", "dialogue"],
  ] as const)("choix de l'agent depuis %s → %s ; brouillons, message et confirmation gardés", (depart, cible) => {
    const avant: EtatDialogue = { ...ETAT_INITIAL, fiche: fiche("Brouillon", "difficultes"), ecran: depart, brouillons: { resume: "R" }, message: "m", confirme: true };
    expect(reduire(avant, { type: "ecran", ecran: cible })).toEqual({ ...avant, ecran: cible });
  });
});

describe("dernierMessageAssistant (bandeau, DEB-Q145)", () => {
  const ligne = (auteur: "Agent" | "IA", texte: string): LigneDialogue => ({ auteur, texte, horsPerimetre: false, ecartees: 0, dureeMs: null });

  it.each([
    ["conversation vide", [], null],
    ["agent seul", [ligne("Agent", "a")], null],
    ["IA puis agent", [ligne("IA", "q1"), ligne("Agent", "a")], "q1"],
    ["la dernière de l'IA", [ligne("IA", "q1"), ligne("Agent", "a"), ligne("IA", "q2")], "q2"],
  ] as const)("%s → %s", (_cas, conversation, attendu) => {
    expect(dernierMessageAssistant(conversation)).toBe(attendu);
  });
});
