import { describe, expect, it } from "vitest";
import referenceListe from "./contrats/liste-reference.json?raw";
import { lireResumes, type ClassementVue, type ResumeVue, type Statut } from "../src/core/contrats.ts";
import {
  ajuster,
  appliquer,
  ariaSort,
  AUCUNE_CORRESPONDANCE,
  CATEGORIE_ABSENTE,
  CLE_STOCKAGE,
  COLONNES,
  compteur,
  depuisStockage,
  FILTRES,
  GRILLE_INITIALE,
  indexer,
  indicateurTri,
  normaliser,
  OPTIONS_STATUT,
  optionsCategorie,
  reduireGrille,
  TOUS,
  valeurDuFiltre,
  versStockage,
  type Colonne,
  type EtatGrille,
  type Filtres,
  type Tri,
} from "../src/features/liste/grille.ts";

// Grille de la page Liste (lot X2, DEB-Q275). Les ordres et les filtres attendus sont calculés par une réplique
// Python indépendante (accents retirés, minuscules, nombres comparés comme nombres, absents en fin, égalités par rang du
// serveur), jamais recopiés de la sortie du code. Les rangs désignent les résumés de `R`, dans l'ordre du serveur.
// Colonne « Login Windows » (lot Y2, DEB-Q307) : attendus par `verification\replique_y2.py` (hors dépôt).
// Colonne « Temps de l'assistant » (lot TC2, DEB-Q355, DEB-Q356) : attendus par `replique_tc2.py` (hors dépôt).

const materiel: ClassementVue = { categorie: "materiel", libelle: "Matériel numérique", nette: true };
const comptesIncertain: ClassementVue = { categorie: "comptesAcces", libelle: "Comptes et accès", nette: false };
const comptes: ClassementVue = { categorie: "comptesAcces", libelle: "Comptes et accès", nette: true };

const resume = (rang: number, numero: string | null, intitule: string | null, demandeur: string, statut: Statut, creeeLe: string, classement: ClassementVue | null, creePar: string | null = null, tempsCumuleMs: number | null = null): ResumeVue => ({
  id: `f${rang}`,
  numero,
  intitule,
  demandeur,
  statut,
  creeeLe,
  confirmeeLe: null,
  classement,
  creePar,
  tempsCumuleMs,
  modeles: [],
});

const R: readonly ResumeVue[] = [
  resume(0, "EB-2026-0010", "Écran cassé", "Élodie Durand", "Soumise", "2026-11-22T08:00:00+00:00", materiel, "ESSAI\\élodie.durand", 5400),
  resume(1, "EB-2026-0009", "accès VPN", "Camille Martin", "ACompleter", "2026-11-21T10:00:00+01:00", comptesIncertain, "ESSAI\\camille.martin", 125049),
  resume(2, null, null, "Bruno Leroy", "Brouillon", "2026-11-23T00:30:00+02:00", null),
  // Date du mois précédent : son texte affiché (30/10/2026) viendrait APRÈS 22/11/2026 ; l'instant la met en tête.
  resume(3, "EB-2026-0002", "Imprimante", "Zoé Lambert", "Validee", "2026-10-30T09:00:00+00:00", materiel, "AUTRE\\zoe.lambert", 0),
  // Même intitulé, même demandeur et même login que le rang 0 (stabilité) ; date illisible : absente, en fin.
  resume(4, "EB-2026-0011", "Écran cassé", "Élodie Durand", "Refusee", "pas une date", null, "ESSAI\\élodie.durand", 5400),
  // Même instant que le rang 0, même demandeur que le rang 1 (stabilité) ; sans login, comme le rang 2 (antérieures à Y).
  resume(5, null, "Compte bloqué", "Camille Martin", "Brouillon", "2026-11-22T08:00:00+00:00", comptes, null, 60000),
];
const INDEX = indexer(R);

const avec = (filtres: Partial<Filtres>, tri: Tri | null = null): EtatGrille => ({ tri, filtres: { ...GRILLE_INITIALE.filtres, ...filtres } });

describe("reduireGrille", () => {
  it.each<[string, Tri | null, Colonne, Tri | null]>([
    ["sans tri → croissant", null, "intitule", { colonne: "intitule", sens: "croissant" }],
    ["croissant → décroissant", { colonne: "intitule", sens: "croissant" }, "intitule", { colonne: "intitule", sens: "decroissant" }],
    ["décroissant → ordre du serveur", { colonne: "intitule", sens: "decroissant" }, "intitule", null],
    ["autre colonne (croissante) → croissant", { colonne: "intitule", sens: "croissant" }, "statut", { colonne: "statut", sens: "croissant" }],
    ["autre colonne (décroissante) → croissant", { colonne: "creeeLe", sens: "decroissant" }, "numero", { colonne: "numero", sens: "croissant" }],
  ])("trier : %s", (_nom, tri, colonne, attendu) => {
    expect(reduireGrille({ ...GRILLE_INITIALE, tri }, { type: "trier", colonne }).tri).toEqual(attendu);
  });

  it("trier ne touche pas aux filtres ; filtrer ne touche pas au tri", () => {
    const etat = avec({ intitule: "x", statut: "Soumise" }, { colonne: "numero", sens: "croissant" });
    expect(reduireGrille(etat, { type: "trier", colonne: "numero" }).filtres).toEqual(etat.filtres);
    expect(reduireGrille(etat, { type: "texte", champ: "demandeur", valeur: "y" }).tri).toEqual(etat.tri);
  });

  it("seuil : saisie gardée telle quelle (le texte du champ n'est jamais réécrit), tri inchangé", () => {
    const tri: Tri = { colonne: "tempsCumule", sens: "croissant" };
    for (const valeur of ["", " 12 ", "1,5", "abc"]) {
      const etat = reduireGrille(avec({}, tri), { type: "seuil", valeur });
      expect(etat).toEqual({ tri, filtres: { ...GRILLE_INITIALE.filtres, seuil: valeur } });
    }
  });

  it.each(["numero", "intitule", "demandeur", "creePar"] as const)("texte %s : valeur gardée telle que saisie (espaces, casse)", (champ) => {
    const etat = reduireGrille(GRILLE_INITIALE, { type: "texte", champ, valeur: "  Écran " });
    expect(etat.filtres).toEqual({ ...GRILLE_INITIALE.filtres, [champ]: "  Écran " });
  });

  it.each<[string, Filtres["statut"]]>([
    ["Brouillon", "Brouillon"],
    ["Soumise", "Soumise"],
    ["ACompleter", "ACompleter"],
    ["Validee", "Validee"],
    ["Refusee", "Refusee"],
    ["", TOUS],
    ["Validée", TOUS],
    ["brouillon", TOUS],
  ])("statut « %s » → %s (seuls les cinq statuts du contrat)", (valeur, attendu) => {
    expect(reduireGrille(avec({ statut: "Soumise" }), { type: "statut", valeur }).filtres.statut).toBe(attendu);
  });

  it("catégorie : valeur gardée (la liste offerte vient de l'index, ajuster la contrôle au chargement)", () => {
    expect(reduireGrille(GRILLE_INITIALE, { type: "categorie", valeur: CATEGORIE_ABSENTE }).filtres.categorie).toBe("-");
    expect(reduireGrille(GRILLE_INITIALE, { type: "categorie", valeur: "materiel" }).filtres.categorie).toBe("materiel");
  });

  it("état initial : ordre du serveur, aucun filtre", () => {
    expect(GRILLE_INITIALE).toEqual({ tri: null, filtres: { numero: "", intitule: "", demandeur: "", creePar: "", seuil: "", modele: "", statut: "", categorie: "" } });
  });
});

describe("appliquer : tri", () => {
  it("sans tri ni filtre : ordre du serveur, date illisible comprise", () => {
    expect(appliquer(INDEX, GRILLE_INITIALE)).toEqual([0, 1, 2, 3, 4, 5]);
  });

  it.each<[Colonne, number[], number[]]>([
    ["numero", [3, 1, 0, 4, 2, 5], [4, 0, 1, 3, 2, 5]],
    ["intitule", [1, 5, 0, 4, 3, 2], [3, 0, 4, 5, 1, 2]],
    ["demandeur", [2, 1, 5, 0, 4, 3], [3, 0, 4, 1, 5, 2]],
    ["creePar", [3, 1, 0, 4, 2, 5], [0, 4, 1, 3, 2, 5]],
    ["tempsCumule", [3, 0, 4, 5, 1, 2], [1, 5, 0, 4, 3, 2]],
    ["creeeLe", [3, 1, 0, 5, 2, 4], [2, 0, 5, 1, 3, 4]],
    ["statut", [1, 2, 5, 4, 0, 3], [3, 0, 4, 2, 5, 1]],
    ["categorie", [1, 5, 0, 3, 2, 4], [0, 3, 1, 5, 2, 4]],
  ])("%s : croissant puis décroissant ; absents en fin dans les deux sens ; égalités dans l'ordre du serveur", (colonne, croissant, decroissant) => {
    expect(appliquer(INDEX, avec({}, { colonne, sens: "croissant" }))).toEqual(croissant);
    expect(appliquer(INDEX, avec({}, { colonne, sens: "decroissant" }))).toEqual(decroissant);
  });

  it("temps de l'assistant trié sur la valeur reçue, jamais sur son texte : 9,9 s avant 1 min 00 s avant 10 min 00 s", () => {
    const index = indexer([599500, 9900, 60000].map((temps, rang) => resume(rang, null, null, "a", "Brouillon", "2026-11-20T09:00:00Z", null, null, temps)));
    expect(appliquer(index, avec({}, { colonne: "tempsCumule", sens: "croissant" }))).toEqual([1, 2, 0]);
  });

  it("numéros comparés comme nombres : EB-2026-10 après EB-2026-9", () => {
    const index = indexer([resume(0, "EB-2026-10", "a", "a", "Soumise", "2026-11-20T09:00:00Z", null), resume(1, "EB-2026-9", "a", "a", "Soumise", "2026-11-20T09:00:00Z", null)]);
    expect(appliquer(index, avec({}, { colonne: "numero", sens: "croissant" }))).toEqual([1, 0]);
  });

  it("accents : « Écran » entre « Compte » et « Imprimante », jamais après « Z »", () => {
    const index = indexer(["Zèbre", "Écran", "Imprimante", "Compte"].map((intitule, rang) => resume(rang, null, intitule, "a", "Soumise", "2026-11-20T09:00:00Z", null)));
    expect(appliquer(index, avec({}, { colonne: "intitule", sens: "croissant" }))).toEqual([3, 1, 2, 0]);
  });

  it("le tri ne modifie pas l'index (ordre du serveur retrouvé ensuite)", () => {
    appliquer(INDEX, avec({}, { colonne: "intitule", sens: "decroissant" }));
    expect(INDEX.entrees.map((entree) => entree.rang)).toEqual([0, 1, 2, 3, 4, 5]);
    expect(appliquer(INDEX, GRILLE_INITIALE)).toEqual([0, 1, 2, 3, 4, 5]);
  });
});

describe("appliquer : filtres", () => {
  it.each<[string, Partial<Filtres>, number[]]>([
    ["N° « 0010 »", { numero: "0010" }, [0]],
    ["N° « eb-2026-001 » (casse ignorée)", { numero: "eb-2026-001" }, [0, 4]],
    ["intitulé « ecran » (accents ignorés)", { intitule: "ecran" }, [0, 4]],
    ["intitulé «   ÉCRAN  » (casse, accents, espaces autour)", { intitule: "  ÉCRAN " }, [0, 4]],
    ["intitulé « vpn »", { intitule: "vpn" }, [1]],
    ["intitulé « e » : intitulé absent jamais retenu", { intitule: "e" }, [0, 1, 3, 4, 5]],
    ["demandeur « zoe »", { demandeur: "zoe" }, [3]],
    ["demandeur « ÉLODIE »", { demandeur: "ÉLODIE" }, [0, 4]],
    ["login « essai »", { creePar: "essai" }, [0, 1, 4]],
    ["login « ÉLODIE » (casse et accents ignorés)", { creePar: "ÉLODIE" }, [0, 4]],
    ["login « \\zoe » (barre du domaine comprise)", { creePar: "\\zoe" }, [3]],
    ["login « AUTRE\\ZOÉ »", { creePar: "AUTRE\\ZOÉ" }, [3]],
    ["login «   camille  » (espaces autour)", { creePar: "  camille " }, [1]],
    ["login « e » : fiche sans login jamais retenue", { creePar: "e" }, [0, 1, 3, 4]],
    ["login « durand.x » : aucune", { creePar: "durand.x" }, []],
    ["ET : demandeur « camille » et login « elodie » : aucune", { demandeur: "camille", creePar: "elodie" }, []],
    ["statut Brouillon", { statut: "Brouillon" }, [2, 5]],
    ["catégorie comptesAcces (nette ou à confirmer)", { categorie: "comptesAcces" }, [1, 5]],
    ["catégorie absente", { categorie: CATEGORIE_ABSENTE }, [2, 4]],
    ["catégorie materiel", { categorie: "materiel" }, [0, 3]],
    ["ET : intitulé « ecran » et Refusée", { intitule: "ecran", statut: "Refusee" }, [4]],
    ["ET : demandeur « camille » et sans catégorie : aucune", { demandeur: "camille", categorie: CATEGORIE_ABSENTE }, []],
    ["champ de blancs seulement : aucun filtre", { numero: "   " }, [0, 1, 2, 3, 4, 5]],
    ["seuil vide : aucun filtre, fiche sans temps comprise", { seuil: "" }, [0, 1, 2, 3, 4, 5]],
    ["seuil 0 : fiche sans temps exclue, 0 ms réel gardé", { seuil: "0" }, [0, 1, 3, 4, 5]],
    ["seuil 5 : 5,4 s retenues", { seuil: "5" }, [0, 1, 4, 5]],
    ["seuil 6", { seuil: "6" }, [1, 5]],
    ["seuil 60 : exactement 60 000 ms retenue (au moins)", { seuil: "60" }, [1, 5]],
    ["seuil 61", { seuil: "61" }, [1]],
    ["seuil «  60  » : espaces autour ignorés", { seuil: " 60 " }, [1, 5]],
    ["seuil 125 : 125 049 ms retenue", { seuil: "125" }, [1]],
    ["seuil 126 : aucune", { seuil: "126" }, []],
    ["seuil 007 : zéros de tête lus comme 7", { seuil: "007" }, [1, 5]],
    ["seuil « 5,4 » non entier : ignoré", { seuil: "5,4" }, [0, 1, 2, 3, 4, 5]],
    ["seuil « -1 » : ignoré", { seuil: "-1" }, [0, 1, 2, 3, 4, 5]],
    ["seuil « +5 » : ignoré", { seuil: "+5" }, [0, 1, 2, 3, 4, 5]],
    ["seuil « 1e3 » : ignoré", { seuil: "1e3" }, [0, 1, 2, 3, 4, 5]],
    ["seuil « abc » : ignoré", { seuil: "abc" }, [0, 1, 2, 3, 4, 5]],
    ["ET : seuil 5 et Refusée", { seuil: "5", statut: "Refusee" }, [4]],
  ])("%s", (_nom, filtres, attendu) => {
    expect(appliquer(INDEX, avec(filtres))).toEqual(attendu);
  });

  it("filtre et tri combinés", () => {
    expect(appliquer(INDEX, avec({ categorie: "materiel" }, { colonne: "creeeLe", sens: "decroissant" }))).toEqual([0, 3]);
    expect(appliquer(INDEX, avec({ statut: "Brouillon" }, { colonne: "intitule", sens: "croissant" }))).toEqual([5, 2]);
    expect(appliquer(INDEX, avec({ creePar: "essai" }, { colonne: "creePar", sens: "decroissant" }))).toEqual([0, 4, 1]);
    expect(appliquer(INDEX, avec({ seuil: "5" }, { colonne: "tempsCumule", sens: "decroissant" }))).toEqual([1, 5, 0, 4]);
  });
});

describe("normaliser", () => {
  it.each([
    ["Élodie", "elodie"],
    ["ÇA BOUGE", "ca bouge"],
    ["Mûr, à l'œil", "mur, a l'œil"],
    ["EB-2026-0007", "eb-2026-0007"],
    ["", ""],
  ])("« %s » → « %s »", (texte, attendu) => {
    expect(normaliser(texte)).toBe(attendu);
  });
});

describe("index et options", () => {
  it("catégories présentes, triées par libellé, puis « Sans catégorie » ; libellé du serveur", () => {
    expect(INDEX.categories).toEqual([
      { valeur: "comptesAcces", libelle: "Comptes et accès" },
      { valeur: "materiel", libelle: "Matériel numérique" },
      { valeur: "-", libelle: "Sans catégorie" },
    ]);
    expect(optionsCategorie(INDEX)).toEqual([{ valeur: "", libelle: "Toutes" }, ...INDEX.categories]);
  });

  it("sans fiche non classée : pas d'option « Sans catégorie »", () => {
    expect(indexer([R[0]!, R[3]!]).categories).toEqual([{ valeur: "materiel", libelle: "Matériel numérique" }]);
  });

  it("liste vide : aucune entrée, aucune catégorie", () => {
    expect(indexer([])).toEqual({ entrees: [], categories: [], modeles: [] });
    expect(appliquer(indexer([]), GRILLE_INITIALE)).toEqual([]);
  });

  it("référence partagée avec xUnit (lot X1) : une catégorie à confirmer, une fiche sans classement", () => {
    expect(indexer(lireResumes(JSON.parse(referenceListe))).categories).toEqual([
      { valeur: "comptesAcces", libelle: "Comptes et accès" },
      { valeur: "-", libelle: "Sans catégorie" },
    ]);
  });

  it("référence partagée : login trié dans les deux sens, fiche sans login en fin (lot Y2)", () => {
    const index = indexer(lireResumes(JSON.parse(referenceListe)));
    expect(appliquer(index, avec({}, { colonne: "creePar", sens: "croissant" }))).toEqual([0, 1]);
    expect(appliquer(index, avec({}, { colonne: "creePar", sens: "decroissant" }))).toEqual([0, 1]);
    expect(appliquer(index, avec({ creePar: "essai\\camille" }))).toEqual([0]);
  });

  it("liste Statut : Tous puis les cinq statuts dans l'ordre du cycle de vie, libellés des badges", () => {
    expect(OPTIONS_STATUT).toEqual([
      { valeur: "", libelle: "Tous" },
      { valeur: "Brouillon", libelle: "Brouillon" },
      { valeur: "Soumise", libelle: "Soumise" },
      { valeur: "ACompleter", libelle: "À compléter" },
      { valeur: "Validee", libelle: "Validée" },
      { valeur: "Refusee", libelle: "Refusée" },
    ]);
  });

  it("colonnes et filtres : Login Windows après Demandeur, filtrée par « contient » ; Créée le triée seulement", () => {
    expect(COLONNES.map((c) => c.titre)).toEqual(["N°", "Intitulé", "Demandeur", "Login Windows", "Temps de l'assistant", "Modèle", "Créée le", "Statut", "Catégorie"]);
    expect(COLONNES.map((c) => FILTRES[c.colonne])).toEqual([
      { type: "texte", champ: "numero" },
      { type: "texte", champ: "intitule" },
      { type: "texte", champ: "demandeur" },
      { type: "texte", champ: "creePar" },
      { type: "seuil" },
      { type: "modele" },
      null,
      { type: "statut" },
      { type: "categorie" },
    ]);
  });
});

describe("ajuster (état gardé au rechargement)", () => {
  it.each<[string, string, readonly ResumeVue[], string]>([
    ["catégorie encore présente : gardée", "materiel", R, "materiel"],
    ["catégorie disparue : Toutes", "reseauTelephonie", R, ""],
    ["« Sans catégorie » encore offerte : gardée", "-", R, "-"],
    ["« Sans catégorie » plus offerte : Toutes", "-", [R[0]!, R[3]!], ""],
    ["Toutes : inchangé", "", [], ""],
  ])("%s", (_nom, categorie, resumes, attendu) => {
    expect(ajuster(avec({ categorie }), indexer(resumes)).filtres.categorie).toBe(attendu);
  });

  it("rien à ajuster : même état, tri et autres filtres gardés", () => {
    const etat = avec({ intitule: "x", statut: "Validee", categorie: "materiel" }, { colonne: "statut", sens: "decroissant" });
    expect(ajuster(etat, INDEX)).toBe(etat);
    const ajuste = ajuster({ ...etat, filtres: { ...etat.filtres, categorie: "inconnue" } }, INDEX);
    expect(ajuste).toEqual({ ...etat, filtres: { ...etat.filtres, categorie: "" } });
  });
});

describe("en-têtes et compteur", () => {
  it.each<[Tri | null, Colonne, "ascending" | "descending" | null, string]>([
    [null, "numero", null, ""],
    [{ colonne: "numero", sens: "croissant" }, "numero", "ascending", "▲"],
    [{ colonne: "numero", sens: "decroissant" }, "numero", "descending", "▼"],
    [{ colonne: "numero", sens: "croissant" }, "statut", null, ""],
  ])("tri %j, colonne %s : aria-sort %s, repère « %s »", (tri, colonne, aria, repere) => {
    expect(ariaSort(tri, colonne)).toBe(aria);
    expect(indicateurTri(tri, colonne)).toBe(repere);
  });

  it.each([
    [0, 3, "0 fiche sur 3"],
    [1, 1, "1 fiche sur 1"],
    [2, 5, "2 fiches sur 5"],
    [12, 12, "12 fiches sur 12"],
  ])("compteur(%i, %i) = « %s »", (visibles, total, attendu) => {
    expect(compteur(visibles, total)).toBe(attendu);
  });

  it("message quand aucune ligne ne passe les filtres", () => {
    expect(AUCUNE_CORRESPONDANCE).toBe("Aucune fiche ne correspond aux filtres.");
  });
});

describe("stockage de session de l'onglet (lot X2d, DEB-Q277)", () => {
  const etat = avec({ numero: "0010", intitule: " Écran", demandeur: "zoé", creePar: "ESSAI\\zoé", seuil: " 12x", modele: "gpt-oss-120b", statut: "Refusee", categorie: CATEGORIE_ABSENTE }, { colonne: "tempsCumule", sens: "decroissant" });
  const stocke = (grille: unknown): string => JSON.stringify(grille);

  it("aller-retour par le texte stocké : état identique ; clé préfixée par l'application", () => {
    expect(depuisStockage(versStockage(etat))).toEqual(etat);
    expect(depuisStockage(versStockage(GRILLE_INITIALE))).toEqual(GRILLE_INITIALE);
    expect(CLE_STOCKAGE).toBe("Demonstrateur.grilleListe");
  });

  it.each<[string, string | null]>([
    ["rien de stocké (première visite de l'onglet)", null],
    ["texte vide", ""],
    ["JSON illisible", "{tri:"],
    ["texte JSON", '"x"'],
    ["nombre", "3"],
    ["null", "null"],
    ["tableau", "[1]"],
  ])("%s → état initial, sans exception", (_nom, texte) => {
    expect(depuisStockage(texte)).toEqual(GRILLE_INITIALE);
  });

  it.each<[string, unknown, Tri | null]>([
    ["tri valide", { colonne: "statut", sens: "croissant" }, { colonne: "statut", sens: "croissant" }],
    ["colonne inconnue", { colonne: "actions", sens: "croissant" }, null],
    ["sens inconnu", { colonne: "statut", sens: "ascending" }, null],
    ["sens absent", { colonne: "statut" }, null],
    ["tri null", null, null],
    ["tri texte", "statut", null],
  ])("%s", (_nom, tri, attendu) => {
    expect(depuisStockage(stocke({ tri, filtres: GRILLE_INITIALE.filtres })).tri).toEqual(attendu);
  });

  it("filtres illisibles : chacun reprend sa valeur initiale, les lisibles sont gardés", () => {
    const lu = depuisStockage(stocke({ tri: null, filtres: { numero: 7, intitule: "vpn", demandeur: null, creePar: ["x"], seuil: 30, statut: "Validée", categorie: false } }));
    expect(lu.filtres).toEqual({ numero: "", intitule: "vpn", demandeur: "", creePar: "", seuil: "", modele: "", statut: "", categorie: "" });
  });

  it("état stocké avant Y2 (sans login) : tri et filtres gardés, login vide", () => {
    const avantY2 = { tri: { colonne: "demandeur", sens: "croissant" }, filtres: { numero: "1", intitule: "a", demandeur: "b", statut: "Soumise", categorie: "materiel" } };
    expect(depuisStockage(stocke(avantY2))).toEqual({ tri: avantY2.tri, filtres: { ...avantY2.filtres, creePar: "", seuil: "", modele: "" } });
  });

  it("état stocké avant TC2 (sans seuil, DEB-Q356) : relu sans erreur, seuil vide, le reste gardé", () => {
    const avantTC2 = { tri: { colonne: "creePar", sens: "decroissant" }, filtres: { numero: "1", intitule: "a", demandeur: "b", creePar: "c", statut: "Validee", categorie: "-" } };
    expect(depuisStockage(stocke(avantTC2))).toEqual({ tri: avantTC2.tri, filtres: { ...avantTC2.filtres, seuil: "", modele: "" } });
  });

  it("statut du contrat gardé ; filtres absents : valeurs initiales", () => {
    expect(depuisStockage(stocke({ filtres: { statut: "ACompleter" } })).filtres).toEqual({ ...GRILLE_INITIALE.filtres, statut: "ACompleter" });
    expect(depuisStockage(stocke({ tri: { colonne: "numero", sens: "decroissant" } }))).toEqual({ tri: { colonne: "numero", sens: "decroissant" }, filtres: GRILLE_INITIALE.filtres });
  });

  it("catégorie relue telle quelle, puis contrôlée par ajuster contre la liste rechargée", () => {
    const lu = depuisStockage(stocke({ filtres: { categorie: "reseauTelephonie" } }));
    expect(lu.filtres.categorie).toBe("reseauTelephonie");
    expect(ajuster(lu, INDEX).filtres.categorie).toBe("");
  });
});

describe("Réinitialiser et valeurs des filtres (lot X2d)", () => {
  it("reinitialiser : état initial, tri et filtres compris", () => {
    const etat = avec({ numero: "1", intitule: "a", demandeur: "b", creePar: "c", seuil: "30", modele: "gpt-oss-120b", statut: "Soumise", categorie: "materiel" }, { colonne: "tempsCumule", sens: "decroissant" });
    expect(reduireGrille(etat, { type: "reinitialiser" })).toEqual(GRILLE_INITIALE);
  });

  it("valeur affichée par le filtre de chaque colonne filtrée", () => {
    const filtres = avec({ numero: "n", intitule: "i", demandeur: "d", creePar: "l", seuil: "s", modele: "m", statut: "Validee", categorie: "-" }).filtres;
    const valeurs = COLONNES.flatMap(({ colonne }) => {
      const filtre = FILTRES[colonne];
      return filtre === null ? [] : [valeurDuFiltre(filtre, filtres)];
    });
    expect(valeurs).toEqual(["n", "i", "d", "l", "s", "m", "Validee", "-"]);
  });
});
