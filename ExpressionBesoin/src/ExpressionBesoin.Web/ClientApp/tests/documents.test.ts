import { describe, expect, it } from "vitest";
import reference from "./contrats/fiche-reference.json?raw";
import referenceDocuments from "./contrats/fiche-documents-reference.json?raw";
import referenceLimites from "./contrats/limites-documents-reference.json?raw";
import referenceTour from "./contrats/tour-reference.json?raw";
import referenceConsultation from "./contrats/consultation-reference.json?raw";
import { ContratInvalide, lireConsultation, lireFiche, lireLimitesDocuments, lireTour } from "../src/core/contrats.ts";

// Lot PJ2 (plan-v5 §3.2 ; DEB-Q396, DEB-Q399) : documents joints d'une fiche et limites des envois, lus sur les MÊMES
// octets que FicheVueTests (xUnit). Attendus écrits à la main d'après les réglages de DEB-Q378, jamais relus du code.

const brut = (texte: string): Record<string, unknown> => JSON.parse(texte) as Record<string, unknown>;

describe("documents d'une fiche (DEB-Q396)", () => {
  it("fiche sans envoi : documents nuls, partout où la fiche circule", () => {
    expect(lireFiche(JSON.parse(reference)).documents).toBeNull();
    expect(lireTour(JSON.parse(referenceTour)).fiche.documents).toBeNull();
    expect(lireConsultation(JSON.parse(referenceConsultation)).fiche.documents).toBeNull();
  });

  it("fiche ouverte par deux documents : ordre de l'envoi, accents intacts, sans empreinte", () => {
    expect(lireFiche(JSON.parse(referenceDocuments)).documents).toEqual([
      { nom: "compte-rendu réunion.docx", format: "docx", octets: 37008, caracteres: 5822 },
      { nom: "notes.txt", format: "txt", octets: 6205, caracteres: 1203 },
    ]);
  });

  it("documents juste avant la version (lot CE1) ; même fiche que la référence, hormis eux ; octets compacts", () => {
    expect(Object.keys(brut(referenceDocuments)).slice(-2)).toEqual(["documents", "version"]);
    expect({ ...brut(referenceDocuments), documents: null }).toEqual(brut(reference));
    expect(referenceDocuments).not.toMatch(/\n/);
    expect(referenceDocuments.charCodeAt(0)).toBe(0x7b);
  });

  const document = (autres: Record<string, unknown>): unknown => ({
    ...brut(reference),
    documents: [{ nom: "a.txt", format: "txt", octets: 10, caracteres: 9, ...autres }],
  });

  it.each([
    ["champ absent", { ...brut(reference), documents: undefined }, "fiche.documents devait être un tableau"],
    ["objet au lieu d'un tableau", { ...brut(reference), documents: {} }, "fiche.documents devait être un tableau"],
    ["élément nul", { ...brut(reference), documents: [null] }, "fiche.documents[0] devait être un objet"],
    ["format PDF (DEB-Q390)", document({ format: "pdf" }), "fiche.documents[0].format devait être l'une de txt, md, docx"],
    ["nom absent", document({ nom: undefined }), "fiche.documents[0].nom devait être un texte"],
    ["octets nuls", document({ octets: 0 }), "fiche.documents[0].octets devait être un entier strictement positif"],
    ["caractères décimaux", document({ caracteres: 1.5 }), "fiche.documents[0].caracteres devait être un entier"],
  ])("%s → ContratInvalide", (_, valeur, message) => {
    expect(() => lireFiche(valeur)).toThrow(ContratInvalide);
    expect(() => lireFiche(valeur)).toThrow(message);
  });
});

describe("lireLimitesDocuments (DEB-Q399)", () => {
  it("limites-documents-reference.json : réglages de DEB-Q378", () => {
    expect(lireLimitesDocuments(JSON.parse(referenceLimites))).toEqual({
      octetsMaxEnvoi: 1048576,
      caracteresMax: 6000,
      fichiersMax: 3,
      octetsMaxParFormat: { txt: 16384, md: 16384, docx: 131072 },
    });
  });

  it("le fichier est compact, sans BOM ni fin de ligne (octets émis par le serveur)", () => {
    expect(referenceLimites.startsWith('{"octetsMaxEnvoi":')).toBe(true);
    expect(referenceLimites.endsWith("}")).toBe(true);
    expect(referenceLimites).not.toMatch(/\n/);
  });

  const limites = (autres: Record<string, unknown>): unknown => ({ ...brut(referenceLimites), ...autres });

  it.each([
    ["racine nulle", null, "limitesDocuments devait être un objet"],
    ["envoi nul", limites({ octetsMaxEnvoi: 0 }), "limitesDocuments.octetsMaxEnvoi devait être un entier strictement positif"],
    ["caractères en texte", limites({ caracteresMax: "6000" }), "limitesDocuments.caracteresMax devait être un entier"],
    ["fichiers négatifs", limites({ fichiersMax: -1 }), "limitesDocuments.fichiersMax devait être un entier strictement positif"],
    ["plafonds absents", limites({ octetsMaxParFormat: undefined }), "limitesDocuments.octetsMaxParFormat devait être un objet"],
    ["plafond md absent", limites({ octetsMaxParFormat: { txt: 1, docx: 1 } }), "limitesDocuments.octetsMaxParFormat.md devait être un entier"],
    ["plafond docx nul", limites({ octetsMaxParFormat: { txt: 1, md: 1, docx: 0 } }), "limitesDocuments.octetsMaxParFormat.docx devait être un entier strictement positif"],
  ])("%s → ContratInvalide", (_, valeur, message) => {
    expect(() => lireLimitesDocuments(valeur)).toThrow(ContratInvalide);
    expect(() => lireLimitesDocuments(valeur)).toThrow(message);
  });
});
