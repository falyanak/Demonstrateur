import { describe, expect, it } from "vitest";
import reference from "./contrats/fiche-reference.json?raw";
import referenceIncident from "./contrats/fiche-incident-reference.json?raw";
import referenceClassee from "./contrats/fiche-classee-reference.json?raw";
import referenceConsultation from "./contrats/consultation-reference.json?raw";
import referenceTour from "./contrats/tour-reference.json?raw";
import { ContratInvalide, lireConsultation, lireFiche, lireTour } from "../src/core/contrats.ts";

// Qualification d'un incident (lot U3, DEB-Q297) : références partagées avec xUnit (FicheVueTests) ; mêmes octets des deux
// côtés (règles §7). Priorité de la référence recalculée à la main par la matrice (DEB-Q281) : impact « service »,
// travail bloqué sans contournement → urgence haute → P2 ; sécurité inconnue (nulle).

const brut = (texte: string): Record<string, unknown> => JSON.parse(texte) as Record<string, unknown>;
const incident = (qualification: unknown): unknown => ({ ...brut(referenceIncident), qualification });
const faits = { impact: "service", bloque: "oui", contournement: "non", securite: null };

describe("lireFiche : champ qualification (DEB-Q297)", () => {
  it("fiche d'incident de référence : priorité et faits, inconnu nul", () => {
    expect(lireFiche(JSON.parse(referenceIncident)).qualification).toEqual({ priorite: "P2", faits });
  });

  it("fiche, fiche classée, consultation et tour de référence : qualification nulle (demande)", () => {
    expect(lireFiche(JSON.parse(reference)).qualification).toBeNull();
    expect(lireFiche(JSON.parse(referenceClassee)).qualification).toBeNull();
    expect(lireConsultation(JSON.parse(referenceConsultation)).fiche.qualification).toBeNull();
    expect(lireTour(JSON.parse(referenceTour)).fiche.qualification).toBeNull();
  });

  it("qualification juste avant les documents (lot PJ2) ; même fiche que la référence, hormis elle ; octets compacts", () => {
    expect(Object.keys(brut(referenceIncident)).slice(-3)).toEqual(["qualification", "documents", "version"]);
    expect({ ...brut(referenceIncident), qualification: null }).toEqual(brut(reference));
    expect(referenceIncident).not.toMatch(/\n/);
    expect(referenceIncident.charCodeAt(0)).toBe(0x7b);
  });

  it.each(["P1", "P2", "P3", "P4", "aQualifier"])("priorité %s lue telle quelle", (priorite) => {
    expect(lireFiche(incident({ priorite, faits })).qualification?.priorite).toBe(priorite);
  });

  it("tous les faits inconnus, et chaque valeur permise", () => {
    const inconnus = { impact: null, bloque: null, contournement: null, securite: null };
    expect(lireFiche(incident({ priorite: "aQualifier", faits: inconnus })).qualification?.faits).toEqual(inconnus);
    for (const impact of ["personne", "service", "tous"]) {
      expect(lireFiche(incident({ priorite: "P4", faits: { ...faits, impact } })).qualification?.faits.impact).toBe(impact);
    }
    const autres = { impact: "tous", bloque: "non", contournement: "oui", securite: "oui" };
    expect(lireFiche(incident({ priorite: "P1", faits: autres })).qualification?.faits).toEqual(autres);
  });

  it.each<[string, unknown, string]>([
    ["absente", undefined, "fiche.qualification devait être un objet"],
    ["texte", "P1", "fiche.qualification devait être un objet"],
    ["tableau", [], "fiche.qualification devait être un objet"],
    ["priorité inconnue", { priorite: "P5", faits }, "fiche.qualification.priorite devait être l'une de P1, P2, P3, P4, aQualifier"],
    ["priorité absente", { faits }, "fiche.qualification.priorite devait être un texte"],
    ["faits absents", { priorite: "P2" }, "fiche.qualification.faits devait être un objet"],
    ["faits nuls", { priorite: "P2", faits: null }, "fiche.qualification.faits devait être un objet"],
    ["impact inconnu", { priorite: "P2", faits: { ...faits, impact: "equipe" } }, "fiche.qualification.faits.impact devait être l'une de personne, service, tous"],
    ["impact « inconnu » (jamais au contrat)", { priorite: "P2", faits: { ...faits, impact: "inconnu" } }, "fiche.qualification.faits.impact devait être l'une de"],
    ["bloque absent", { priorite: "P2", faits: { ...faits, bloque: undefined } }, "fiche.qualification.faits.bloque devait être un texte"],
    ["contournement booléen", { priorite: "P2", faits: { ...faits, contournement: false } }, "fiche.qualification.faits.contournement devait être un texte"],
    ["sécurité hors énumération", { priorite: "P2", faits: { ...faits, securite: "peut-être" } }, "fiche.qualification.faits.securite devait être l'une de oui, non"],
  ])("refus : %s", (_nom, qualification, message) => {
    const lire = () => lireFiche(incident(qualification));
    expect(lire).toThrow(ContratInvalide);
    expect(lire).toThrow(message);
  });

  it("le chemin suit la fiche imbriquée", () => {
    expect(() => lireTour({ ...brut(referenceTour), fiche: { ...brut(reference), qualification: 1 } })).toThrow("tour.fiche.qualification devait être un objet");
  });
});
