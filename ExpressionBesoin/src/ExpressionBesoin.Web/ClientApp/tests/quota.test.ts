import { describe, expect, it } from "vitest";
import referenceQuota from "./contrats/quota-reference.json?raw";
import referencePanne from "./contrats/panne-quota-reference.json?raw";
import { creerClient, interpreter, type Recuperer } from "../src/core/api.ts";
import { ContratInvalide, lireQuota, lireTour, type QuotaVue } from "../src/core/contrats.ts";
import { ETAT_INITIAL, reduire, type EtatDialogue } from "../src/features/dialogue/etat.ts";
import { ALERTE_QUOTA, bandeauQuota, INTITULE_MODELE, INTITULE_QUOTA, milliers, QUOTA_INDISPONIBLE, quotaDe, relireQuotaApres, REQUETES, texteAxe, TOKENS } from "../src/features/dialogue/quota.ts";

// Lot K6 (plan-v4 §3.7 ; DEB-Q329, DEB-Q330, DEB-Q333, DEB-Q335, DEB-Q337, DEB-Q338) : reste du jour d'Albert sur la
// page Dialogue. Contrats lus sur les MÊMES octets que PointsQuotaTests et PannesAlbertApiTests (xUnit). Attendus des
// textes calculés par une réplique Python indépendante (hors dépôt, replique_k6.py : groupement des milliers par le
// format de Python), jamais recopiés de la sortie du code ; espace fine insécable écrite \u202f.

const OK: QuotaVue = { etat: "ok", requetes: { limite: 500, reste: 328 }, tokens: { limite: 2460000, reste: 2235695 }, alerte: false, modele: "modele-essai" };

describe("lireQuota sur la référence partagée", () => {
  it("quota-reference.json : état ok, deux axes, sans alerte", () => {
    expect(lireQuota(JSON.parse(referenceQuota))).toEqual(OK);
  });

  it("le fichier est compact, sans BOM ni fin de ligne (octets émis par le serveur)", () => {
    expect(referenceQuota.startsWith('{"etat":')).toBe(true);
    expect(referenceQuota.endsWith("}")).toBe(true);
  });
});

describe("lireQuota : formes admises (DEB-Q335)", () => {
  it.each([
    ["indisponible, modèle connu", { etat: "indisponible", requetes: null, tokens: null, alerte: false, modele: "gpt-oss-120b" }],
    ["sansQuota", { etat: "sansQuota", requetes: null, tokens: null, alerte: false, modele: null }],
    ["limite nulle (illimitée), reste inconnu", { etat: "ok", requetes: { limite: null, reste: null }, tokens: { limite: 128000, reste: null }, alerte: false, modele: null }],
    ["alerte levée par le serveur", { etat: "ok", requetes: { limite: 500, reste: 49 }, tokens: { limite: 2460000, reste: 0 }, alerte: true, modele: null }],
  ])("%s", (_nom, corps) => {
    expect(lireQuota(corps)).toEqual(corps);
  });
});

describe("lireQuota : tout écart lève, jamais deviné", () => {
  const corps = (modif: Record<string, unknown>) => ({ ...JSON.parse(referenceQuota), ...modif }) as unknown;
  it.each([
    ["pas un objet", [], "quota devait être un objet"],
    ["état inconnu", corps({ etat: "epuise" }), "quota.etat devait être l'une de ok, indisponible, sansQuota"],
    ["alerte absente", corps({ alerte: undefined }), "quota.alerte devait être un booléen"],
    ["modèle absent", corps({ modele: undefined }), "quota.modele devait être un texte"],
    ["modèle en nombre", corps({ modele: 4 }), "quota.modele devait être un texte"],
    ["axe absent", corps({ tokens: undefined }), "quota.tokens devait être un objet"],
    ["limite en texte", corps({ requetes: { limite: "500", reste: 328 } }), "quota.requetes.limite devait être un entier"],
    ["reste négatif", corps({ requetes: { limite: 500, reste: -1 } }), "quota.requetes.reste devait être un entier positif ou nul"],
    ["reste fractionnaire", corps({ tokens: { limite: 10, reste: 1.5 } }), "quota.tokens.reste devait être un entier"],
    ["ok sans requêtes", corps({ requetes: null }), "quota devait être complet (requetes et tokens) à l'état ok"],
    ["ok sans tokens", corps({ tokens: null }), "quota devait être complet (requetes et tokens) à l'état ok"],
    ["indisponible avec un axe", corps({ etat: "indisponible", tokens: null }), "quota devait être sans axes ni alerte à l'état indisponible"],
    ["sansQuota en alerte", { etat: "sansQuota", requetes: null, tokens: null, alerte: true, modele: null }, "quota devait être sans axes ni alerte à l'état sansQuota"],
  ])("%s", (_nom, valeur, message) => {
    expect(() => lireQuota(valeur)).toThrow(ContratInvalide);
    expect(() => lireQuota(valeur)).toThrow(`Contrat de l'API : ${message}.`);
  });
});

describe("milliers (espace fine insécable)", () => {
  it.each([
    [0, "0"],
    [7, "7"],
    [99, "99"],
    [100, "100"],
    [999, "999"],
    [1000, "1\u202f000"],
    [12345, "12\u202f345"],
    [328000, "328\u202f000"],
    [2235695, "2\u202f235\u202f695"],
    [2460000, "2\u202f460\u202f000"],
    [1000000000, "1\u202f000\u202f000\u202f000"],
  ])("%i → %j", (n, attendu) => {
    expect(milliers(n)).toBe(attendu);
  });
});

describe("texteAxe", () => {
  it.each([
    ["requêtes, reste connu", { limite: 500, reste: 328 }, REQUETES, "328 requêtes sur 500"],
    ["tokens, reste connu", { limite: 2460000, reste: 2235695 }, TOKENS, "2\u202f235\u202f695 tokens sur 2\u202f460\u202f000"],
    ["requêtes illimitées", { limite: null, reste: 12 }, REQUETES, "requêtes illimitées"],
    ["tokens illimités", { limite: null, reste: null }, TOKENS, "tokens illimités"],
    ["reste inconnu", { limite: 128000, reste: null }, TOKENS, "reste inconnu sur 128\u202f000 tokens"],
    ["épuisé", { limite: 500, reste: 0 }, REQUETES, "0 requêtes sur 500"],
  ] as const)("%s", (_nom, axe, unite, attendu) => {
    expect(texteAxe(axe, unite)).toBe(attendu);
  });
});

describe("bandeauQuota (DEB-Q329, DEB-Q330)", () => {
  it.each([
    ["référence", OK, "Modèle : modele-essai. Reste du jour d'Albert : 328 requêtes sur 500, 2\u202f235\u202f695 tokens sur 2\u202f460\u202f000.", false],
    [
      "alerte levée par le serveur",
      { ...OK, requetes: { limite: 500, reste: 49 }, alerte: true },
      "Modèle : modele-essai. Reste du jour d'Albert : 49 requêtes sur 500, 2\u202f235\u202f695 tokens sur 2\u202f460\u202f000.",
      true,
    ],
    [
      "illimité, reste inconnu",
      { etat: "ok", requetes: { limite: null, reste: null }, tokens: { limite: 128000, reste: null }, alerte: false, modele: null },
      "Reste du jour d'Albert : requêtes illimitées, reste inconnu sur 128\u202f000 tokens.",
      false,
    ],
    [
      "épuisé",
      { etat: "ok", requetes: { limite: 500, reste: 0 }, tokens: { limite: 2460000, reste: 0 }, alerte: true, modele: null },
      "Reste du jour d'Albert : 0 requêtes sur 500, 0 tokens sur 2\u202f460\u202f000.",
      true,
    ],
    ["indisponible, modèle inconnu", QUOTA_INDISPONIBLE, "Reste du jour d'Albert : indisponible.", false],
    ["indisponible, modèle connu (Albert en panne)", { ...QUOTA_INDISPONIBLE, modele: "gemma-4-31b-it" }, "Modèle : gemma-4-31b-it. Reste du jour d'Albert : indisponible.", false],
  ] as const)("%s", (_nom, quota, texte, alerte) => {
    expect(bandeauQuota(quota)).toEqual({ texte, alerte });
  });

  it("aucune alerte recalculée par le front (DEB-Q50) : 1 requête sur 500 sans alerte du serveur reste sans alerte", () => {
    expect(bandeauQuota({ ...OK, requetes: { limite: 500, reste: 1 } })?.alerte).toBe(false);
  });

  it("rien à montrer avant la première lecture ni pour un profil sans quota", () => {
    expect(bandeauQuota(null)).toBeNull();
    expect(bandeauQuota({ etat: "sansQuota", requetes: null, tokens: null, alerte: false, modele: null })).toBeNull();
  });

  it("intitulé et pastille", () => {
    expect([INTITULE_MODELE, INTITULE_QUOTA, ALERTE_QUOTA]).toEqual(["Modèle : ", "Reste du jour d'Albert : ", "Quota bas"]);
  });
});

describe("quotaDe : un échec de lecture vaut « indisponible » (DEB-Q338)", () => {
  it("succès : le quota reçu", () => {
    expect(quotaDe({ ok: true, valeur: OK })).toBe(OK);
  });

  it("échec : indisponible, sans alerte ni erreur", () => {
    expect(quotaDe({ ok: false, statut: 404, erreur: { code: "http.inattendu", message: "x" } })).toEqual({ etat: "indisponible", requetes: null, tokens: null, alerte: false, modele: null });
  });
});

describe("relireQuotaApres (DEB-Q329, DEB-Q337)", () => {
  it.each([
    ["tour réussi", "tour", true, true],
    ["tour refusé (panne d'Albert)", "refus", true, true],
    ["tour sur une fiche changée ailleurs (lot CE2)", "depassee", true, true],
    ["refus d'une autre action", "refus", false, false],
    ["autre action sur une fiche changée ailleurs", "depassee", false, false],
    ["fiche enregistrée", "fiche", false, false],
    ["transition relue", "relue", false, false],
    ["dictée (texte reçu)", "dicteeTexte", false, false],
    ["dictée en échec", "dicteeEchec", false, false],
    ["événement autre que tour ou refus, même lancé par un envoi", "fiche", true, false],
  ])("%s → %s", (_nom, type, envoiMessage, attendu) => {
    expect(relireQuotaApres({ type }, envoiMessage)).toBe(attendu);
  });
});

describe("état de la page : quota hors de l'attente et de l'erreur", () => {
  it("état initial : aucun quota lu", () => {
    expect(ETAT_INITIAL.quota).toBeNull();
  });

  it("quota reçu pendant un tour : attente, erreur et saisie inchangées", () => {
    const pendant: EtatDialogue = { ...ETAT_INITIAL, attente: true, message: "Mon besoin", erreur: { code: "a", message: "b" } };
    expect(reduire(pendant, { type: "quota", quota: OK })).toEqual({ ...pendant, quota: OK });
  });

  it("tour réussi ou refusé : quota gardé jusqu'à la relecture", () => {
    const avant: EtatDialogue = { ...ETAT_INITIAL, quota: OK };
    expect(reduire(avant, { type: "refus", erreur: { code: "panne.quota", message: "m" } }).quota).toBe(OK);
  });
});

describe("client : GET api/quota", () => {
  const recuperer = (statut: number, corps: string, appels: string[]): Recuperer => (url, init) => {
    appels.push(`${init.method ?? "GET"} ${url} ${JSON.stringify(init.headers)}`);
    return Promise.resolve(new Response(corps, { status: statut }));
  };

  it("adresse résolue contre la base, Accept JSON, corps lu par le contrat", async () => {
    const appels: string[] = [];
    const issue = await creerClient(recuperer(200, referenceQuota, appels), (c) => `/Demonstrateur/${c}`).quota();
    expect(issue).toEqual({ ok: true, valeur: OK });
    expect(appels).toEqual(['GET /Demonstrateur/api/quota {"Accept":"application/json"}']);
  });

  it("corps hors contrat : lève (la page le tient pour indisponible)", async () => {
    await expect(creerClient(recuperer(200, '{"etat":"ok"}', []), (c) => c).quota()).rejects.toThrow(ContratInvalide);
  });
});

describe("pannes d'Albert (DEB-Q333) : message du serveur affiché tel quel, brouillon intact", () => {
  it("panne-quota-reference.json : code et message seuls retenus (délai et remise à zéro ignorés, DEB-Q50)", async () => {
    const issue = await interpreter(new Response(referencePanne, { status: 503 }), lireTour);
    expect(issue).toEqual({
      ok: false,
      statut: 503,
      erreur: { code: "panne.quota", message: "Quota du jour d'Albert épuisé ; il sera rétabli vers 01:00 (heure de Paris)." },
    });
  });

  it.each([
    ["panne.saturation", "Le modèle d'Albert est saturé ; réessayer dans 7 s.", 7, null],
    ["panne.reseau", "Albert est injoignable (réseau ou proxy) ; réessayer.", null, null],
    ["panne.fournisseur", "Albert est en panne ; votre message est conservé, réessayez plus tard.", null, null],
    ["panne.technique", "Service momentanément indisponible ; réessayer.", null, null],
  ])("%s : corps à quatre champs lu, message tel quel", async (code, message, delaiSecondes, remiseAZero) => {
    const corps = JSON.stringify({ code, message, delaiSecondes, remiseAZero });
    expect(await interpreter(new Response(corps, { status: 503 }), lireTour)).toEqual({ ok: false, statut: 503, erreur: { code, message } });
  });

  it("tour refusé : message de l'agent et fiche gardés, erreur du serveur affichée", () => {
    const avant: EtatDialogue = { ...ETAT_INITIAL, attente: true, message: "La photocopieuse du 2e étage", brouillons: { besoin: "texte" } };
    const apres = reduire(avant, { type: "refus", erreur: { code: "panne.quota", message: "Quota" } });
    expect([apres.message, apres.brouillons, apres.attente, apres.erreur]).toEqual(["La photocopieuse du 2e étage", { besoin: "texte" }, false, { code: "panne.quota", message: "Quota" }]);
  });
});
