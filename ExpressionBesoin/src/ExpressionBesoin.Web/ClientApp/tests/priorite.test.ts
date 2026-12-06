import { describe, expect, it } from "vitest";
import reference from "./contrats/fiche-reference.json?raw";
import referenceIncident from "./contrats/fiche-incident-reference.json?raw";
import referenceClassee from "./contrats/fiche-classee-reference.json?raw";
import referenceConsultation from "./contrats/consultation-reference.json?raw";
import referenceTour from "./contrats/tour-reference.json?raw";
import { lireConsultation, lireFiche, lireTour, type FaitsVue, type FicheVue, type Priorite } from "../src/core/contrats.ts";
import { badgePriorite, badgePrioriteAffiche, PRIORITE_AFFICHEE } from "../src/features/dialogue/vue.ts";

// Badge « Priorité » de la page Dialogue (lot U4, DEB-Q283) : priorité reçue du serveur, jamais recalculée par le front
// (DEB-Q50) ; aucun badge pour une demande. Attendus écrits d'après la décision (P1 à P4, « à qualifier »), pas d'après
// la sortie du code. Couleurs : seulement celles des badges mesurés par contrastes.test.ts (« badge text-bg-… ≥ 4,5:1 »).

const COULEURS_MESUREES = ["secondary", "info", "success", "warning", "danger", "light"];
const tousInconnus: FaitsVue = { impact: null, bloque: null, contournement: null, securite: null };
const incident = (priorite: Priorite, faits: FaitsVue = tousInconnus): FicheVue => ({ ...lireFiche(JSON.parse(referenceIncident)), qualification: { priorite, faits } });

describe("badgePriorite (DEB-Q283)", () => {
  it.each([
    ["P1", "Priorité P1", "danger"],
    ["P2", "Priorité P2", "warning"],
    ["P3", "Priorité P3", "info"],
    ["P4", "Priorité P4", "secondary"],
    ["aQualifier", "Priorité à qualifier", "light"],
  ] as const)("%s → « %s », %s", (priorite, texte, couleur) => {
    expect(badgePriorite(incident(priorite))).toEqual({ texte, couleur });
  });

  it("fiche d'incident de référence (P2) : badge P2", () => {
    expect(badgePriorite(lireFiche(JSON.parse(referenceIncident)))).toEqual({ texte: "Priorité P2", couleur: "warning" });
  });

  it("demande (fiche, fiche classée, consultation, tour de référence) : aucun badge", () => {
    expect(badgePriorite(lireFiche(JSON.parse(reference)))).toBeNull();
    expect(badgePriorite(lireFiche(JSON.parse(referenceClassee)))).toBeNull();
    expect(badgePriorite(lireConsultation(JSON.parse(referenceConsultation)).fiche)).toBeNull();
    expect(badgePriorite(lireTour(JSON.parse(referenceTour)).fiche)).toBeNull();
  });

  it("priorité du serveur affichée telle quelle, quels que soient les faits (aucun calcul dans le front)", () => {
    const faitsDUnP1: FaitsVue = { impact: "tous", bloque: "oui", contournement: "non", securite: "oui" };
    expect(badgePriorite(incident("P4", faitsDUnP1))?.texte).toBe("Priorité P4");
    expect(badgePriorite(incident("aQualifier", faitsDUnP1))?.texte).toBe("Priorité à qualifier");
    expect(badgePriorite(incident("P1", tousInconnus))?.texte).toBe("Priorité P1");
  });

  it("cinq badges distincts, couleurs toutes mesurées par contrastes.test.ts", () => {
    const badges = (["P1", "P2", "P3", "P4", "aQualifier"] as const).map((p) => badgePriorite(incident(p)));
    expect(new Set(badges.map((b) => b?.couleur)).size).toBe(5);
    expect(new Set(badges.map((b) => b?.texte)).size).toBe(5);
    for (const badge of badges) expect(COULEURS_MESUREES).toContain(badge?.couleur);
  });
});

describe("affichage du badge masqué (lot U4c, DEB-Q298)", () => {
  it("affichage fermé à ce stade du démonstrateur", () => {
    expect(PRIORITE_AFFICHEE).toBe(false);
  });

  it.each(["P1", "P2", "P3", "P4", "aQualifier"] as const)("incident %s : aucun badge montré par défaut", (priorite) => {
    expect(badgePrioriteAffiche(incident(priorite))).toBeNull();
  });

  it("affichage ouvert : le badge de badgePriorite ; demande : aucun, ouvert ou non", () => {
    expect(badgePrioriteAffiche(incident("P3"), true)).toEqual({ texte: "Priorité P3", couleur: "info" });
    expect(badgePrioriteAffiche(lireFiche(JSON.parse(reference)), true)).toBeNull();
    expect(badgePrioriteAffiche(lireFiche(JSON.parse(reference)), false)).toBeNull();
  });
});
