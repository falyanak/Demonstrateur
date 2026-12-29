import { describe, expect, it } from "vitest";
import referenceListe from "./contrats/liste-reference.json?raw";
import { lireResumes, type ResumeVue, type Statut } from "../src/core/contrats.ts";
import { AUCUNE_FICHE, dateCourte, FUSEAU, lignes } from "../src/features/liste/vue.ts";
import * as dates from "../src/core/dates.ts";

// Attendus des dates recalculés par une réplique Python (zoneinfo, Europe/Paris), jamais recopiés de la sortie du code.
// dateCourte et FUSEAU sont testés dans dates.test.ts (core/dates.ts, L2) ; ici, seulement leur réexport.

describe("réexport de core/dates.ts", () => {
  it("dateCourte et FUSEAU sont ceux de core/dates.ts (un sujet, un endroit)", () => {
    expect(dateCourte).toBe(dates.dateCourte);
    expect(FUSEAU).toBe(dates.FUSEAU);
  });
});

describe("lignes", () => {
  const resume = (statut: Statut, autres: Partial<ResumeVue> = {}): ResumeVue => ({
    id: "f1",
    numero: "EB-2026-0001",
    intitule: "Intitulé",
    demandeur: "Camille Martin",
    statut,
    creeeLe: "2026-11-20T09:00:00+00:00",
    confirmeeLe: null,
    classement: null,
    creePar: null,
    tempsCumuleMs: null,
    modeles: [],
    ...autres,
  });

  it("référence partagée avec xUnit : numéro et intitulé absents remplacés, date à Paris, catégorie, ordre gardé", () => {
    expect(lignes(lireResumes(JSON.parse(referenceListe)), FUSEAU)).toEqual([
      {
        id: "6f1c2b3a-0000-4000-8000-0000000000c1",
        numero: "EB-2026-0007",
        intitule: "Contrôle des plates-formes e-commerce",
        demandeur: "Camille Martin",
        creePar: "ESSAI\\camille.martin",
        temps: "5,4 s",
        modeles: ["gpt-oss-120b,", "gemma-4-31b-it"],
        creeeLe: "20/11/2026",
        badge: { texte: "À compléter", couleur: "warning" },
        categorie: { texte: "Comptes et accès · à confirmer", couleur: "warning" },
        ouvrir: "Home/Dialogue/6f1c2b3a-0000-4000-8000-0000000000c1",
        telecharger: false,
      },
      {
        id: "6f1c2b3a-0000-4000-8000-0000000000c2",
        numero: "—",
        intitule: "(sans intitulé)",
        demandeur: "Claude Petit-Lefèvre",
        creePar: "—",
        temps: "—",
        modeles: ["—"],
        creeeLe: "21/11/2026",
        badge: { texte: "Brouillon", couleur: "secondary" },
        categorie: { texte: "Sans catégorie", couleur: "secondary" },
        ouvrir: "Home/Dialogue/6f1c2b3a-0000-4000-8000-0000000000c2",
        telecharger: false,
      },
    ]);
  });

  it.each([
    ["Brouillon", "Brouillon", "secondary", false],
    ["Soumise", "Soumise", "info", false],
    ["ACompleter", "À compléter", "warning", false],
    ["Validee", "Validée", "success", true],
    ["Refusee", "Refusée", "danger", false],
  ] as const)("statut %s : badge « %s » (%s), Télécharger %s", (statut, texte, couleur, telecharger) => {
    const [ligne] = lignes([resume(statut)], FUSEAU);
    expect(ligne?.badge).toEqual({ texte, couleur });
    expect(ligne?.telecharger).toBe(telecharger);
  });

  it("catégorie (lot X2) : badge de core/categorie.ts, nette sans mention", () => {
    const classement = { categorie: "materiel", libelle: "Matériel numérique", nette: true };
    expect(lignes([resume("Soumise", { classement })], FUSEAU)[0]?.categorie).toEqual({ texte: "Matériel numérique", couleur: "light" });
  });

  it.each<[string | null, string]>([
    ["ESSAI\\camille.martin", "ESSAI\\camille.martin"],
    ["DOMAINE\\Élodie.Durand", "DOMAINE\\Élodie.Durand"],
    [null, "—"],
  ])("login Windows (lot Y2, DEB-Q307) : %j affiché « %s » (valeur complète, telle que reçue)", (creePar, attendu) => {
    expect(lignes([resume("Soumise", { creePar })], FUSEAU)[0]?.creePar).toBe(attendu);
  });

  it.each<[number | null, string]>([
    [0, "0,0 s"],
    [5400, "5,4 s"],
    [125049, "2 min 05 s"],
    [null, "—"],
  ])("temps de l'assistant (lot TC2, DEB-Q355) : %j affiché « %s » (0 réel distinct de l'absence)", (tempsCumuleMs, attendu) => {
    expect(lignes([resume("Soumise", { tempsCumuleMs })], FUSEAU)[0]?.temps).toBe(attendu);
  });

  it("« Ouvrir » pour tous les statuts : chemin de la page Dialogue, identifiant encodé (DEB-Q60)", () => {
    expect(lignes([resume("Refusee", { id: "a/b" })], FUSEAU)[0]?.ouvrir).toBe("Home/Dialogue/a%2Fb");
  });

  it("intitulé vide mais présent : gardé tel quel (seul null est remplacé)", () => {
    expect(lignes([resume("Brouillon", { intitule: "", numero: null })], FUSEAU)[0]).toMatchObject({ intitule: "", numero: "—" });
  });

  it("aucune ligne", () => {
    expect(lignes([], FUSEAU)).toEqual([]);
    expect(AUCUNE_FICHE).toBe("Aucune fiche pour l'instant : choisissez un agent, puis « Nouvelle fiche ».");
  });
});
