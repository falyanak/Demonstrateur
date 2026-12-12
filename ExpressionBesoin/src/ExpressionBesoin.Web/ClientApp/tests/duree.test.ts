import { describe, expect, it } from "vitest";
import referenceConsultation from "./contrats/consultation-reference.json?raw";
import referenceTour from "./contrats/tour-reference.json?raw";
import { ContratInvalide, lireConsultation, lireTour } from "../src/core/contrats.ts";
import { noteDuree } from "../src/features/dialogue/vue.ts";

// Lot Z1 (DEB-Q316 à DEB-Q318) : durée d'un tour reçue du serveur (`dureeMs`), mise en forme dans la bulle de
// l'assistant. Attendus calculés par une réplique Python indépendante (hors dépôt, replique_z1.py : dixièmes par
// divmod entier, moitié vers le haut), jamais recopiés de la sortie du code.

describe("noteDuree (DEB-Q318)", () => {
  it.each([
    [0, "Réponse en 0,0 s"],
    [49, "Réponse en 0,0 s"],
    [50, "Réponse en 0,1 s"],
    [149, "Réponse en 0,1 s"],
    [150, "Réponse en 0,2 s"],
    [999, "Réponse en 1,0 s"],
    [1000, "Réponse en 1,0 s"],
    [2500, "Réponse en 2,5 s"],
    [4149, "Réponse en 4,1 s"],
    [4150, "Réponse en 4,2 s"],
    [4167, "Réponse en 4,2 s"],
    [4249, "Réponse en 4,2 s"],
    [4250, "Réponse en 4,3 s"],
    [9949, "Réponse en 9,9 s"],
    [9950, "Réponse en 10,0 s"],
    [59999, "Réponse en 60,0 s"],
    [125049, "Réponse en 125,0 s"],
  ])("%i ms → %s", (dureeMs, attendu) => {
    expect(noteDuree(dureeMs)).toBe(attendu);
  });

  it("sans durée (agent, réponse orpheline, écart négatif) : aucune note", () => {
    expect(noteDuree(null)).toBeNull();
  });
});

describe("dureeMs au contrat (DEB-Q317)", () => {
  it("références partagées avec xUnit : agent sans durée, réponse à 1 s ; tour à 4167 ms, « 4,2 s »", () => {
    expect(lireConsultation(JSON.parse(referenceConsultation)).historique.map((echange) => echange.dureeMs)).toEqual([null, 1000]);
    const tour = lireTour(JSON.parse(referenceTour));
    expect(tour.dureeMs).toBe(4167);
    expect(noteDuree(tour.dureeMs)).toBe("Réponse en 4,2 s");
  });

  it("dureeMs en dernier des échanges et du tour, comme le sérialise le serveur", () => {
    expect(Object.keys(JSON.parse(referenceTour) as object).at(-1)).toBe("dureeMs");
    const historique = (JSON.parse(referenceConsultation) as { historique: object[] }).historique;
    expect(historique.map((echange) => Object.keys(echange).at(-1))).toEqual(["dureeMs", "dureeMs"]);
  });

  it.each([null, 0, 125049])("dureeMs %s accepté", (dureeMs) => {
    expect(lireTour({ ...JSON.parse(referenceTour), dureeMs }).dureeMs).toBe(dureeMs);
    const brut = JSON.parse(referenceConsultation) as { historique: object[] };
    const echange = { ...brut.historique[1], dureeMs };
    expect(lireConsultation({ ...brut, historique: [echange] }).historique[0]?.dureeMs).toBe(dureeMs);
  });

  const echangeIA = { auteur: "IA", texte: "t", le: "l" };
  it.each([
    [() => lireTour({ ...JSON.parse(referenceTour), dureeMs: undefined }), "tour.dureeMs devait être un entier"],
    [() => lireTour({ ...JSON.parse(referenceTour), dureeMs: "4167" }), "tour.dureeMs devait être un entier"],
    [() => lireTour({ ...JSON.parse(referenceTour), dureeMs: 4.5 }), "tour.dureeMs devait être un entier"],
    [() => lireTour({ ...JSON.parse(referenceTour), dureeMs: -1 }), "tour.dureeMs devait être un entier positif ou nul"],
    [() => lireConsultation({ ...JSON.parse(referenceConsultation), historique: [echangeIA] }), "consultation.historique[0].dureeMs devait être un entier"],
    [() => lireConsultation({ ...JSON.parse(referenceConsultation), historique: [{ ...echangeIA, dureeMs: true }] }), "consultation.historique[0].dureeMs devait être un entier"],
    [() => lireConsultation({ ...JSON.parse(referenceConsultation), historique: [{ ...echangeIA, dureeMs: -10 }] }), "consultation.historique[0].dureeMs devait être un entier positif ou nul"],
  ])("refus %#", (lire, message) => {
    expect(lire).toThrow(ContratInvalide);
    expect(lire).toThrow(message);
  });
});
