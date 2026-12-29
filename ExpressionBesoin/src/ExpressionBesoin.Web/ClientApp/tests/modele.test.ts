import { describe, expect, it } from "vitest";
import referenceListe from "./contrats/liste-reference.json?raw";
import { ContratInvalide, lireResumes, type ResumeVue } from "../src/core/contrats.ts";
import { ajuster, appliquer, depuisStockage, GRILLE_INITIALE, indexer, MODELE_ABSENT, optionsModele, reduireGrille, texteModeles, type EtatGrille, type Sens } from "../src/features/liste/grille.ts";

// Lot HY13 (DEB-Q453) : colonne « Modèle » de la liste. Une fiche porte tous les modèles qui lui ont répondu, dans l'ordre de
// leur première réponse ; elle est retenue par le filtre pour chacun d'eux. Attendus écrits à la main d'après cette règle.

const GEMMA = "gemma-4-31b-it";
const GPT = "gpt-oss-120b";
const MINISTRAL = "ministral-3-8b-instruct-2512";

const brut = (): Record<string, unknown>[] => JSON.parse(referenceListe) as Record<string, unknown>[];
const fiche = (modeles: readonly string[]): ResumeVue => ({ ...lireResumes(brut())[1]!, modeles });
// Rangs :      0            1       2                 3      4                 5
const R = [fiche([GPT]), fiche([]), fiche([GEMMA, GPT]), fiche([GEMMA]), fiche([GPT, GEMMA]), fiche([])];
const INDEX = indexer(R);
const filtre = (modele: string): EtatGrille => ({ tri: null, filtres: { ...GRILLE_INITIALE.filtres, modele } });
const tri = (sens: Sens): EtatGrille => ({ ...GRILLE_INITIALE, tri: { colonne: "modele", sens } });

describe("modeles au contrat de la liste", () => {
  it("référence partagée avec xUnit : ordre d'apparition gardé, liste vide pour la seconde", () => {
    expect(lireResumes(brut()).map((resume) => resume.modeles)).toEqual([[GPT, GEMMA], []]);
  });

  it.each<[string, unknown, string]>([
    ["absent", undefined, "resumes[0].modeles devait être un tableau"],
    ["null", null, "resumes[0].modeles devait être un tableau"],
    ["texte", GEMMA, "resumes[0].modeles devait être un tableau"],
    ["élément nul", [GEMMA, null], "resumes[0].modeles[1] devait être un texte non vide"],
    ["élément vide", [""], "resumes[0].modeles[0] devait être un texte non vide"],
  ])("refus : %s", (_nom, modeles, message) => {
    const lire = () => lireResumes([{ ...brut()[0], modeles }]);
    expect(lire).toThrow(ContratInvalide);
    expect(lire).toThrow(message);
  });
});

describe("texte et options", () => {
  it.each<[readonly string[], string | null]>([
    [[], null],
    [[GEMMA], GEMMA],
    [[GPT, GEMMA], `${GPT}, ${GEMMA}`],
  ])("%j → %s", (modeles, attendu) => {
    expect(texteModeles(modeles)).toBe(attendu);
  });

  it("modèles présents sans doublon, ordre alphabétique, puis « Sans modèle »", () => {
    expect(optionsModele(INDEX)).toEqual([
      { valeur: "", libelle: "Tous" },
      { valeur: GEMMA, libelle: GEMMA },
      { valeur: GPT, libelle: GPT },
      { valeur: MODELE_ABSENT, libelle: "Sans modèle" },
    ]);
  });

  it("« Sans modèle » offert seulement si une fiche n'en a aucun", () => {
    expect(optionsModele(indexer([R[4]!])).map((option) => option.valeur)).toEqual(["", GEMMA, GPT]);
    expect(optionsModele(indexer([]))).toEqual([{ valeur: "", libelle: "Tous" }]);
  });
});

describe("filtre et tri", () => {
  it.each<[string, string, number[]]>([
    ["Tous", "", [0, 1, 2, 3, 4, 5]],
    ["gemma, fiches mixtes comprises", GEMMA, [2, 3, 4]],
    ["gpt-oss, fiches mixtes comprises", GPT, [0, 2, 4]],
    ["sans modèle", MODELE_ABSENT, [1, 5]],
    ["nom entier exigé, jamais « contient »", "gemma", []],
  ])("%s", (_nom, modele, attendu) => {
    expect(appliquer(INDEX, filtre(modele))).toEqual(attendu);
  });

  it("combiné par ET avec un autre filtre", () => {
    const resumes = [R[0]!, { ...R[2]!, statut: "Validee" as const }];
    const etat = filtre(GPT);
    expect(appliquer(indexer(resumes), { ...etat, filtres: { ...etat.filtres, statut: "Validee" } })).toEqual([1]);
  });

  it.each<[Sens, number[]]>([
    ["croissant", [3, 2, 0, 4, 1, 5]],
    ["decroissant", [4, 0, 2, 3, 1, 5]],
  ])("tri %s sur les noms à la suite, fiches sans modèle en fin", (sens, attendu) => {
    expect(appliquer(INDEX, tri(sens))).toEqual(attendu);
  });
});

describe("état de la grille", () => {
  it("choix d'un modèle : les autres filtres sont gardés", () => {
    const etat = { ...GRILLE_INITIALE, filtres: { ...GRILLE_INITIALE.filtres, intitule: "x" } };
    expect(reduireGrille(etat, { type: "modele", valeur: GPT })).toEqual({ ...etat, filtres: { ...etat.filtres, modele: GPT } });
  });

  it("rechargement : modèle encore présent gardé (même état), disparu ramené à « Tous » sans toucher à la catégorie", () => {
    const etat = filtre(GPT);
    expect(ajuster(etat, INDEX)).toBe(etat);
    expect(ajuster(filtre(MINISTRAL), INDEX)).toEqual(GRILLE_INITIALE);
    const sansCategorie = { ...etat, filtres: { ...etat.filtres, categorie: "-", modele: MINISTRAL } };
    expect(ajuster(sansCategorie, INDEX).filtres).toEqual({ ...GRILLE_INITIALE.filtres, categorie: "-" });
  });

  it("état stocké avant HY13 (sans modèle) : relu sans erreur sur « Tous », le reste gardé", () => {
    const avantHY13 = { tri: { colonne: "tempsCumule", sens: "croissant" }, filtres: { numero: "1", intitule: "a", demandeur: "b", creePar: "c", seuil: "5", statut: "Validee", categorie: "-" } };
    expect(depuisStockage(JSON.stringify(avantHY13))).toEqual({ tri: avantHY13.tri, filtres: { ...avantHY13.filtres, modele: "" } });
  });
});
