import type { Issue } from "../../core/api.ts";
import type { CategorieVue, ConsultationVue, DroitsVue, ErreurVue, FicheVue, LimitesDocumentsVue, QuotaVue, TourVue, TransitionVue, TypeDecision } from "../../core/contrats.ts";
import { CIBLE_MESSAGE, insererTexte } from "./dictee.ts";
import { mention, peutJoindre } from "./documents.ts";

// État de la page Dialogue (DEB-Q49) : réducteur PUR, état × événement → état. Aucune règle métier (DEB-Q50) : la fiche
// vient toujours du serveur ; la page ne garde que ce que l'agent est en train de saisir et l'attente d'une réponse.

/**
 * Une ligne de la conversation ; `horsPerimetre` et `ecartees` ne sont connus que pour un tour joué dans la page ;
 * `dureeMs` (lot Z1, DEB-Q316), reçue du serveur en direct comme au rechargement, `null` pour l'agent.
 */
export interface LigneDialogue {
  readonly auteur: "Agent" | "IA";
  readonly texte: string;
  readonly horsPerimetre: boolean;
  readonly ecartees: number;
  readonly dureeMs: number | null;
}

/**
 * Dictée en cours (lot S1) : une à la fois ; `cible` = CIBLE_MESSAGE ou code de rubrique, `position` = curseur de la zone
 * au départ (le texte dicté y sera inséré).
 */
export type EtatDictee =
  | { readonly phase: "inactive" }
  | { readonly phase: "enregistrement" | "transcription"; readonly cible: string; readonly position: number };

export const DICTEE_INACTIVE: EtatDictee = { phase: "inactive" };

/**
 * Écran de la maquette « par étapes » (E2, DEB-Q144) : `dialogue` (écran 1) ou `fiche` (écran 2). Tenu pour toute
 * maquette (un changement de maquette à chaud le retrouve), lu seulement par celles qui ont deux écrans.
 */
export type Ecran = "dialogue" | "fiche";

export interface EtatDialogue {
  readonly fiche: FicheVue | null;
  /** Droits reçus avec chaque consultation (lot AC2, DEB-Q435) : jamais déduits par la page ; sans objet sans fiche. */
  readonly droits: DroitsVue;
  /** Cycle de vie tel que relu au serveur (L2, DEB-Q80) : jamais calculé par la page. */
  readonly cycle: readonly TransitionVue[];
  readonly conversation: readonly LigneDialogue[];
  /** Saisie manuelle en cours, par code de rubrique (DEB-Q51) ; gardée tant qu'elle n'est pas enregistrée. */
  readonly brouillons: Readonly<Record<string, string>>;
  readonly message: string;
  readonly confirme: boolean;
  readonly decision: TypeDecision;
  readonly commentaire: string;
  /** Une requête à la fois : vrai entre le départ d'un appel et sa réponse. */
  readonly attente: boolean;
  readonly erreur: ErreurVue | null;
  readonly dictee: EtatDictee;
  readonly ecran: Ecran;
  /** Liste fermée des catégories (`GET api/categories`, T4, DEB-Q218) : vide tant qu'elle n'est pas chargée. */
  readonly categories: readonly CategorieVue[];
  /**
   * Reste du jour d'Albert (lot K6, DEB-Q329) : `null` avant la première lecture ; relu au chargement et après chaque tour.
   * Hors de l'attente « une requête à la fois » et de l'erreur de la page : jamais bloquant (DEB-Q338).
   */
  readonly quota: QuotaVue | null;
  /** Fichiers choisis, pas encore envoyés (lot PJ3, DEB-Q406) ; gardés après un refus ou une panne (DEB-Q413). */
  readonly fichiers: readonly File[];
  /** Limites annoncées par le serveur ; `null` : pas lues ou lecture en échec, l'envoi reste possible (DEB-Q414). */
  readonly limites: LimitesDocumentsVue | null;
  /** Vrai si la requête en cours (`attente`) est un envoi de documents ; sans objet hors de l'attente. */
  readonly lecture: boolean;
}

export type Evenement =
  | { readonly type: "consultation"; readonly consultation: ConsultationVue }
  | { readonly type: "tour"; readonly envoye: string; readonly tour: TourVue }
  | { readonly type: "fiche"; readonly fiche: FicheVue; readonly enregistree?: string }
  /** Transition réussie, consultation relue : fiche et cycle remplacés, conversation de la page gardée (DEB-Q80). */
  | { readonly type: "relue"; readonly consultation: ConsultationVue }
  /** Transition réussie, relecture en échec : fiche de l'action, ancien cycle, erreur affichée (DEB-Q80). */
  | { readonly type: "nonRelue"; readonly fiche: FicheVue; readonly erreur: ErreurVue }
  | { readonly type: "refus"; readonly erreur: ErreurVue }
  /** Refus d'une page dépassée (lot CE2, DEB-Q429) : tout est relu au serveur, ce que l'agent saisissait est gardé, le refus affiché. */
  | { readonly type: "depassee"; readonly consultation: ConsultationVue; readonly erreur: ErreurVue }
  | { readonly type: "message"; readonly texte: string }
  | { readonly type: "brouillon"; readonly code: string; readonly texte: string }
  | { readonly type: "confirmation"; readonly coche: boolean }
  | { readonly type: "decision"; readonly decision: TypeDecision }
  | { readonly type: "commentaire"; readonly texte: string }
  /** Dictée (lot S1) : départ (micro demandé), envoi au serveur, texte reçu, échec (micro, refus ou panne). */
  | { readonly type: "dicteeDebut"; readonly cible: string; readonly position: number }
  | { readonly type: "dicteeEnvoi" }
  | { readonly type: "dicteeTexte"; readonly texte: string }
  | { readonly type: "dicteeEchec"; readonly erreur: ErreurVue }
  /** Choix de l'agent (« Aller à la fiche », « Revoir la conversation », DEB-Q145). */
  | { readonly type: "ecran"; readonly ecran: Ecran }
  /** Alerte fermée par l'agent (E4, DEB-Q156). */
  | { readonly type: "fermerErreur" }
  /** Catégories chargées (T4, DEB-Q218). */
  | { readonly type: "categories"; readonly categories: readonly CategorieVue[] }
  /** Catégories non chargées : erreur affichée, attente en cours inchangée (le choix reste absent, le badge seul). */
  | { readonly type: "categoriesEchec"; readonly erreur: ErreurVue }
  /** Quota du jour lu (lot K6) ; un échec de lecture arrive ici comme « indisponible » (`quotaDe`, DEB-Q338). */
  | { readonly type: "quota"; readonly quota: QuotaVue }
  /** Fichiers choisis ou déposés, retirés un à un (lot PJ3, DEB-Q406). */
  | { readonly type: "fichiersAjoutes"; readonly fichiers: readonly File[] }
  | { readonly type: "fichierRetire"; readonly rang: number }
  /** Envoi de documents accepté : tour habituel, mais le message en cours de saisie est gardé (DEB-Q406). */
  | { readonly type: "documents"; readonly tour: TourVue }
  | { readonly type: "limites"; readonly limites: LimitesDocumentsVue };

export const ETAT_INITIAL: EtatDialogue = {
  fiche: null,
  droits: { modifier: true, creePar: null },
  cycle: [],
  conversation: [],
  brouillons: {},
  message: "",
  confirme: false,
  decision: "Valider",
  commentaire: "",
  attente: false,
  erreur: null,
  dictee: DICTEE_INACTIVE,
  ecran: "dialogue",
  categories: [],
  quota: null,
  fichiers: [],
  limites: null,
  lecture: false,
};

/** La personne peut-elle agir sur la fiche affichée ? Droit du serveur, avant toute condition de statut (lot AC2). Pure. */
export function peutModifier(etat: EtatDialogue): boolean {
  return etat.fiche !== null && etat.droits.modifier;
}

/**
 * Règle d'écran (DEB-Q144) : écran 2 (`fiche`) quand il n'y a plus rien à questionner (`prochaineRubrique` nul) ou que
 * la fiche n'est plus un brouillon ; sinon écran 1. Sur les seuls champs calculés par le serveur (DEB-Q50). Pure.
 */
export function ecranPour(fiche: FicheVue): Ecran {
  return fiche.prochaineRubrique === null || fiche.statut !== "Brouillon" ? "fiche" : "dialogue";
}

/**
 * Catégories à charger après la consultation (T4, DEB-Q218) : seulement si la fiche est arrivée, pour qu'un échec ne
 * remplace pas l'erreur de la consultation (`fiche.introuvable`) ; une seule fois. Pure.
 */
export function categoriesAcharger(etat: EtatDialogue): boolean {
  return etat.fiche !== null && etat.categories.length === 0;
}

/** Départ d'un appel (`lecture` : envoi de documents) : `null` si un appel est déjà en cours (la page n'en lance pas un second). Pure. */
export function commencer(etat: EtatDialogue, lecture = false): EtatDialogue | null {
  return etat.attente ? null : { ...etat, attente: true, lecture, erreur: null };
}

/**
 * Après une transition réussie (soumission, décision, reprise), la consultation est relue (DEB-Q80) : relue → fiche et
 * cycle du serveur ; échec → fiche renvoyée par l'action, ancien cycle, erreur affichée. Pure.
 */
export function apresTransition(fiche: FicheVue, relecture: Issue<ConsultationVue>): Evenement {
  return relecture.ok ? { type: "relue", consultation: relecture.valeur } : { type: "nonRelue", fiche, erreur: relecture.erreur };
}

/**
 * Refus que seule une page dépassée provoque (lot CE2, DEB-Q429), puisqu'elle n'offre une action que dans l'état qu'elle
 * affiche : fiche modifiée, soumise ou décidée ailleurs, proposition déjà traitée ailleurs, droits changés avec l'identité
 * (lot AC2). Aucune règle : la page relit.
 */
const REFUS_PAGE_DEPASSEE: readonly string[] = ["fiche.modifiee", "fiche.nonModifiable", "proposition.absente", "fiche.autreAuteur"];

/** La page est-elle à relire après cet événement ? Pure. */
export function estDepassee(evenement: Evenement): evenement is Extract<Evenement, { readonly type: "refus" }> {
  return evenement.type === "refus" && REFUS_PAGE_DEPASSEE.includes(evenement.erreur.code);
}

/** Refus d'une page dépassée, une fois la consultation relue ; relecture en échec → le refus seul, page inchangée. Pure. */
export function apresRefusDepasse(erreur: ErreurVue, relecture: Issue<ConsultationVue>): Evenement {
  return relecture.ok ? { type: "depassee", consultation: relecture.valeur, erreur } : { type: "refus", erreur };
}

/** Conversation d'une consultation : indicateurs d'un tour joué dans la page inconnus. Pure. */
function conversationDe(consultation: ConsultationVue): LigneDialogue[] {
  return consultation.historique.map((echange) => ({
    auteur: echange.auteur,
    texte: echange.texte,
    horsPerimetre: false,
    ecartees: 0,
    dureeMs: echange.dureeMs,
  }));
}

/** Brouillons sans ceux devenus égaux à la valeur retenue (rien à enregistrer) ni ceux d'une rubrique inconnue. Pure. */
export function nettoyerBrouillons(brouillons: Readonly<Record<string, string>>, fiche: FicheVue, enregistree?: string): Record<string, string> {
  const resultat: Record<string, string> = {};
  for (const rubrique of fiche.rubriques) {
    const brouillon = brouillons[rubrique.code];
    if (brouillon !== undefined && rubrique.code !== enregistree && brouillon !== (rubrique.valeur ?? "")) resultat[rubrique.code] = brouillon;
  }
  return resultat;
}

/** Nouvelle fiche reçue : brouillons nettoyés ; confirmation, décision (DEB-A38) et commentaire remis à zéro quand le statut change. */
function recevoir(etat: EtatDialogue, fiche: FicheVue, enregistree?: string): EtatDialogue {
  const statutChange = etat.fiche?.statut !== fiche.statut;
  return {
    ...etat,
    fiche,
    brouillons: nettoyerBrouillons(etat.brouillons, fiche, enregistree),
    confirme: statutChange ? false : etat.confirme,
    decision: statutChange ? ETAT_INITIAL.decision : etat.decision,
    commentaire: statutChange ? "" : etat.commentaire,
    attente: false,
    erreur: null,
  };
}

/**
 * Texte dicté inséré dans sa cible : la zone de message, ou le brouillon de la rubrique (à défaut sa valeur retenue).
 * Pure.
 */
export function insererDictee(etat: EtatDialogue, cible: string, position: number, texte: string): EtatDialogue {
  if (cible === CIBLE_MESSAGE) return { ...etat, message: insererTexte(etat.message, texte, position) };
  const base = etat.brouillons[cible] ?? etat.fiche?.rubriques.find((rubrique) => rubrique.code === cible)?.valeur ?? "";
  return { ...etat, brouillons: { ...etat.brouillons, [cible]: insererTexte(base, texte, position) } };
}

/**
 * Zone qui reçoit le focus après un événement (E4, DEB-Q155) : la zone de message après un tour joué (réussi, refusé ou dépassé),
 * envoi de documents compris (lot PJ3), pour enchaîner la saisie ; `null` sinon (le focus n'est pas déplacé). Pure.
 */
export function focusApres(evenement: Evenement, envoiMessage: boolean): string | null {
  return evenement.type === "tour" || evenement.type === "documents" || (envoiMessage && (evenement.type === "refus" || evenement.type === "depassee")) ? CIBLE_MESSAGE : null;
}

/** Tour joué dans la page : message de l'agent, réponse de l'IA, fiche du serveur, règle d'écran. */
function ajouterTour(etat: EtatDialogue, envoye: string, tour: TourVue): EtatDialogue {
  const conversation = [
    ...etat.conversation,
    { auteur: "Agent" as const, texte: envoye, horsPerimetre: false, ecartees: 0, dureeMs: null },
    { auteur: "IA" as const, texte: tour.message, horsPerimetre: tour.horsPerimetre, ecartees: tour.ecartees.length, dureeMs: tour.dureeMs },
  ];
  return { ...recevoir(etat, tour.fiche), conversation, ecran: ecranPour(tour.fiche) };
}

/**
 * Réducteur de la page. La règle d'écran s'applique à l'ouverture (`consultation`) et après un tour (`tour` : bascule
 * automatique, DEB-Q145), jamais après une autre action (DEB-Q144). Pure.
 */
export function reduire(etat: EtatDialogue, evenement: Evenement): EtatDialogue {
  switch (evenement.type) {
    case "consultation":
      return {
        ...recevoir(etat, evenement.consultation.fiche),
        droits: evenement.consultation.droits,
        cycle: evenement.consultation.cycle,
        conversation: conversationDe(evenement.consultation),
        ecran: ecranPour(evenement.consultation.fiche),
      };
    // L'écran affiché est gardé (DEB-Q144) ; la confirmation est à refaire : elle portait sur l'ancien contenu.
    case "depassee":
      return {
        ...recevoir(etat, evenement.consultation.fiche),
        droits: evenement.consultation.droits,
        cycle: evenement.consultation.cycle,
        conversation: conversationDe(evenement.consultation),
        confirme: false,
        erreur: evenement.erreur,
      };
    case "tour":
      return { ...ajouterTour(etat, evenement.envoye, evenement.tour), message: "" };
    case "documents":
      return { ...ajouterTour(etat, mention(evenement.tour.fiche.documents ?? []), evenement.tour), fichiers: [] };
    case "fichiersAjoutes":
      return peutJoindre(etat) ? { ...etat, fichiers: [...etat.fichiers, ...evenement.fichiers], erreur: null } : etat;
    case "fichierRetire":
      return peutJoindre(etat) ? { ...etat, fichiers: etat.fichiers.filter((_, rang) => rang !== evenement.rang), erreur: null } : etat;
    case "limites":
      return { ...etat, limites: evenement.limites };
    case "fiche":
      return recevoir(etat, evenement.fiche, evenement.enregistree);
    case "relue":
      return { ...recevoir(etat, evenement.consultation.fiche), droits: evenement.consultation.droits, cycle: evenement.consultation.cycle };
    case "nonRelue":
      return { ...recevoir(etat, evenement.fiche), erreur: evenement.erreur };
    case "refus":
      return { ...etat, attente: false, erreur: evenement.erreur };
    case "message":
      return { ...etat, message: evenement.texte };
    case "brouillon":
      return { ...etat, brouillons: { ...etat.brouillons, [evenement.code]: evenement.texte } };
    case "confirmation":
      return { ...etat, confirme: evenement.coche };
    case "decision":
      return { ...etat, decision: evenement.decision };
    case "commentaire":
      return { ...etat, commentaire: evenement.texte };
    case "dicteeDebut":
      return etat.dictee.phase === "inactive"
        ? { ...etat, dictee: { phase: "enregistrement", cible: evenement.cible, position: evenement.position }, erreur: null }
        : etat;
    case "dicteeEnvoi":
      return etat.dictee.phase === "enregistrement" ? { ...etat, dictee: { ...etat.dictee, phase: "transcription" } } : etat;
    case "dicteeTexte":
      return etat.dictee.phase === "transcription"
        ? { ...insererDictee(etat, etat.dictee.cible, etat.dictee.position, evenement.texte), dictee: DICTEE_INACTIVE }
        : etat;
    case "dicteeEchec":
      return { ...etat, dictee: DICTEE_INACTIVE, erreur: evenement.erreur };
    case "ecran":
      return { ...etat, ecran: evenement.ecran };
    case "fermerErreur":
      return { ...etat, erreur: null };
    case "categories":
      return { ...etat, categories: evenement.categories };
    case "categoriesEchec":
      return { ...etat, erreur: evenement.erreur };
    case "quota":
      return { ...etat, quota: evenement.quota };
  }
}
