import { describe, expect, it } from "vitest";
import referenceConsultation from "./contrats/consultation-reference.json?raw";
import referenceTour from "./contrats/tour-reference.json?raw";
import { lireConsultation, lireTour } from "../src/core/contrats.ts";
import { CIBLE_MESSAGE } from "../src/features/dialogue/dictee.ts";
import { ETAT_INITIAL, focusApres, reduire, type EtatDialogue, type Evenement } from "../src/features/dialogue/etat.ts";

// E4 : focus de la zone de message après un tour (DEB-Q155) ; alerte d'erreur fermée par l'agent (DEB-Q156).

const erreur = { code: "message.vide", message: "Le message de l'agent est vide." };
const depassee: Evenement = { type: "depassee", consultation: lireConsultation(JSON.parse(referenceConsultation)), erreur };
const tour: Evenement = { type: "tour", envoye: "m", tour: lireTour(JSON.parse(referenceTour)) };

describe("focusApres (DEB-Q155)", () => {
  it.each([
    ["tour réussi", tour, true, CIBLE_MESSAGE],
    ["tour refusé (message vide, panne)", { type: "refus", erreur } as const, true, CIBLE_MESSAGE],
    ["tour sur une fiche changée ailleurs (lot CE2)", depassee, true, CIBLE_MESSAGE],
    ["autre action sur une fiche changée ailleurs", depassee, false, null],
    ["refus d'une autre action (décision sans commentaire)", { type: "refus", erreur } as const, false, null],
    ["fiche (accepter, enregistrer)", { type: "fiche", fiche: lireTour(JSON.parse(referenceTour)).fiche } as const, false, null],
    ["saisie", { type: "message", texte: "a" } as const, false, null],
  ])("%s → %s", (_cas, evenement, envoiMessage, attendu) => {
    expect(focusApres(evenement, envoiMessage)).toBe(attendu);
  });
});

describe("fermerErreur (DEB-Q156)", () => {
  it("l'alerte disparaît, rien d'autre ne change", () => {
    const avant: EtatDialogue = { ...ETAT_INITIAL, message: "m", brouillons: { resume: "R" }, confirme: true, erreur };
    expect(reduire(avant, { type: "fermerErreur" })).toEqual({ ...avant, erreur: null });
  });

  it("sans alerte : état inchangé", () => {
    const avant: EtatDialogue = { ...ETAT_INITIAL, message: "m" };
    expect(reduire(avant, { type: "fermerErreur" })).toEqual(avant);
  });
});
