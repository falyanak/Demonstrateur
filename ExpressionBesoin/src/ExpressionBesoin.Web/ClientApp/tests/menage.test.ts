import { describe, expect, it } from "vitest";
import referenceMenage from "./contrats/menage-reference.json?raw";
import referenceDepot from "./contrats/depot-cas-reference.json?raw";
import { creerClient, type Recuperer } from "../src/core/api.ts";
import { ContratInvalide, lireDepotCas, lireMenage } from "../src/core/contrats.ts";
import {
  casExportables,
  depotOffert,
  focusMenage,
  LIBELLE_CAS,
  LIBELLE_DEPOT,
  LIBELLE_DEPOT_EN_COURS,
  LIBELLE_MENAGE,
  MENAGE_INITIAL,
  messageDepot,
  messageSupprimees,
  questionMenage,
  reduireMenage,
  vueCas,
  vueMenage,
  type EtatMenage,
  type EvenementMenage,
} from "../src/features/liste/menage.ts";

// Ménage des démonstrations (lot E3, DEB-Q148) : contrat, appel, transitions, modèle d'affichage, focus. Attendus écrits à
// la main d'après la règle (confirmation en deux temps, événement hors étape sans effet), jamais relevés sur le code.

const repos: EtatMenage = MENAGE_INITIAL;
const reposAvis: EtatMenage = { etape: "repos", avis: { texte: "2 fiches supprimées.", erreur: false } };
const confirmation: EtatMenage = { etape: "confirmation", nombre: 3 };
const envoi: EtatMenage = { etape: "envoi", nombre: 3 };

describe("contrat et appel du ménage", () => {
  it("référence partagée avec xUnit (PointsMenageTests) lue telle quelle", () => {
    expect(lireMenage(JSON.parse(referenceMenage))).toEqual({ supprimees: 3 });
  });

  it("zéro fiche supprimée : contrat respecté", () => {
    expect(lireMenage({ supprimees: 0 })).toEqual({ supprimees: 0 });
  });

  it.each([[null], [[]], [{}], [{ supprimees: "3" }], [{ supprimees: 1.5 }], [{ supprimees: -1 }]])("forme %j → ContratInvalide", (valeur) => {
    expect(() => lireMenage(valeur)).toThrow(ContratInvalide);
  });

  it("DELETE api/fiches résolu contre la base, sans corps, nombre lu", async () => {
    const appels: { url: string; init: RequestInit }[] = [];
    const recuperer: Recuperer = (url, init) => {
      appels.push({ url, init });
      return Promise.resolve(new Response(referenceMenage, { status: 200 }));
    };

    const issue = await creerClient(recuperer, (chemin) => `/base/${chemin}`).toutSupprimer();

    expect(issue).toEqual({ ok: true, valeur: { supprimees: 3 } });
    expect(appels).toEqual([{ url: "/base/api/fiches", init: { method: "DELETE", headers: { Accept: "application/json" } } }]);
  });

  it("urlCas : adresse du fichier des cas de sonde résolue contre la base, aucun appel (E3b)", () => {
    const appels: string[] = [];
    const client = creerClient((url) => {
      appels.push(url);
      return Promise.resolve(new Response("{}"));
    }, (chemin) => `/base/${chemin}`);

    expect(client.urlCas()).toBe("/base/api/fiches/cas");
    expect(appels).toEqual([]);
  });

  it("refus du serveur hors du poste : issue en échec, message du serveur", async () => {
    const corps = '{"code":"menage.indisponible","message":"Suppression des fiches indisponible."}';
    const recuperer: Recuperer = () => Promise.resolve(new Response(corps, { status: 422 }));

    const issue = await creerClient(recuperer, (chemin) => chemin).toutSupprimer();

    expect(issue).toEqual({ ok: false, statut: 422, erreur: { code: "menage.indisponible", message: "Suppression des fiches indisponible." } });
  });
});

describe("messages", () => {
  it.each([
    [0, "Aucune fiche à supprimer."],
    [1, "1 fiche supprimée."],
    [2, "2 fiches supprimées."],
    [21, "21 fiches supprimées."],
  ])("%i supprimée(s) → %s", (nombre, attendu) => {
    expect(messageSupprimees(nombre)).toBe(attendu);
  });

  it.each([
    [1, "Supprimer la fiche ? Dialogues et cycles de vie sont effacés, la numérotation repart de zéro ; exportez d'abord les cas de sonde."],
    [3, "Supprimer les 3 fiches ? Dialogues et cycles de vie sont effacés, la numérotation repart de zéro ; exportez d'abord les cas de sonde."],
  ])("question pour %i fiche(s)", (nombre, attendu) => {
    expect(questionMenage(nombre)).toBe(attendu);
  });
});

describe("reduireMenage : table de vérité", () => {
  const demander0: EvenementMenage = { type: "demander", nombre: 0 };
  const demander3: EvenementMenage = { type: "demander", nombre: 3 };
  const annuler: EvenementMenage = { type: "annuler" };
  const confirmer: EvenementMenage = { type: "confirmer" };
  const supprimees: EvenementMenage = { type: "supprimees", nombre: 3 };
  const echec: EvenementMenage = { type: "echec", message: "Le serveur ne répond pas." };
  const fini: EtatMenage = { etape: "repos", avis: { texte: "3 fiches supprimées.", erreur: false } };
  const rate: EtatMenage = { etape: "repos", avis: { texte: "Le serveur ne répond pas.", erreur: true } };

  it.each<[string, EtatMenage, EvenementMenage, EtatMenage]>([
    ["repos + demander (0 fiche) → inchangé", repos, demander0, repos],
    ["repos + demander (3) → confirmation", repos, demander3, confirmation],
    ["repos avec avis + demander (3) → confirmation, avis effacé", reposAvis, demander3, confirmation],
    ["repos + annuler → inchangé", repos, annuler, repos],
    ["repos + confirmer → inchangé (jamais d'envoi sans confirmation)", repos, confirmer, repos],
    ["repos + supprimees → inchangé", reposAvis, supprimees, reposAvis],
    ["repos + echec → inchangé", repos, echec, repos],
    ["confirmation + demander → inchangé", confirmation, demander3, confirmation],
    ["confirmation + annuler → repos sans avis", confirmation, annuler, repos],
    ["confirmation + confirmer → envoi, même nombre", confirmation, confirmer, envoi],
    ["confirmation + supprimees → inchangé", confirmation, supprimees, confirmation],
    ["confirmation + echec → inchangé", confirmation, echec, confirmation],
    ["envoi + demander → inchangé", envoi, demander3, envoi],
    ["envoi + annuler → inchangé (trop tard)", envoi, annuler, envoi],
    ["envoi + confirmer → inchangé (double clic)", envoi, confirmer, envoi],
    ["envoi + supprimees → repos, avis de réussite", envoi, supprimees, fini],
    ["envoi + echec → repos, avis d'erreur", envoi, echec, rate],
  ])("%s", (_, etat, evenement, attendu) => {
    expect(reduireMenage(etat, evenement)).toEqual(attendu);
  });

  it("le nombre supprimé vient du serveur, pas de la question", () => {
    expect(reduireMenage(envoi, { type: "supprimees", nombre: 1 })).toEqual({ etape: "repos", avis: { texte: "1 fiche supprimée.", erreur: false } });
  });
});

describe("vueMenage", () => {
  it.each<[string, number | null, boolean]>([
    ["liste en chargement", null, false],
    ["liste vide", 0, false],
    ["une fiche", 1, true],
    ["plusieurs fiches", 7, true],
  ])("repos, %s : bouton actif = %s, rien d'autre", (_, fiches, actif) => {
    expect(vueMenage(repos, fiches)).toEqual({
      demander: { texte: LIBELLE_MENAGE, actif },
      question: null,
      confirmer: null,
      annuler: null,
      avis: null,
    });
  });

  it("repos avec avis : l'avis reste affiché", () => {
    expect(vueMenage(reposAvis, 0).avis).toEqual({ texte: "2 fiches supprimées.", erreur: false });
  });

  it("confirmation : question, « Confirmer » et « Annuler » actifs, premier bouton inactif", () => {
    expect(vueMenage(confirmation, 3)).toEqual({
      demander: { texte: LIBELLE_MENAGE, actif: false },
      question: questionMenage(3),
      confirmer: { texte: "Confirmer la suppression", actif: true },
      annuler: { texte: "Annuler", actif: true },
      avis: null,
    });
  });

  it("envoi : tout inactif, « Suppression… »", () => {
    expect(vueMenage(envoi, 3)).toEqual({
      demander: { texte: LIBELLE_MENAGE, actif: false },
      question: questionMenage(3),
      confirmer: { texte: "Suppression…", actif: false },
      annuler: { texte: "Annuler", actif: false },
      avis: null,
    });
  });
});

describe("focusMenage", () => {
  it.each<[string, EtatMenage, EtatMenage, "annuler" | "demander" | null]>([
    ["ouverture de la confirmation → Annuler", repos, confirmation, "annuler"],
    ["annulation → premier bouton", confirmation, repos, "demander"],
    ["fin de l'envoi → premier bouton", envoi, reposAvis, "demander"],
    ["départ de l'envoi → aucun", confirmation, envoi, null],
    ["même étape → aucun", repos, reposAvis, null],
  ])("%s", (_, avant, apres, attendu) => {
    expect(focusMenage(avant, apres)).toBe(attendu);
  });
});

// Export des cas de sonde (lot E3e, DEB-Q183) : seulement quand la liste affichée compte une fiche validée. Attendus
// écrits d'après la règle.
describe("casExportables", () => {
  const validee = { telecharger: true };
  const autre = { telecharger: false };

  it.each<[string, readonly { telecharger: boolean }[], number]>([
    ["liste vide → 0", [], 0],
    ["aucune fiche validée → 0", [autre, autre], 0],
    ["une seule validée → 1", [validee], 1],
    ["validées mêlées aux autres → leur nombre", [autre, validee, autre, validee, validee], 3],
  ])("%s", (_, liste, attendu) => {
    expect(casExportables(liste)).toBe(attendu);
  });
});

describe("vueCas", () => {
  it.each<[string, number | null, boolean]>([
    ["liste non chargée → inactif", null, false],
    ["aucun cas → inactif (fichier vide évité)", 0, false],
    ["un cas → actif", 1, true],
    ["plusieurs cas → actif", 19, true],
  ])("%s", (_, cas, actif) => {
    expect(vueCas(cas)).toEqual({ texte: LIBELLE_CAS, actif });
  });

  it("libellé inchangé depuis E3b", () => {
    expect(LIBELLE_CAS).toBe("Exporter les cas de sonde");
  });
});

// Dépôt des cas de sonde dans leur dossier du poste (lot E8, DEB-Q185) : contrat, appel, offre, bouton, message. Attendus
// écrits d'après la règle.
describe("contrat et appel du dépôt des cas", () => {
  it("référence partagée avec xUnit (PointsDepotCasTests) lue telle quelle", () => {
    expect(lireDepotCas(JSON.parse(referenceDepot))).toEqual({ cas: 2, fichier: "cas-sonde-20261121-100000.json" });
  });

  it.each([
    [null],
    [[]],
    [{ cas: 2 }],
    [{ fichier: "x.json" }],
    [{ cas: "2", fichier: "x.json" }],
    [{ cas: 1.5, fichier: "x.json" }],
    [{ cas: -1, fichier: "x.json" }],
    [{ cas: 2, fichier: "" }],
    [{ cas: 2, fichier: 3 }],
  ])("forme %j → ContratInvalide", (valeur) => {
    expect(() => lireDepotCas(valeur)).toThrow(ContratInvalide);
  });

  it("POST api/fiches/cas/depot résolu contre la base, sans corps, issue lue", async () => {
    const appels: { url: string; init: RequestInit }[] = [];
    const recuperer: Recuperer = (url, init) => {
      appels.push({ url, init });
      return Promise.resolve(new Response(referenceDepot, { status: 200 }));
    };

    const issue = await creerClient(recuperer, (chemin) => `/base/${chemin}`).deposerCas();

    expect(issue).toEqual({ ok: true, valeur: { cas: 2, fichier: "cas-sonde-20261121-100000.json" } });
    expect(appels).toEqual([{ url: "/base/api/fiches/cas/depot", init: { method: "POST", headers: { Accept: "application/json" } } }]);
  });

  it("refus du serveur rendu tel quel", async () => {
    const corps = JSON.stringify({ code: "cas.depotIndisponible", message: "Dépôt indisponible." });
    const issue = await creerClient(() => Promise.resolve(new Response(corps, { status: 422 })), (chemin) => chemin).deposerCas();
    expect(issue).toEqual({ ok: false, statut: 422, erreur: { code: "cas.depotIndisponible", message: "Dépôt indisponible." } });
  });
});

describe("depotOffert", () => {
  it.each<[string | undefined, boolean]>([
    ["oui", true],
    ["non", false],
    ["", false],
    ["Oui", false],
    [undefined, false],
  ])("%j → %s", (attribut, attendu) => {
    expect(depotOffert(attribut)).toBe(attendu);
  });
});

describe("vueCas avec dépôt (lot E8)", () => {
  it.each<[string, number | null, boolean, boolean, string, boolean]>([
    ["dépôt, cas présents → « Déposer », actif", 2, true, false, LIBELLE_DEPOT, true],
    ["dépôt, aucun cas → « Déposer », inactif", 0, true, false, LIBELLE_DEPOT, false],
    ["dépôt, liste non chargée → inactif", null, true, false, LIBELLE_DEPOT, false],
    ["dépôt en cours → « Dépôt… », inactif", 2, true, true, LIBELLE_DEPOT_EN_COURS, false],
    ["sans dépôt → lien d'export d'E3e", 2, false, false, LIBELLE_CAS, true],
  ])("%s", (_, cas, depot, enCours, texte, actif) => {
    expect(vueCas(cas, depot, enCours)).toEqual({ texte, actif });
  });

  it("libellés", () => {
    expect([LIBELLE_DEPOT, LIBELLE_DEPOT_EN_COURS]).toEqual(["Déposer les cas de sonde", "Dépôt…"]);
  });
});

describe("messageDepot", () => {
  it.each<[number, string]>([
    [1, "1 cas déposé dans cas-sonde-20261121-100000.json."],
    [2, "2 cas déposés dans cas-sonde-20261121-100000.json."],
    [0, "0 cas déposés dans cas-sonde-20261121-100000.json."],
  ])("%i cas", (cas, attendu) => {
    expect(messageDepot({ cas, fichier: "cas-sonde-20261121-100000.json" })).toBe(attendu);
  });
});
