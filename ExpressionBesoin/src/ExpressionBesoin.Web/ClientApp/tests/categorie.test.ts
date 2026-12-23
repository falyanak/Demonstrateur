import { describe, expect, it } from "vitest";
import reference from "./contrats/fiche-reference.json?raw";
import referenceClassee from "./contrats/fiche-classee-reference.json?raw";
import referenceCategories from "./contrats/categories-reference.json?raw";
import referenceConsultation from "./contrats/consultation-reference.json?raw";
import referenceTour from "./contrats/tour-reference.json?raw";
import { creerClient, type Recuperer } from "../src/core/api.ts";
import { ContratInvalide, lireCategories, lireConsultation, lireFiche, lireTour, type CategorieVue, type ClassementVue, type FicheVue } from "../src/core/contrats.ts";
import { categoriesAcharger, ETAT_INITIAL, reduire, type EtatDialogue } from "../src/features/dialogue/etat.ts";
import * as categorie from "../src/core/categorie.ts";
import { badgeCategorie, choixCategorie, INVITE_CHOISIR, INVITE_CONFIRMER, SANS_CATEGORIE } from "../src/features/dialogue/vue.ts";

// Catégorie de la demande, front (lot T4, DEB-Q216 à DEB-Q219). Références partagées avec xUnit (FicheVueTests,
// PointsCategorieTests, lot T3) : mêmes octets des deux côtés (règles §7). Attendus relevés à la main dans les fichiers
// JSON (catalogue du serveur, Domain/Fiches/Triage.cs, et grille `materiel` : 8 obligatoires), pas sur la sortie du code.

const brut = (texte: string): Record<string, unknown> => JSON.parse(texte) as Record<string, unknown>;
const classee = lireFiche(JSON.parse(referenceClassee));
const sept: CategorieVue[] = [
  { code: "assistancePoste", libelle: "Assistance au poste" },
  { code: "comptesAcces", libelle: "Comptes et accès" },
  { code: "materiel", libelle: "Matériel numérique" },
  { code: "applications", libelle: "Applications" },
  { code: "reseauTelephonie", libelle: "Réseau et téléphonie" },
  { code: "exploitation", libelle: "Exploitation" },
  { code: "developpement", libelle: "Développement" },
];

describe("lireFiche : champ classement (DEB-Q216)", () => {
  it("fiche classée de référence : catégorie, libellé, nette ; obligatoires selon la grille « materiel »", () => {
    expect(classee.classement).toEqual({ categorie: "materiel", libelle: "Matériel numérique", nette: true });
    expect([classee.obligatoires, classee.remplies, classee.prochaineRubrique]).toEqual([8, 2, "difficultes"]);
    expect(classee.rubriques.filter((r) => r.obligatoire).map((r) => r.code)).toEqual([
      "application",
      "intitule",
      "resume",
      "situationActuelle",
      "difficultes",
      "resultatRecherche",
      "utilisateursConcernes",
      "processusMetier",
    ]);
  });

  it("fiche, consultation et tour de référence : classement null (fiche non classée)", () => {
    expect(lireFiche(JSON.parse(reference)).classement).toBeNull();
    expect(lireConsultation(JSON.parse(referenceConsultation)).fiche.classement).toBeNull();
    expect(lireTour(JSON.parse(referenceTour)).fiche.classement).toBeNull();
  });

  it("classement juste avant la qualification (lot U3), puis les documents (lot PJ2) et la version (lot CE1), octets compacts", () => {
    expect(Object.keys(brut(referenceClassee)).slice(-4)).toEqual(["classement", "qualification", "documents", "version"]);
    expect(Object.keys(brut(reference)).slice(-4)).toEqual(["classement", "qualification", "documents", "version"]);
    expect(referenceClassee.charCodeAt(0)).toBe(0x7b);
    expect(referenceClassee).not.toMatch(/\n/);
  });

  it("classement non net (issue « incertain ») lu tel quel", () => {
    expect(lireFiche({ ...brut(referenceClassee), classement: { categorie: "materiel", libelle: "Matériel numérique", nette: false } }).classement?.nette).toBe(false);
  });

  it.each<[string, unknown, string]>([
    ["absent", undefined, "fiche.classement devait être un objet"],
    ["tableau", [], "fiche.classement devait être un objet"],
    ["texte", "materiel", "fiche.classement devait être un objet"],
    ["catégorie absente", { libelle: "L", nette: true }, "fiche.classement.categorie devait être un texte"],
    ["libellé nul", { categorie: "materiel", libelle: null, nette: true }, "fiche.classement.libelle devait être un texte"],
    ["nette en texte", { categorie: "materiel", libelle: "L", nette: "true" }, "fiche.classement.nette devait être un booléen"],
  ])("refus : %s", (_nom, classement, message) => {
    const lire = () => lireFiche({ ...brut(referenceClassee), classement });
    expect(lire).toThrow(ContratInvalide);
    expect(lire).toThrow(message);
  });

  it("le chemin suit la fiche imbriquée", () => {
    expect(() => lireTour({ ...brut(referenceTour), fiche: { ...brut(reference), classement: 1 } })).toThrow("tour.fiche.classement devait être un objet");
  });
});

describe("lireCategories (GET api/categories, DEB-Q213)", () => {
  it("référence : les sept catégories dans l'ordre du catalogue", () => {
    expect(lireCategories(JSON.parse(referenceCategories))).toEqual(sept);
    expect(referenceCategories.charCodeAt(0)).toBe(0x5b);
    expect(referenceCategories).not.toMatch(/\n/);
  });

  it("liste vide acceptée (la page n'offre alors aucun choix)", () => {
    expect(lireCategories([])).toEqual([]);
  });

  it.each<[unknown, string]>([
    [{}, "categories devait être un tableau"],
    [[null], "categories[0] devait être un objet"],
    [[{ code: "a", libelle: "A" }, { code: "b" }], "categories[1].libelle devait être un texte"],
    [[{ code: 3, libelle: "A" }], "categories[0].code devait être un texte"],
  ])("refus %j", (valeur, message) => {
    expect(() => lireCategories(valeur)).toThrow(message);
  });
});

describe("client : catégories", () => {
  interface Appel { readonly url: string; readonly init: RequestInit }
  const serveur = (statut: number, corps: string) => {
    const appels: Appel[] = [];
    const recuperer: Recuperer = (url, init) => {
      appels.push({ url, init });
      return Promise.resolve(new Response(corps, { status: statut }));
    };
    return { client: creerClient(recuperer, (chemin) => `/base/${chemin}`), appels };
  };

  it("categories : GET, réponse lue par le contrat", async () => {
    const { client, appels } = serveur(200, referenceCategories);
    expect(await client.categories()).toEqual({ ok: true, valeur: sept });
    expect(appels).toEqual([{ url: "/base/api/categories", init: { headers: { Accept: "application/json" } } }]);
  });

  it("changerCategorie : PUT JSON sur la fiche encodée, fiche relue", async () => {
    const { client, appels } = serveur(200, referenceClassee);
    const issue = await client.changerCategorie("f 1", "materiel");
    expect(issue.ok && issue.valeur.classement).toEqual({ categorie: "materiel", libelle: "Matériel numérique", nette: true });
    expect(appels).toEqual([
      { url: "/base/api/fiches/f%201/categorie", init: { method: "PUT", headers: { Accept: "application/json", "Content-Type": "application/json" }, body: '{"categorie":"materiel"}' } },
    ]);
  });

  it("changerCategorie : refus du serveur rendu tel quel", async () => {
    const { client } = serveur(422, '{"code":"categorie.inconnue","message":"Catégorie inconnue : « x »."}');
    expect(await client.changerCategorie("f1", "x")).toEqual({ ok: false, statut: 422, erreur: { code: "categorie.inconnue", message: "Catégorie inconnue : « x »." } });
  });
});

describe("état : catégories (DEB-Q218)", () => {
  const erreur = { code: "panne.technique", message: "Service momentanément indisponible ; réessayer." };

  it("aucune catégorie à l'ouverture", () => {
    expect(ETAT_INITIAL.categories).toEqual([]);
  });

  it("categories : liste gardée, rien d'autre ne change", () => {
    const avant: EtatDialogue = { ...ETAT_INITIAL, attente: true, erreur, message: "m" };
    expect(reduire(avant, { type: "categories", categories: sept })).toEqual({ ...avant, categories: sept });
  });

  it("categoriesEchec : erreur affichée, attente inchangée, liste inchangée", () => {
    const avant: EtatDialogue = { ...ETAT_INITIAL, attente: true };
    expect(reduire(avant, { type: "categoriesEchec", erreur })).toEqual({ ...avant, erreur });
  });

  it("une fiche reçue garde la liste", () => {
    const avant: EtatDialogue = { ...ETAT_INITIAL, categories: sept };
    expect(reduire(avant, { type: "fiche", fiche: classee }).categories).toBe(sept);
  });

  it.each<[string, Partial<EtatDialogue>, boolean]>([
    ["fiche absente (consultation en échec)", { fiche: null }, false],
    ["fiche arrivée, liste vide", { fiche: classee }, true],
    ["fiche arrivée, liste déjà chargée", { fiche: classee, categories: sept }, false],
  ])("categoriesAcharger : %s", (_nom, change, attendu) => {
    expect(categoriesAcharger({ ...ETAT_INITIAL, ...change })).toBe(attendu);
  });
});

describe("badgeCategorie (DEB-Q217)", () => {
  const avec = (classement: ClassementVue | null): FicheVue => ({ ...classee, classement });

  it.each<[string, ClassementVue | null, string, string]>([
    ["nette", { categorie: "materiel", libelle: "Matériel numérique", nette: true }, "Matériel numérique", "light"],
    ["à confirmer", { categorie: "materiel", libelle: "Matériel numérique", nette: false }, "Matériel numérique · à confirmer", "warning"],
    ["sans classement", null, "Sans catégorie", "secondary"],
    ["libellé du serveur, jamais d'une copie du catalogue", { categorie: "inconnue", libelle: "Autre libellé", nette: true }, "Autre libellé", "light"],
  ])("%s", (_nom, classement, texte, couleur) => {
    expect(badgeCategorie(avec(classement))).toEqual({ texte, couleur });
  });

  it("libellés fixes", () => {
    expect([SANS_CATEGORIE, INVITE_CHOISIR, INVITE_CONFIRMER]).toEqual(["Sans catégorie", "— Choisir —", "— Confirmer ou choisir —"]);
  });

  it("un seul endroit (lot X2) : badge et libellé de core/categorie.ts, communs avec la page Liste", () => {
    expect(SANS_CATEGORIE).toBe(categorie.SANS_CATEGORIE);
    expect(categorie.badgeClassement(null)).toEqual({ texte: "Sans catégorie", couleur: "secondary" });
    expect(categorie.badgeClassement({ categorie: "materiel", libelle: "Matériel numérique", nette: false })).toEqual({ texte: "Matériel numérique · à confirmer", couleur: "warning" });
  });
});

describe("choixCategorie (DEB-Q218)", () => {
  const options = sept.map((c) => ({ valeur: c.code, libelle: c.libelle }));
  const brouillon = (classement: ClassementVue | null, modifiable = true): FicheVue => ({ ...classee, statut: "Brouillon", modifiable, classement });
  const etat = (fiche: FicheVue | null, categories: readonly CategorieVue[] = sept): EtatDialogue => ({ ...ETAT_INITIAL, fiche, categories });
  const nette: ClassementVue = { categorie: "materiel", libelle: "Matériel numérique", nette: true };

  it.each<[string, EtatDialogue]>([
    ["fiche absente", etat(null)],
    ["fiche non modifiable (le Domaine décide)", etat(brouillon(nette, false))],
    ["catégories non chargées", etat(brouillon(nette), [])],
  ])("aucune liste : %s", (_nom, e) => {
    expect(choixCategorie(e)).toBeNull();
  });

  it("catégorie nette et connue : présélectionnée, sans invite", () => {
    expect(choixCategorie(etat(brouillon(nette)))).toEqual({ options, selection: "materiel" });
  });

  it("catégorie à confirmer : invite « confirmer » choisie, la catégorie proposée reste choisissable", () => {
    expect(choixCategorie(etat(brouillon({ ...nette, nette: false })))).toEqual({ options: [{ valeur: "", libelle: INVITE_CONFIRMER }, ...options], selection: "" });
  });

  it("sans classement : invite « choisir »", () => {
    expect(choixCategorie(etat(brouillon(null)))).toEqual({ options: [{ valeur: "", libelle: INVITE_CHOISIR }, ...options], selection: "" });
  });

  it("catégorie nette absente de la liste : invite « choisir », rien de deviné", () => {
    expect(choixCategorie(etat(brouillon({ categorie: "autre", libelle: "Autre", nette: true })))).toEqual({ options: [{ valeur: "", libelle: INVITE_CHOISIR }, ...options], selection: "" });
  });

  it("l'ordre est celui du serveur", () => {
    const inverse = [...sept].reverse();
    expect(choixCategorie(etat(brouillon(nette), inverse))?.options.map((o) => o.valeur)).toEqual(inverse.map((c) => c.code));
  });

  it("la liste reste montrée pendant une attente (désactivée par la coquille, actions().editer)", () => {
    expect(choixCategorie({ ...etat(brouillon(nette)), attente: true })).not.toBeNull();
  });
});
