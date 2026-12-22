import { describe, expect, it } from "vitest";
import referenceFiche from "./contrats/fiche-reference.json?raw";
import referenceDocuments from "./contrats/fiche-documents-reference.json?raw";
import referenceLimites from "./contrats/limites-documents-reference.json?raw";
import referenceMention from "./contrats/mention-documents-reference.json?raw";
import referenceTour from "./contrats/tour-reference.json?raw";
import { lireFiche, lireLimitesDocuments, lireTour, type FicheVue, type LimitesDocumentsVue, type TourVue } from "../src/core/contrats.ts";
import {
  documentsEnAttente,
  documentsOfferts,
  ecarts,
  formatDe,
  limitesAcharger,
  mention,
  peutEnvoyerDocuments,
  peutJoindre,
  poids,
  texteLimites,
} from "../src/features/dialogue/documents.ts";
import { CIBLE_MESSAGE } from "../src/features/dialogue/dictee.ts";
import { commencer, ETAT_INITIAL, focusApres, reduire, type EtatDialogue, type LigneDialogue } from "../src/features/dialogue/etat.ts";
import { milliers, relireQuotaApres } from "../src/features/dialogue/quota.ts";
import { peutEnvoyerMessage } from "../src/features/dialogue/vue.ts";

// Lot PJ3 (DEB-Q405 à DEB-Q407, DEB-Q411 à DEB-Q414) : documents joints côté page. Poids et mention attendus calculés par
// une réplique Python indépendante ; limites de DEB-Q378.

const LIMITES: LimitesDocumentsVue = lireLimitesDocuments(JSON.parse(referenceLimites));
const fichier = (name: string, size: number) => ({ name, size });
const vrai = (nom: string, octets = 3): File => new File([new Uint8Array(octets)], nom);
const brouillon: FicheVue = { ...lireFiche(JSON.parse(referenceFiche)), statut: "Brouillon", modifiable: true };
const LIGNE: LigneDialogue = { auteur: "IA", texte: "Bonjour", horsPerimetre: false, ecartees: 0, dureeMs: null };
const OUVERTE: EtatDialogue = { ...ETAT_INITIAL, fiche: brouillon, limites: LIMITES };
const tour: TourVue = { ...lireTour(JSON.parse(referenceTour)), fiche: lireFiche(JSON.parse(referenceDocuments)) };

describe("mention (DEB-Q405)", () => {
  it("mention-documents-reference.json : même texte que le serveur (FicheVueTests)", () => {
    const attendu = (JSON.parse(referenceMention) as { mention: string }).mention;
    expect(mention(lireFiche(JSON.parse(referenceDocuments)).documents ?? [])).toBe(attendu);
    expect(attendu).toBe("Document joint : compte-rendu réunion.docx (5\u00a0822 caractères)\nDocument joint : notes.txt (1\u00a0203 caractères)");
  });

  it("sous mille : aucun séparateur ; sans document : vide", () => {
    expect(mention([{ nom: "a.md", format: "md", octets: 12, caracteres: 999 }])).toBe("Document joint : a.md (999 caractères)");
    expect(mention([])).toBe("");
  });

  it("le séparateur du quota reste l'espace fine", () => {
    expect(milliers(2235695)).toBe("2\u202f235\u202f695");
  });
});

describe("poids", () => {
  it.each([
    [0, "0 octet"],
    [1, "1 octet"],
    [2, "2 octets"],
    [1023, "1023 octets"],
    [1024, "1 Ko"],
    [1025, "1,1 Ko"],
    [1126, "1,1 Ko"],
    [1127, "1,2 Ko"],
    [16384, "16 Ko"],
    [16385, "16,1 Ko"],
    [37008, "36,2 Ko"],
    [131072, "128 Ko"],
    [131073, "128,1 Ko"],
    [1048575, "1024 Ko"],
    [1048576, "1 Mo"],
    [1048577, "1,1 Mo"],
    [1572864, "1,5 Mo"],
  ])("%i → %s", (octets, attendu) => {
    expect(poids(octets)).toBe(attendu);
  });
});

describe("formatDe", () => {
  it.each([
    ["a.txt", "txt"],
    ["A.TXT", "txt"],
    ["notes.v2.Md", "md"],
    ["b.docx", "docx"],
    [".md", "md"],
    ["b.pdf", null],
    ["b.doc", null],
    ["docx", null],
    ["a.", null],
    ["", null],
  ])("%s → %s", (nom, attendu) => {
    expect(formatDe(nom)).toBe(attendu);
  });
});

describe("texteLimites", () => {
  it("réglages de DEB-Q378", () => {
    expect(texteLimites(LIMITES)).toBe("3 fichiers au plus, 6\u202f000 caractères en tout ; txt (16 Ko), md (16 Ko) ou docx (128 Ko). PDF non accepté pour l'instant.");
  });

  it("un seul fichier ; chaque plafond à sa place", () => {
    expect(texteLimites({ octetsMaxEnvoi: 9, caracteresMax: 500, fichiersMax: 1, octetsMaxParFormat: { txt: 1024, md: 2048, docx: 3072 } })).toBe(
      "1 fichier, 500 caractères en tout ; txt (1 Ko), md (2 Ko) ou docx (3 Ko). PDF non accepté pour l'instant.",
    );
  });
});

describe("ecarts : vérification de confort (DEB-Q407)", () => {
  it.each([
    ["aucun fichier", [], []],
    ["aux plafonds exacts", [fichier("a.txt", 16384), fichier("b.md", 16384), fichier("c.docx", 131072)], []],
    ["quatre fichiers", [fichier("a.txt", 1), fichier("b.txt", 1), fichier("c.txt", 1), fichier("d.txt", 1)], ["4 fichiers joints pour 3 au plus."]],
    ["docx nommé .txt ou .md : laissé au serveur jusqu'au plafond du docx (DEB-Q418)", [fichier("a.txt", 39117), fichier("b.md", 131072)], []],
    ["txt au-delà de tout format", [fichier("a.TXT", 131073)], ["a.TXT : 128,1 Ko pour 16 Ko au plus (txt)."]],
    ["md au-delà de tout format", [fichier("a.md", 204800)], ["a.md : 200 Ko pour 16 Ko au plus (md)."]],
    ["docx au-delà", [fichier("a.docx", 131073)], ["a.docx : 128,1 Ko pour 128 Ko au plus (docx)."]],
    ["format inconnu : laissé au serveur", [fichier("a.pdf", 300000)], []],
    ["total au plafond", [fichier("a.pdf", 1048576)], []],
    ["total au-delà, réparti", [fichier("a.pdf", 1048576), fichier("b.pdf", 1)], ["1,1 Mo en tout pour 1 Mo au plus."]],
    ["deux écarts, dans l'ordre", [fichier("a.docx", 1048576), fichier("b.md", 131073)], ["1,2 Mo en tout pour 1 Mo au plus.", "a.docx : 1 Mo pour 128 Ko au plus (docx).", "b.md : 128,1 Ko pour 16 Ko au plus (md)."]],
  ])("%s", (_cas, fichiers, attendu) => {
    expect(ecarts(fichiers, LIMITES)).toEqual(attendu);
  });

  it("limites inconnues : aucun écart (DEB-Q414)", () => {
    expect(ecarts([fichier("a.txt", 5000000)], null)).toEqual([]);
  });
});

describe("droits de la zone (DEB-Q411, DEB-Q412)", () => {
  const f = [vrai("a.txt")];
  // offerts, joindre, envoyer les documents, documents en attente, envoyer le message
  it.each<[string, EtatDialogue, boolean[]]>([
    ["fiche pas encore chargée", ETAT_INITIAL, [false, false, false, false, false]],
    ["brouillon sans échange", OUVERTE, [true, true, false, false, true]],
    ["fichier listé : le message attend", { ...OUVERTE, fichiers: f }, [true, true, true, true, false]],
    ["limites inconnues : l'envoi reste possible", { ...OUVERTE, fichiers: f, limites: null }, [true, true, true, true, false]],
    ["écart connu : envoi fermé", { ...OUVERTE, fichiers: [vrai("a.txt", 131073)] }, [true, true, false, true, false]],
    ["requête en cours : zone montrée, tout fermé", { ...OUVERTE, fichiers: f, attente: true }, [true, false, false, true, false]],
    ["conversation commencée", { ...OUVERTE, conversation: [LIGNE] }, [false, false, false, false, true]],
    ["conversation commencée : une liste restée ne bloque pas le message", { ...OUVERTE, conversation: [LIGNE], fichiers: f }, [false, false, false, false, true]],
    ["fiche non modifiable", { ...OUVERTE, fiche: { ...brouillon, modifiable: false }, fichiers: f }, [false, false, false, false, false]],
  ])("%s", (_cas, etat, attendu) => {
    expect([documentsOfferts(etat), peutJoindre(etat), peutEnvoyerDocuments(etat), documentsEnAttente(etat), peutEnvoyerMessage(etat)]).toEqual(attendu);
  });

  it("limites à charger : zone montrée et limites inconnues", () => {
    expect([limitesAcharger({ ...OUVERTE, limites: null }), limitesAcharger(OUVERTE), limitesAcharger(ETAT_INITIAL), limitesAcharger({ ...OUVERTE, limites: null, conversation: [LIGNE] })]).toEqual([true, false, false, false]);
  });
});

describe("reduire : liste des fichiers (DEB-Q406, DEB-Q413)", () => {
  const [a, b, c] = [vrai("a.txt"), vrai("b.md"), vrai("c.docx")];
  const erreur = { code: "document.tropLong", message: "trop long" };

  it("ajouts à la suite, erreur précédente effacée", () => {
    const etat = reduire({ ...OUVERTE, fichiers: [a], erreur }, { type: "fichiersAjoutes", fichiers: [b, c] });
    expect(etat).toEqual({ ...OUVERTE, fichiers: [a, b, c], erreur: null });
  });

  it("retrait par rang : homonymes distingués, erreur effacée", () => {
    const etat = reduire({ ...OUVERTE, fichiers: [a, b, a], erreur }, { type: "fichierRetire", rang: 2 });
    expect(etat.fichiers).toEqual([a, b]);
    expect(etat.erreur).toBeNull();
    expect(reduire({ ...OUVERTE, fichiers: [a, b] }, { type: "fichierRetire", rang: 0 }).fichiers[0]).toBe(b);
  });

  it("requête en cours : ni ajout ni retrait", () => {
    const avant = { ...OUVERTE, fichiers: [a], attente: true };
    expect(reduire(avant, { type: "fichiersAjoutes", fichiers: [b] })).toBe(avant);
    expect(reduire(avant, { type: "fichierRetire", rang: 0 })).toBe(avant);
  });

  it("refus ou panne : liste et message gardés, attente finie", () => {
    const avant = { ...OUVERTE, fichiers: [a, b], message: "m", attente: true, lecture: true };
    expect(reduire(avant, { type: "refus", erreur })).toEqual({ ...avant, attente: false, erreur });
  });

  it("limites reçues : rien d'autre ne change", () => {
    const avant = { ...OUVERTE, limites: null, message: "m", fichiers: [a] };
    expect(reduire(avant, { type: "limites", limites: LIMITES })).toEqual({ ...avant, limites: LIMITES });
  });
});

describe("reduire : envoi accepté (DEB-Q400, DEB-Q405, DEB-Q406)", () => {
  it("mention puis réponse, message en cours gardé, liste vidée, fiche et écran du tour", () => {
    const avant: EtatDialogue = { ...OUVERTE, fichiers: [vrai("a.txt")], message: "déjà saisi", attente: true, lecture: true };
    const etat = reduire(avant, { type: "documents", tour });
    expect(etat.conversation).toEqual([
      { auteur: "Agent", texte: (JSON.parse(referenceMention) as { mention: string }).mention, horsPerimetre: false, ecartees: 0, dureeMs: null },
      { auteur: "IA", texte: tour.message, horsPerimetre: tour.horsPerimetre, ecartees: tour.ecartees.length, dureeMs: tour.dureeMs },
    ]);
    expect([etat.message, etat.fichiers, etat.attente, etat.ecran]).toEqual(["déjà saisi", [], false, "fiche"]);
    expect(etat.fiche).toBe(tour.fiche);
  });

  it("un message, lui, vide la saisie", () => {
    expect(reduire({ ...OUVERTE, message: "m" }, { type: "tour", envoye: "m", tour }).message).toBe("");
  });
});

describe("autour de l'envoi", () => {
  it("commencer : attente marquée comme lecture pour un envoi seulement", () => {
    expect(commencer(OUVERTE, true)).toEqual({ ...OUVERTE, attente: true, lecture: true });
    expect(commencer({ ...OUVERTE, lecture: true })?.lecture).toBe(false);
  });

  it("focus sur le message et quota relu après un envoi", () => {
    expect(focusApres({ type: "documents", tour }, true)).toBe(CIBLE_MESSAGE);
    expect([relireQuotaApres({ type: "documents" }, true), relireQuotaApres({ type: "documents" }, false)]).toEqual([true, false]);
  });
});
