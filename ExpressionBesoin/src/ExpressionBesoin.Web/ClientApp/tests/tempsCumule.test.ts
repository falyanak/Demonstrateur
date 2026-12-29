import { describe, expect, it } from "vitest";
import referenceListe from "./contrats/liste-reference.json?raw";
import { ContratInvalide, lireResumes } from "../src/core/contrats.ts";
import { dureeCumulee, secondesDixiemes } from "../src/core/duree.ts";
import { noteDuree } from "../src/features/dialogue/vue.ts";
import { seuilMs } from "../src/features/liste/grille.ts";

// Lot TC2 (DEB-Q355, DEB-Q356) : temps cumulé des réponses de l'assistant reçu dans la liste (`tempsCumuleMs`, lot
// TC1), mis en forme par le front, filtre « au moins N s ». Attendus calculés par une réplique Python indépendante (hors
// dépôt, `replique_tc2.py` : Decimal en ROUND_HALF_UP, chiffres ASCII), jamais recopiés de la sortie du code.

describe("dureeCumulee (DEB-Q355)", () => {
  it.each([
    [0, "0,0 s"],
    [49, "0,0 s"],
    [50, "0,1 s"],
    [4167, "4,2 s"],
    [5400, "5,4 s"],
    [59949, "59,9 s"],
    [59950, "1 min 00 s"],
    [59999, "1 min 00 s"],
    [60000, "1 min 00 s"],
    [60499, "1 min 00 s"],
    [60500, "1 min 01 s"],
    [125049, "2 min 05 s"],
    [125500, "2 min 06 s"],
    [599499, "9 min 59 s"],
    [599500, "10 min 00 s"],
    [3600000, "60 min 00 s"],
    [3725000, "62 min 05 s"],
  ])("%i ms → « %s »", (dureeMs, attendu) => {
    expect(dureeCumulee(dureeMs)).toBe(attendu);
  });

  it("sous une minute, même texte que la bulle de la page Dialogue (une seule règle, core/duree.ts)", () => {
    for (const dureeMs of [0, 49, 50, 4167, 59949]) {
      expect(dureeCumulee(dureeMs)).toBe(secondesDixiemes(dureeMs));
      expect(noteDuree(dureeMs)).toBe(`Réponse en ${secondesDixiemes(dureeMs)}`);
    }
  });
});

describe("seuilMs (DEB-Q356)", () => {
  it.each<[string, number | null]>([
    ["", null],
    ["  ", null],
    ["0", 0],
    ["12", 12000],
    [" 12 ", 12000],
    ["007", 7000],
    ["1.5", null],
    ["1,5", null],
    ["-3", null],
    ["+3", null],
    ["3 s", null],
    ["1e3", null],
    ["abc", null],
    ["\u0663", null],
  ])("saisie %j → %s", (saisie, attendu) => {
    expect(seuilMs(saisie)).toBe(attendu);
  });
});

describe("tempsCumuleMs au contrat de la liste (DEB-Q355)", () => {
  const brut = (): Record<string, unknown>[] => JSON.parse(referenceListe) as Record<string, unknown>[];

  it("référence partagée avec xUnit : 5400 pour la première ligne, null pour la seconde", () => {
    expect(lireResumes(brut()).map((resume) => resume.tempsCumuleMs)).toEqual([5400, null]);
  });

  it("tempsCumuleMs après creePar, avant modeles (lot HY13), comme le sérialise le serveur", () => {
    const fin = ["creePar", "tempsCumuleMs", "modeles"];
    expect(brut().map((ligne) => Object.keys(ligne).slice(-3))).toEqual([fin, fin]);
  });

  it.each([null, 0, 125049])("tempsCumuleMs %s accepté", (tempsCumuleMs) => {
    expect(lireResumes([{ ...brut()[0], tempsCumuleMs }])[0]?.tempsCumuleMs).toBe(tempsCumuleMs);
  });

  it.each<[string, unknown, string]>([
    ["absent", undefined, "resumes[0].tempsCumuleMs devait être un entier"],
    ["texte", "5400", "resumes[0].tempsCumuleMs devait être un entier"],
    ["décimal", 5400.5, "resumes[0].tempsCumuleMs devait être un entier"],
    ["booléen", true, "resumes[0].tempsCumuleMs devait être un entier"],
    ["négatif", -1, "resumes[0].tempsCumuleMs devait être un entier positif ou nul"],
  ])("refus : %s", (_nom, tempsCumuleMs, message) => {
    const lire = () => lireResumes([{ ...brut()[0], tempsCumuleMs }]);
    expect(lire).toThrow(ContratInvalide);
    expect(lire).toThrow(message);
  });
});
