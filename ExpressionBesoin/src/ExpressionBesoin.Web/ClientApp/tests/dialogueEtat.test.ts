import { describe, expect, it } from "vitest";
import reference from "./contrats/fiche-reference.json?raw";
import referenceConsultation from "./contrats/consultation-reference.json?raw";
import referenceTour from "./contrats/tour-reference.json?raw";
import { lireConsultation, lireFiche, lireTour, type FicheVue, type Statut } from "../src/core/contrats.ts";
import { apresRefusDepasse, apresTransition, commencer, estDepassee, ETAT_INITIAL, nettoyerBrouillons, reduire, type EtatDialogue } from "../src/features/dialogue/etat.ts";

// Fiche de référence : statut ACompleter ; application = « SICCRF » (AccepteeIA), intitule = « Contrôle des
// plates-formes e-commerce » (Manuelle), situationActuelle vide avec une proposition, les autres vides.
const fiche = (statut: Statut = "Brouillon"): FicheVue => ({ ...lireFiche(JSON.parse(reference)), statut });
const erreur = { code: "message.vide", message: "Le message de l'agent est vide." };

describe("commencer : une requête à la fois", () => {
  it("libre → attente, erreur effacée", () => {
    expect(commencer({ ...ETAT_INITIAL, erreur })).toEqual({ ...ETAT_INITIAL, attente: true, erreur: null });
  });

  it("déjà en attente → null", () => {
    expect(commencer({ ...ETAT_INITIAL, attente: true })).toBeNull();
  });
});

describe("nettoyerBrouillons", () => {
  const f = fiche();
  it.each([
    ["différent de la valeur : gardé", { application: "SICCRF 2" }, undefined, { application: "SICCRF 2" }],
    ["égal à la valeur retenue : retiré", { application: "SICCRF" }, undefined, {}],
    ["vide sur une rubrique vide : retiré", { resume: "" }, undefined, {}],
    ["texte sur une rubrique vide : gardé", { resume: "R" }, undefined, { resume: "R" }],
    ["rubrique enregistrée : retiré même si différent", { application: "X", resume: "R" }, "application", { resume: "R" }],
    ["rubrique inconnue : retiré", { inconnue: "X" }, undefined, {}],
  ])("%s", (_cas, brouillons, enregistree, attendu) => {
    expect(nettoyerBrouillons(brouillons, f, enregistree)).toEqual(attendu);
  });
});

describe("reduire", () => {
  it("consultation : fiche et conversation chargées, attente finie", () => {
    const consultation = lireConsultation(JSON.parse(referenceConsultation));
    const etat = reduire({ ...ETAT_INITIAL, attente: true }, { type: "consultation", consultation });
    expect(etat.fiche).toBe(consultation.fiche);
    expect(etat.conversation).toEqual([
      { auteur: "Agent", texte: "Contrôle des plates-formes e-commerce\net prélèvements à distance", horsPerimetre: false, ecartees: 0, dureeMs: null },
      { auteur: "IA", texte: "Quelle application est concernée ?", horsPerimetre: false, ecartees: 0, dureeMs: 1000 },
    ]);
    expect(etat.attente).toBe(false);
    expect(etat.cycle).toBe(consultation.cycle);
  });

  it("tour : message de l'agent puis réponse de l'IA ajoutés, saisie vidée, fiche remplacée", () => {
    const tour = lireTour(JSON.parse(referenceTour));
    const avant: EtatDialogue = {
      ...ETAT_INITIAL,
      fiche: fiche("ACompleter"),
      conversation: [{ auteur: "IA", texte: "Bonjour", horsPerimetre: false, ecartees: 0, dureeMs: null }],
      message: "Pour SICCRF",
      attente: true,
    };
    const etat = reduire(avant, { type: "tour", envoye: "Pour SICCRF", tour });
    expect(etat.conversation).toEqual([
      { auteur: "IA", texte: "Bonjour", horsPerimetre: false, ecartees: 0, dureeMs: null },
      { auteur: "Agent", texte: "Pour SICCRF", horsPerimetre: false, ecartees: 0, dureeMs: null },
      { auteur: "IA", texte: "Quelle application est concernée ? Précisez « le service » s'il y a lieu.", horsPerimetre: true, ecartees: 2, dureeMs: 4167 },
    ]);
    expect([etat.message, etat.attente, etat.fiche]).toEqual(["", false, tour.fiche]);
  });

  it("tour sans durée (écart négatif côté serveur, lot Z1) : réponse sans durée", () => {
    const tour = { ...lireTour(JSON.parse(referenceTour)), dureeMs: null };
    const etat = reduire({ ...ETAT_INITIAL, fiche: fiche("ACompleter") }, { type: "tour", envoye: "Pour SICCRF", tour });
    expect(etat.conversation.map((ligne) => ligne.dureeMs)).toEqual([null, null]);
  });

  it("fiche : brouillon enregistré retiré, autres gardés ; confirmation, décision et commentaire gardés si le statut ne change pas", () => {
    const avant: EtatDialogue = { ...ETAT_INITIAL, fiche: fiche(), brouillons: { application: "X", resume: "R" }, confirme: true, decision: "Refuser", commentaire: "c", attente: true, erreur };
    const etat = reduire(avant, { type: "fiche", fiche: fiche(), enregistree: "application" });
    expect(etat).toEqual({ ...avant, brouillons: { resume: "R" }, attente: false, erreur: null });
  });

  it("fiche : statut changé → confirmation, décision et commentaire remis à zéro (reprise, décision ; DEB-A38)", () => {
    const avant: EtatDialogue = { ...ETAT_INITIAL, fiche: fiche("Soumise"), confirme: true, commentaire: "Préciser", decision: "Refuser", attente: true };
    const etat = reduire(avant, { type: "fiche", fiche: fiche("ACompleter") });
    expect([etat.confirme, etat.commentaire, etat.decision, etat.fiche?.statut]).toEqual([false, "", "Valider", "ACompleter"]);
  });

  it("compléments demandés, fiche reprise puis soumise de nouveau : « Valider » proposé (DEB-A38)", () => {
    const relue = (statut: Statut) => ({ type: "relue", consultation: { ...lireConsultation(JSON.parse(referenceConsultation)), fiche: fiche(statut) } }) as const;
    const choisie = reduire({ ...ETAT_INITIAL, fiche: fiche("Soumise") }, { type: "decision", decision: "DemanderComplements" });
    const finale = (["ACompleter", "Brouillon", "Soumise"] as const).reduce((etat, statut) => reduire(etat, relue(statut)), choisie);
    expect([choisie.decision, finale.decision, finale.fiche?.statut]).toEqual(["DemanderComplements", "Valider", "Soumise"]);
  });

  it("refus : attente finie, erreur gardée, rien d'autre ne change", () => {
    const avant: EtatDialogue = { ...ETAT_INITIAL, fiche: fiche(), message: "m", attente: true };
    expect(reduire(avant, { type: "refus", erreur })).toEqual({ ...avant, attente: false, erreur });
  });

  it.each([
    [{ type: "message", texte: "Bonjour" } as const, { message: "Bonjour" }],
    [{ type: "brouillon", code: "resume", texte: "R" } as const, { brouillons: { application: "A", resume: "R" } }],
    [{ type: "confirmation", coche: true } as const, { confirme: true }],
    [{ type: "decision", decision: "DemanderComplements" } as const, { decision: "DemanderComplements" }],
    [{ type: "commentaire", texte: "Préciser" } as const, { commentaire: "Préciser" }],
  ])("saisie %# : seul le champ visé change", (evenement, change) => {
    const avant: EtatDialogue = { ...ETAT_INITIAL, fiche: fiche(), brouillons: { application: "A" } };
    expect(reduire(avant, evenement)).toEqual({ ...avant, ...change });
  });
});

describe("cycle de vie (L2, DEB-Q80)", () => {
  const consultation = lireConsultation(JSON.parse(referenceConsultation));
  const ligne = { auteur: "IA" as const, texte: "Bonjour", horsPerimetre: true, ecartees: 1, dureeMs: 2500 };
  const ancienCycle = [consultation.cycle[0]!];

  it("état initial : cycle vide", () => {
    expect(ETAT_INITIAL.cycle).toEqual([]);
  });

  it("relue : fiche et cycle du serveur, conversation de la page gardée (indicateurs compris), confirmation remise à zéro", () => {
    const avant: EtatDialogue = { ...ETAT_INITIAL, fiche: fiche("Soumise"), cycle: ancienCycle, conversation: [ligne], confirme: true, commentaire: "c", attente: true, erreur };
    const etat = reduire(avant, { type: "relue", consultation });
    expect(etat).toEqual({ ...avant, fiche: consultation.fiche, cycle: consultation.cycle, confirme: false, commentaire: "", attente: false, erreur: null });
  });

  it("nonRelue : fiche de l'action, ancien cycle gardé, erreur affichée, attente finie", () => {
    const avant: EtatDialogue = { ...ETAT_INITIAL, fiche: fiche("Brouillon"), cycle: ancienCycle, conversation: [ligne], confirme: true, attente: true };
    const etat = reduire(avant, { type: "nonRelue", fiche: fiche("Soumise"), erreur });
    expect(etat).toEqual({ ...avant, fiche: fiche("Soumise"), confirme: false, attente: false, erreur });
  });

  it.each([
    ["fiche", { type: "fiche", fiche: fiche() } as const],
    ["refus", { type: "refus", erreur } as const],
    ["tour", { type: "tour", envoye: "m", tour: lireTour(JSON.parse(referenceTour)) } as const],
  ])("%s : le cycle n'est pas touché (aucune transition déduite par la page)", (_nom, evenement) => {
    const avant: EtatDialogue = { ...ETAT_INITIAL, fiche: fiche(), cycle: ancienCycle, attente: true };
    expect(reduire(avant, evenement).cycle).toBe(ancienCycle);
  });

  it("apresTransition : relecture réussie → relue", () => {
    expect(apresTransition(fiche("Soumise"), { ok: true, valeur: consultation })).toEqual({ type: "relue", consultation });
  });

  it("apresTransition : relecture en échec → nonRelue avec la fiche de l'action et l'erreur", () => {
    expect(apresTransition(fiche("Soumise"), { ok: false, statut: 503, erreur })).toEqual({ type: "nonRelue", fiche: fiche("Soumise"), erreur });
  });
});

// Fiche changée ailleurs (lot CE2, DEB-Q429) : un autre onglet ou une autre personne a écrit pendant que la page était ouverte.
describe("page dépassée", () => {
  const consultation = lireConsultation(JSON.parse(referenceConsultation));
  const modifiee = { code: "fiche.modifiee", message: "La fiche a été modifiée entre-temps." };

  it.each([
    ["fiche.modifiee", true],
    ["fiche.nonModifiable", true],
    ["proposition.absente", true],
    ["message.vide", false],
    ["soumission.incomplete", false],
    ["cycle.transitionInterdite", false],
    ["fiche.introuvable", false],
    ["panne.quota", false],
    ["reseau.indisponible", false],
  ])("refus %s → à relire : %s", (code, attendu) => {
    expect(estDepassee({ type: "refus", erreur: { code, message: "m" } })).toBe(attendu);
  });

  it("seul un refus est à relire", () => {
    expect(estDepassee({ type: "depassee", consultation, erreur: modifiee })).toBe(false);
  });

  it("relecture réussie → depassee ; en échec → le refus d'origine, jamais l'erreur de la relecture", () => {
    expect(apresRefusDepasse(modifiee, { ok: true, valeur: consultation })).toEqual({ type: "depassee", consultation, erreur: modifiee });
    expect(apresRefusDepasse(modifiee, { ok: false, statut: 503, erreur })).toEqual({ type: "refus", erreur: modifiee });
  });

  it("fiche, cycle et conversation du serveur ; message, saisies et écran gardés ; confirmation à refaire ; refus affiché", () => {
    const avant: EtatDialogue = {
      ...ETAT_INITIAL,
      fiche: { ...fiche("ACompleter"), version: 3 },
      conversation: [{ auteur: "IA", texte: "Ancien", horsPerimetre: true, ecartees: 2, dureeMs: 1 }],
      message: "en cours de frappe",
      brouillons: { resume: "R", application: "SICCRF" },
      confirme: true,
      commentaire: "c",
      ecran: "dialogue",
      attente: true,
    };
    const etat = reduire(avant, { type: "depassee", consultation, erreur: modifiee });
    expect(etat).toEqual({
      ...avant,
      fiche: consultation.fiche,
      cycle: consultation.cycle,
      conversation: reduire(ETAT_INITIAL, { type: "consultation", consultation }).conversation,
      brouillons: { resume: "R" },
      confirme: false,
      attente: false,
      erreur: modifiee,
    });
    expect([etat.fiche?.version, etat.conversation.length]).toEqual([7, 2]);
  });
});
