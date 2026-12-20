import { describe, expect, it } from "vitest";
import referenceStatistiques from "./contrats/statistiques-reference.json?raw";
import { creerClient, erreurInattendue, type Recuperer } from "../src/core/api.ts";
import { ContratInvalide, ENTREES_CATEGORIE, lireStatistiques, type StatistiquesVue } from "../src/core/contrats.ts";
import { largeurBarre, precisionTemps, SANS_TEMPS, STATISTIQUES_INDISPONIBLES, vueDe, vueGraphiques } from "../src/features/liste/graphiques.ts";

// Lot GR2 (DEB-Q361, DEB-Q362, DEB-Q366, DEB-Q367) : statistiques de la page Liste, comptées par le serveur (lot GR1),
// lues strictement et mises en forme par le front. Attendus calculés par une réplique Python indépendante (hors dépôt,
// `replique_gr2.py` : fractions exactes, moitié vers le haut), jamais recopiés de la sortie du code.

type Json = Record<string, unknown>;

/** Référence relue, retouchée par `retouche` (copie profonde : la référence n'est jamais modifiée). */
function variante(retouche: (o: Json) => void): unknown {
  const o = JSON.parse(referenceStatistiques) as Json;
  retouche(o);
  return o;
}

function entree(o: Json, cle: "parStatut" | "parCategorie", rang: number): Json {
  return (o[cle] as Json[])[rang] as Json;
}

const STATISTIQUES_REFERENCE: StatistiquesVue = {
  total: 16,
  brouillons: 5,
  terminees: 7,
  parStatut: [
    { statut: "Brouillon", nombre: 5 },
    { statut: "Soumise", nombre: 2 },
    { statut: "Validee", nombre: 6 },
    { statut: "ACompleter", nombre: 2 },
    { statut: "Refusee", nombre: 1 },
  ],
  parCategorie: [
    { categorie: "assistancePoste", libelle: "Assistance au poste", nombre: 3 },
    { categorie: "comptesAcces", libelle: "Comptes et accès", nombre: 1 },
    { categorie: "materiel", libelle: "Matériel numérique", nombre: 4 },
    { categorie: "applications", libelle: "Applications", nombre: 0 },
    { categorie: "reseauTelephonie", libelle: "Réseau et téléphonie", nombre: 2 },
    { categorie: "exploitation", libelle: "Exploitation", nombre: 1 },
    { categorie: "developpement", libelle: "Développement", nombre: 3 },
    { categorie: null, libelle: null, nombre: 2 },
  ],
  tempsMoyenValideesMs: 41250,
  valideesMesurees: 6,
};

describe("lireStatistiques (DEB-Q361)", () => {
  it("statistiques-reference.json : mêmes octets que FicheVueTests (xUnit), compact, sans BOM ni fin de ligne", () => {
    expect(new TextEncoder().encode(referenceStatistiques).length).toBe(824);
    expect(referenceStatistiques.charCodeAt(0)).not.toBe(0xfeff);
    expect(referenceStatistiques.endsWith("}")).toBe(true);
    expect(lireStatistiques(JSON.parse(referenceStatistiques))).toEqual(STATISTIQUES_REFERENCE);
  });

  it("huit entrées de catégorie : les sept du catalogue, puis les fiches sans classement", () => {
    expect(ENTREES_CATEGORIE).toBe(8);
  });

  it("aucune validée mesurée : temps moyen nul ; base vide lue sans erreur", () => {
    const vide = variante((o) => {
      for (const cle of ["total", "brouillons", "terminees", "valideesMesurees"]) o[cle] = 0;
      for (const c of [...(o["parStatut"] as Json[]), ...(o["parCategorie"] as Json[])]) c["nombre"] = 0;
      o["tempsMoyenValideesMs"] = null;
    });
    const lu = lireStatistiques(vide);
    expect(lu.tempsMoyenValideesMs).toBeNull();
    expect(lu.valideesMesurees).toBe(0);
    expect(lu.total).toBe(0);
  });

  it("temps moyen de 0 ms : un 0 réel, lu tel quel (DEB-Q362)", () => {
    expect(lireStatistiques(variante((o) => { o["tempsMoyenValideesMs"] = 0; })).tempsMoyenValideesMs).toBe(0);
  });

  it("validées mesurées égales aux validées : accepté (borne)", () => {
    expect(lireStatistiques(variante((o) => { o["valideesMesurees"] = 6; })).valideesMesurees).toBe(6);
  });

  it.each<[string, (o: Json) => void, string]>([
    ["un tableau", (o) => { delete o["total"]; }, "statistiques devait être de champs total, brouillons, terminees, parStatut, parCategorie, tempsMoyenValideesMs, valideesMesurees, dans cet ordre"],
    ["champ en plus", (o) => { o["moyenne"] = 1; }, "statistiques devait être de champs"],
    ["champs dans un autre ordre", (o) => { const total = o["total"]; delete o["total"]; o["total"] = total; }, "statistiques devait être de champs"],
    ["total en texte", (o) => { o["total"] = "16"; }, "statistiques.total devait être un entier"],
    ["total décimal", (o) => { o["total"] = 16.5; }, "statistiques.total devait être un entier"],
    ["total nul", (o) => { o["total"] = null; }, "statistiques.total devait être un entier"],
    ["brouillons négatifs", (o) => { o["brouillons"] = -1; }, "statistiques.brouillons devait être un entier positif ou nul"],
    ["terminées négatives", (o) => { o["terminees"] = -1; }, "statistiques.terminees devait être un entier positif ou nul"],
    ["parStatut objet", (o) => { o["parStatut"] = {}; }, "statistiques.parStatut devait être un tableau de 5 entrées"],
    ["quatre statuts", (o) => { (o["parStatut"] as Json[]).pop(); }, "statistiques.parStatut devait être un tableau de 5 entrées"],
    ["six statuts", (o) => { (o["parStatut"] as Json[]).push({ statut: "Archivee", nombre: 0 }); }, "statistiques.parStatut devait être un tableau de 5 entrées"],
    ["statuts dans un autre ordre", (o) => { (o["parStatut"] as Json[]).reverse(); }, "statistiques.parStatut[0].statut devait être Brouillon"],
    ["statut inconnu", (o) => { entree(o, "parStatut", 4)["statut"] = "Archivee"; }, "statistiques.parStatut[4].statut devait être Refusee"],
    ["entrée de statut nulle", (o) => { (o["parStatut"] as unknown[])[1] = null; }, "statistiques.parStatut[1] devait être un objet"],
    ["entrée de statut sans nombre", (o) => { delete entree(o, "parStatut", 2)["nombre"]; }, "statistiques.parStatut[2] devait être de champs statut, nombre, dans cet ordre"],
    ["nombre d'un statut négatif", (o) => { entree(o, "parStatut", 3)["nombre"] = -2; }, "statistiques.parStatut[3].nombre devait être un entier positif ou nul"],
    ["sept entrées de catégorie", (o) => { (o["parCategorie"] as Json[]).pop(); }, "statistiques.parCategorie devait être un tableau de 8 entrées"],
    ["neuf entrées de catégorie", (o) => { (o["parCategorie"] as Json[]).push({ categorie: null, libelle: null, nombre: 0 }); }, "statistiques.parCategorie devait être un tableau de 8 entrées"],
    ["catégorie nulle avant la dernière", (o) => { entree(o, "parCategorie", 6)["categorie"] = null; }, "statistiques.parCategorie[6].categorie devait être un texte"],
    ["libellé nul avant la dernière", (o) => { entree(o, "parCategorie", 0)["libelle"] = null; }, "statistiques.parCategorie[0].libelle devait être un texte"],
    ["libellé vide", (o) => { entree(o, "parCategorie", 2)["libelle"] = ""; }, "statistiques.parCategorie[2].libelle devait être un texte non vide"],
    ["code vide", (o) => { entree(o, "parCategorie", 1)["categorie"] = ""; }, "statistiques.parCategorie[1].categorie devait être un texte non vide"],
    ["dernière entrée avec une catégorie", (o) => { entree(o, "parCategorie", 7)["categorie"] = "autre"; }, "statistiques.parCategorie[7] devait être sans catégorie ni libellé (fiches sans classement)"],
    ["dernière entrée avec un libellé", (o) => { entree(o, "parCategorie", 7)["libelle"] = "Sans catégorie"; }, "statistiques.parCategorie[7] devait être sans catégorie ni libellé (fiches sans classement)"],
    ["entrée de catégorie aux champs dans un autre ordre", (o) => { (o["parCategorie"] as Json[])[3] = { libelle: "Applications", categorie: "applications", nombre: 0 }; }, "statistiques.parCategorie[3] devait être de champs categorie, libelle, nombre, dans cet ordre"],
    ["nombre d'une catégorie décimal", (o) => { entree(o, "parCategorie", 5)["nombre"] = 0.5; }, "statistiques.parCategorie[5].nombre devait être un entier"],
    ["temps moyen négatif", (o) => { o["tempsMoyenValideesMs"] = -1; }, "statistiques.tempsMoyenValideesMs devait être un entier positif ou nul"],
    ["temps moyen en texte", (o) => { o["tempsMoyenValideesMs"] = "41250"; }, "statistiques.tempsMoyenValideesMs devait être un entier"],
    ["temps moyen nul avec des validées mesurées", (o) => { o["tempsMoyenValideesMs"] = null; }, "statistiques.tempsMoyenValideesMs devait être nul si et seulement si aucune validée n'est mesurée"],
    ["temps moyen sans validée mesurée", (o) => { o["valideesMesurees"] = 0; }, "statistiques.tempsMoyenValideesMs devait être nul si et seulement si aucune validée n'est mesurée"],
    ["validées mesurées négatives", (o) => { o["valideesMesurees"] = -1; }, "statistiques.valideesMesurees devait être un entier positif ou nul"],
    ["plus de validées mesurées que de validées", (o) => { o["valideesMesurees"] = 7; }, "statistiques.valideesMesurees devait être au plus le nombre de validées"],
  ])("%s → ContratInvalide", (_cas, retouche, message) => {
    const valeur = variante(retouche);
    expect(() => lireStatistiques(valeur)).toThrow(ContratInvalide);
    expect(() => lireStatistiques(valeur)).toThrow(message);
  });

  it.each([null, [], "statistiques", 16])("corps %j → « statistiques devait être un objet »", (valeur) => {
    expect(() => lireStatistiques(valeur)).toThrow("statistiques devait être un objet");
  });
});

describe("client : statistiques() (DEB-Q367)", () => {
  function serveur(statut: number, corps: string): { recuperer: Recuperer; appels: { url: string; init: RequestInit }[] } {
    const appels: { url: string; init: RequestInit }[] = [];
    const recuperer: Recuperer = (url, init) => {
      appels.push({ url, init });
      return Promise.resolve(new Response(corps === "" ? null : corps, { status: statut }));
    };
    return { recuperer, appels };
  }
  const resoudre = (chemin: string) => `/base/${chemin}`;

  it("GET api/fiches/statistiques résolu contre la base (Url.resolve), lu par le contrat", async () => {
    const { recuperer, appels } = serveur(200, referenceStatistiques);
    expect(await creerClient(recuperer, resoudre).statistiques()).toEqual({ ok: true, valeur: STATISTIQUES_REFERENCE });
    expect(appels).toEqual([{ url: "/base/api/fiches/statistiques", init: { headers: { Accept: "application/json" } } }]);
  });

  it("échec HTTP : issue en échec, jamais levée", async () => {
    const { recuperer } = serveur(500, "<html>erreur</html>");
    expect(await creerClient(recuperer, resoudre).statistiques()).toEqual({ ok: false, statut: 500, erreur: erreurInattendue(500) });
  });

  it("succès hors contrat : lève ContratInvalide (rendu « indisponible » par la page)", async () => {
    const { recuperer } = serveur(200, "[]");
    await expect(creerClient(recuperer, resoudre).statistiques()).rejects.toThrow(ContratInvalide);
  });
});

describe("largeurBarre (DEB-Q366)", () => {
  it.each([
    [0, 0, "0.0%"],
    [3, 0, "0.0%"],
    [0, 5, "0.0%"],
    [1, 3, "33.3%"],
    [2, 3, "66.7%"],
    [1, 6, "16.7%"],
    [5, 6, "83.3%"],
    [1, 8, "12.5%"],
    [1, 16, "6.3%"],
    [1, 7, "14.3%"],
    [1, 2000, "0.1%"],
    [1, 2001, "0.0%"],
    [7, 7, "100.0%"],
    [999, 1000, "99.9%"],
    [9995, 10000, "100.0%"],
    [9994, 10000, "99.9%"],
    [41, 48, "85.4%"],
  ])("%i sur un maximum de %i → %s", (nombre, maximum, attendu) => {
    expect(largeurBarre(nombre, maximum)).toBe(attendu);
  });
});

describe("precisionTemps (DEB-Q362)", () => {
  it.each([
    [0, 0, "aucune fiche validée"],
    [0, 3, "0 validée mesurée sur 3"],
    [1, 1, "1 validée mesurée sur 1"],
    [1, 7, "1 validée mesurée sur 7"],
    [6, 7, "6 validées mesurées sur 7"],
    [2, 2, "2 validées mesurées sur 2"],
    [1234, 5678, "1\u202f234 validées mesurées sur 5\u202f678"],
  ])("%i mesurées sur %i validées → « %s »", (mesurees, validees, attendu) => {
    expect(precisionTemps(mesurees, validees)).toBe(attendu);
  });
});

describe("vueGraphiques", () => {
  it("référence : chiffres, statuts (libellés du front), catégories (libellés du serveur, « Sans catégorie »)", () => {
    expect(vueGraphiques(STATISTIQUES_REFERENCE)).toEqual({
      tuiles: [
        { libelle: "Fiches", valeur: "16", detail: null },
        { libelle: "Brouillons", valeur: "5", detail: null },
        { libelle: "Terminées", valeur: "7", detail: "validées ou refusées" },
        { libelle: "Temps moyen de l'assistant", valeur: "41,3 s", detail: "6 validées mesurées sur 6" },
      ],
      graphiques: [
        {
          titre: "Fiches par statut",
          entete: "Statut",
          barres: [
            { libelle: "Brouillon", nombre: "5", largeur: "83.3%" },
            { libelle: "Soumise", nombre: "2", largeur: "33.3%" },
            { libelle: "Validée", nombre: "6", largeur: "100.0%" },
            { libelle: "À compléter", nombre: "2", largeur: "33.3%" },
            { libelle: "Refusée", nombre: "1", largeur: "16.7%" },
          ],
        },
        {
          titre: "Fiches par catégorie",
          entete: "Catégorie",
          barres: [
            { libelle: "Assistance au poste", nombre: "3", largeur: "75.0%" },
            { libelle: "Comptes et accès", nombre: "1", largeur: "25.0%" },
            { libelle: "Matériel numérique", nombre: "4", largeur: "100.0%" },
            { libelle: "Applications", nombre: "0", largeur: "0.0%" },
            { libelle: "Réseau et téléphonie", nombre: "2", largeur: "50.0%" },
            { libelle: "Exploitation", nombre: "1", largeur: "25.0%" },
            { libelle: "Développement", nombre: "3", largeur: "75.0%" },
            { libelle: "Sans catégorie", nombre: "2", largeur: "50.0%" },
          ],
        },
      ],
    });
  });

  it("aucune validée mesurée : « — » ; validées lues dans parStatut, jamais recomptées", () => {
    const tuile = vueGraphiques({ ...STATISTIQUES_REFERENCE, tempsMoyenValideesMs: null, valideesMesurees: 0 }).tuiles[3];
    expect(tuile).toEqual({ libelle: "Temps moyen de l'assistant", valeur: SANS_TEMPS, detail: "0 validée mesurée sur 6" });
    expect(SANS_TEMPS).toBe("—");
  });

  it("temps moyen au-delà d'une minute : même mise en forme que la colonne (core/duree.ts, DEB-Q359)", () => {
    expect(vueGraphiques({ ...STATISTIQUES_REFERENCE, tempsMoyenValideesMs: 125049 }).tuiles[3]?.valeur).toBe("2 min 05 s");
  });

  it("temps moyen de 0 ms : « 0,0 s », un 0 réel distinct de « — »", () => {
    expect(vueGraphiques({ ...STATISTIQUES_REFERENCE, tempsMoyenValideesMs: 0 }).tuiles[3]?.valeur).toBe("0,0 s");
  });

  it("base vide : nombres à 0, toutes les barres à 0.0 %, « aucune fiche validée »", () => {
    const vide: StatistiquesVue = {
      ...STATISTIQUES_REFERENCE,
      total: 0,
      brouillons: 0,
      terminees: 0,
      parStatut: STATISTIQUES_REFERENCE.parStatut.map((c) => ({ ...c, nombre: 0 })),
      parCategorie: STATISTIQUES_REFERENCE.parCategorie.map((c) => ({ ...c, nombre: 0 })),
      tempsMoyenValideesMs: null,
      valideesMesurees: 0,
    };
    const vue = vueGraphiques(vide);
    expect(vue.tuiles.map((t) => t.valeur)).toEqual(["0", "0", "0", "—"]);
    expect(vue.tuiles[3]?.detail).toBe("aucune fiche validée");
    expect(vue.graphiques.flatMap((g) => g.barres.map((b) => b.largeur))).toEqual(Array<string>(13).fill("0.0%"));
  });

  it("chaque graphique a SON maximum : une barre à 100 % dans chacun", () => {
    const vue = vueGraphiques({ ...STATISTIQUES_REFERENCE, parStatut: STATISTIQUES_REFERENCE.parStatut.map((c) => ({ ...c, nombre: c.nombre * 100 })) });
    expect(vue.graphiques.map((g) => g.barres.filter((b) => b.largeur === "100.0%").map((b) => b.libelle))).toEqual([["Validée"], ["Matériel numérique"]]);
    expect(vue.graphiques[0]?.barres.map((b) => b.nombre)).toEqual(["500", "200", "600", "200", "100"]);
  });

  it("milliers à la française dans les chiffres et les barres", () => {
    const vue = vueGraphiques({ ...STATISTIQUES_REFERENCE, total: 12345, parStatut: [{ statut: "Brouillon", nombre: 1500 }, ...STATISTIQUES_REFERENCE.parStatut.slice(1)] });
    expect(vue.tuiles[0]?.valeur).toBe("12\u202f345");
    expect(vue.graphiques[0]?.barres[0]).toEqual({ libelle: "Brouillon", nombre: "1\u202f500", largeur: "100.0%" });
  });
});

describe("vueDe (DEB-Q367)", () => {
  it("succès → vue ; échec (statut, panne) → null, rendu « Statistiques indisponibles »", () => {
    expect(vueDe({ ok: true, valeur: STATISTIQUES_REFERENCE })).toEqual(vueGraphiques(STATISTIQUES_REFERENCE));
    expect(vueDe({ ok: false, statut: 503, erreur: { code: "panne.technique", message: "Indisponible." } })).toBeNull();
    expect(STATISTIQUES_INDISPONIBLES).toBe("Statistiques indisponibles");
  });
});
