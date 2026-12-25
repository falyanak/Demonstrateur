import type { CategorieVue, Etape, FicheVue, Priorite, RubriqueVue, TransitionVue, TypeDecision } from "../../core/contrats.ts";
import { badgeClassement, SANS_CATEGORIE } from "../../core/categorie.ts";
import { dateHeure } from "../../core/dates.ts";
import { secondesDixiemes } from "../../core/duree.ts";
import { badgeStatut, type Badge } from "../../core/statuts.ts";
import { CIBLE_MESSAGE } from "./dictee.ts";
import { documentsEnAttente } from "./documents.ts";
import { peutModifier, type EtatDialogue, type LigneDialogue } from "./etat.ts";

// Modèle d'affichage de la page Dialogue (DEB-Q49) : fonctions PURES, sans DOM. Les actions ne dépendent que des champs
// calculés par le Domaine (statut, modifiable, complete) et de la case de confirmation (DEB-Q50, DEB-Q53).

// Badge et badgeStatut vivent dans core/statuts.ts (commun avec la page Liste, F3) ; réexportés pour la page Dialogue.
export { badgeStatut, type Badge };

export interface RubriqueAffichee {
  readonly code: string;
  readonly libelle: string;
  readonly obligatoire: boolean;
  readonly badge: Badge;
  /** Texte de la zone de saisie : le brouillon s'il existe, sinon la valeur retenue. */
  readonly saisie: string;
  readonly proposition: { readonly valeur: string; readonly justification: string } | null;
  readonly questionnee: boolean;
}

export interface BlocAffiche {
  readonly titre: string;
  readonly rubriques: readonly RubriqueAffichee[];
}

export interface Actions {
  readonly dialoguer: boolean;
  readonly editer: boolean;
  readonly soumettre: boolean;
  readonly decider: boolean;
  readonly reprendre: boolean;
  readonly telecharger: boolean;
}

const TITRES_BLOCS: Readonly<Record<string, string>> = {
  Identification: "Identification",
  Synthese: "1. Synthèse",
  Contexte: "2. Contexte",
  Objectifs: "3. Objectifs",
  Perimetre: "4. Périmètre",
  Benefices: "5. Bénéfices",
  Complements: "6. Compléments",
};

export const DECISIONS: readonly { readonly valeur: TypeDecision; readonly libelle: string }[] = [
  { valeur: "Valider", libelle: "Valider" },
  { valeur: "DemanderComplements", libelle: "Demander des compléments" },
  { valeur: "Refuser", libelle: "Refuser" },
];

/** Titre d'un bloc du modèle FEB ; un bloc inconnu garde son nom. Pure. */
export function titreBloc(bloc: string): string {
  return Object.hasOwn(TITRES_BLOCS, bloc) ? (TITRES_BLOCS[bloc] as string) : bloc;
}

/** Origine affichée (plan §6) : « Proposée » = vide avec une proposition en attente (DEB-Q13). Pure. */
export function badgeRubrique(rubrique: RubriqueVue): Badge {
  if (rubrique.valeur === null && rubrique.proposition !== null) return { texte: "Proposée", couleur: "warning" };
  switch (rubrique.origine) {
    case "AccepteeIA":
      return { texte: "IA acceptée", couleur: "info" };
    case "Manuelle":
      return { texte: "Manuelle", couleur: "primary" };
    case "Vide":
      return { texte: "Vide", couleur: "secondary" };
  }
}

/** Progression des rubriques obligatoires : « 7/10 » et pourcentage entier (0 sans obligatoire). Pure. */
export function progression(fiche: FicheVue): { readonly texte: string; readonly pourcent: number } {
  const pourcent = fiche.obligatoires === 0 ? 0 : Math.round((fiche.remplies * 100) / fiche.obligatoires);
  return { texte: `${fiche.remplies}/${fiche.obligatoires}`, pourcent };
}

export function titreFiche(fiche: FicheVue): string {
  return fiche.numero ?? "Nouvelle fiche";
}

/** Rubriques groupées par bloc, dans l'ordre du modèle reçu du serveur. Pure. */
export function blocs(fiche: FicheVue, brouillons: Readonly<Record<string, string>>): BlocAffiche[] {
  const resultat: { titre: string; rubriques: RubriqueAffichee[] }[] = [];
  let bloc = "";
  for (const rubrique of fiche.rubriques) {
    if (resultat.length === 0 || rubrique.bloc !== bloc) {
      bloc = rubrique.bloc;
      resultat.push({ titre: titreBloc(bloc), rubriques: [] });
    }
    const retenue = rubrique.valeur ?? "";
    const brouillon = brouillons[rubrique.code];
    (resultat[resultat.length - 1] as { rubriques: RubriqueAffichee[] }).rubriques.push({
      code: rubrique.code,
      libelle: rubrique.libelle,
      obligatoire: rubrique.obligatoire,
      badge: badgeRubrique(rubrique),
      saisie: brouillon ?? retenue,
      proposition: rubrique.proposition,
      questionnee: rubrique.code === fiche.prochaineRubrique,
    });
  }
  return resultat;
}

/**
 * Bandeau d'une fiche en lecture seule (lot AC2, DEB-Q435), avec le login du créateur ; `null` si la personne peut agir ou
 * tant que la fiche n'est pas chargée. Pure.
 */
export function bandeauLectureSeule(etat: EtatDialogue): string | null {
  if (etat.fiche === null || peutModifier(etat)) return null;
  return `Lecture seule : fiche créée par ${etat.droits.creePar ?? "une autre personne"}. Seul son créateur peut la modifier.`;
}

/**
 * Actions permises (DEB-Q53) ; toutes fermées pendant une attente et sur la fiche d'une autre personne (lot AC2), sauf le
 * lien du document. Pure.
 */
export function actions(etat: EtatDialogue): Actions {
  const fiche = etat.fiche;
  const libre = !etat.attente && fiche !== null && peutModifier(etat);
  const statut = fiche?.statut;
  const modifiable = libre && fiche.modifiable;
  return {
    dialoguer: modifiable,
    editer: modifiable,
    soumettre: modifiable && fiche.complete && etat.confirme,
    decider: libre && statut === "Soumise",
    reprendre: libre && statut === "ACompleter",
    telecharger: statut === "Validee",
  };
}

/** « Envoyer » et Ctrl+Entrée : dialogue permis et aucun document listé sans être envoyé (lot PJ3, DEB-Q411). Pure. */
export function peutEnvoyerMessage(etat: EtatDialogue): boolean {
  return actions(etat).dialoguer && !documentsEnAttente(etat);
}

/** Bouton « Dicter » d'une zone (lot S1). */
export interface BoutonDictee {
  readonly libelle: string;
  readonly actif: boolean;
  /** Vrai pendant l'enregistrement ou la transcription de CETTE zone (aria-pressed). */
  readonly enCours: boolean;
}

/**
 * Bouton « Dicter » de la zone `cible` (CIBLE_MESSAGE ou code de rubrique) : une dictée à la fois ; hors dictée, permis
 * quand la zone est modifiable (dialoguer pour le message, éditer pour une rubrique) ; pendant l'enregistrement de cette
 * zone, il devient « Arrêter » ; pendant sa transcription, il attend. Pure.
 */
export function boutonDictee(etat: EtatDialogue, cible: string): BoutonDictee {
  const dictee = etat.dictee;
  if (dictee.phase === "inactive") {
    const permis = cible === CIBLE_MESSAGE ? actions(etat).dialoguer : actions(etat).editer;
    return { libelle: "🎙 Dicter", actif: permis, enCours: false };
  }
  if (dictee.cible !== cible) return { libelle: "🎙 Dicter", actif: false, enCours: false };
  return dictee.phase === "enregistrement"
    ? { libelle: "⏹ Arrêter", actif: true, enCours: true }
    : { libelle: "Transcription…", actif: false, enCours: true };
}

/** « Enregistrer » d'une rubrique (DEB-Q51) : édition permise et brouillon différent de la valeur retenue. Pure. */
export function peutEnregistrer(etat: EtatDialogue, code: string): boolean {
  const brouillon = etat.brouillons[code];
  const rubrique = etat.fiche?.rubriques.find((r) => r.code === code);
  return actions(etat).editer && rubrique !== undefined && brouillon !== undefined && brouillon !== (rubrique.valeur ?? "");
}

/**
 * Bandeau de l'écran 2 de la maquette « par étapes » (E2, DEB-Q145) : dernier message de l'assistant de la conversation ;
 * `null` s'il n'y en a aucun. Pure.
 */
export function dernierMessageAssistant(conversation: readonly LigneDialogue[]): string | null {
  for (let i = conversation.length - 1; i >= 0; i--) {
    const ligne = conversation[i] as LigneDialogue;
    if (ligne.auteur === "IA") return ligne.texte;
  }
  return null;
}

/** Note sous une réponse de l'IA : propositions écartées par la lecture de la réponse ; `null` s'il n'y en a pas. Pure. */
export function noteEcartees(ecartees: number): string | null {
  if (ecartees <= 0) return null;
  return ecartees === 1 ? "1 proposition de l'IA écartée (forme non reconnue)." : `${ecartees} propositions de l'IA écartées (forme non reconnue).`;
}

/**
 * Note sous une réponse de l'IA (lot Z1, DEB-Q318) : « Réponse en 4,2 s », secondes à une décimale, virgule française,
 * arrondi au dixième le plus proche (moitié vers le haut), sans séparateur de milliers ; `null` sans durée. La durée vient
 * du serveur (DEB-Q50) : ici, seulement sa mise en forme, en entiers (aucun arrondi de flottant), règle commune avec la
 * colonne de la page Liste (core/duree.ts, lot TC2). Pure.
 */
export function noteDuree(dureeMs: number | null): string | null {
  return dureeMs === null ? null : `Réponse en ${secondesDixiemes(dureeMs)}`;
}

/** Une ligne du panneau « Cycle de vie » (L2, DEB-Q81). */
export interface LigneCycle {
  readonly etape: string;
  /** Statut avant la transition ; `null` à la création (affiché « — »). */
  readonly avant: Badge | null;
  readonly apres: Badge;
  readonly acteur: string;
  /** Date et heure, jj/mm/aaaa hh:mm dans le fuseau. */
  readonly le: string;
}

const ETAPES: Readonly<Record<Etape, string>> = {
  Creation: "Création",
  Soumission: "Soumission",
  Validation: "Validation",
  DemandeComplements: "Demande de compléments",
  Refus: "Refus",
  Reprise: "Reprise",
};

/** Cycle vide : fiche créée avant la migration au schéma 2, sans reconstitution (DEB-Q76). */
export const CYCLE_VIDE = "Aucune transition enregistrée (fiche antérieure au suivi du cycle de vie).";

/** Libellé d'une étape (plan §3). Pure. */
export function libelleEtape(etape: Etape): string {
  return ETAPES[etape];
}

/** Lignes du panneau, dans l'ordre du serveur (rang) ; aucune transition déduite par la page (DEB-Q50, DEB-Q80). Pure. */
export function lignesCycle(cycle: readonly TransitionVue[], fuseau: string): LigneCycle[] {
  return cycle.map((transition) => ({
    etape: libelleEtape(transition.etape),
    avant: transition.avant === null ? null : badgeStatut(transition.avant),
    apres: badgeStatut(transition.apres),
    acteur: transition.acteur,
    le: dateHeure(transition.le, fuseau),
  }));
}

// SANS_CATEGORIE et le badge vivent dans core/categorie.ts (communs avec la page Liste, lot X2) ; réexportés ici.
export { SANS_CATEGORIE };

/** Badge de la catégorie de la fiche (T4, DEB-Q217), à côté du statut : celui de core/categorie.ts. Pure. */
export function badgeCategorie(fiche: FicheVue): Badge {
  return badgeClassement(fiche.classement);
}

// Priorité d'un incident (lot U4, DEB-Q283) : badge à côté de celui de la catégorie. La priorité vient du serveur
// (`Priorites.Calculer` du Domaine, DEB-Q281, DEB-Q297) ; le front ne la recalcule jamais des faits (DEB-Q50). Couleurs
// prises parmi les badges déjà mesurés par contrastes.test.ts (aucune couleur nouvelle).
const PRIORITES: Readonly<Record<Priorite, Badge>> = {
  P1: { texte: "Priorité P1", couleur: "danger" },
  P2: { texte: "Priorité P2", couleur: "warning" },
  P3: { texte: "Priorité P3", couleur: "info" },
  P4: { texte: "Priorité P4", couleur: "secondary" },
  aQualifier: { texte: "Priorité à qualifier", couleur: "light" },
};

/** Badge de la priorité (lot U4, DEB-Q283) : `null` pour une demande (aucun badge), sinon celui de la priorité reçue. Pure. */
export function badgePriorite(fiche: FicheVue): Badge | null {
  return fiche.qualification === null ? null : PRIORITES[fiche.qualification.priorite];
}

/**
 * Badge « Priorité » masqué à ce stade du démonstrateur (lot U4c, DEB-Q298, révise DEB-Q283 sur l'affichage seul) : la
 * priorité reste calculée, stockée et rendue par l'API ; le remettre à `true` suffit à réafficher le badge.
 */
export const PRIORITE_AFFICHEE = false;

/** Badge montré par la page : celui de `badgePriorite` si l'affichage est ouvert (DEB-Q298), sinon aucun. Pure. */
export function badgePrioriteAffiche(fiche: FicheVue, affichee: boolean = PRIORITE_AFFICHEE): Badge | null {
  return affichee ? badgePriorite(fiche) : null;
}

/** Une option de la liste « Catégorie » ; `valeur` vide = invite, non choisissable. */
export interface OptionCategorie {
  readonly valeur: string;
  readonly libelle: string;
}

/** Liste « Catégorie » de la fiche (T4, DEB-Q218) : options dans l'ordre du serveur et option choisie. */
export interface ChoixCategorie {
  readonly options: readonly OptionCategorie[];
  readonly selection: string;
}

export const INVITE_CHOISIR = "— Choisir —";
export const INVITE_CONFIRMER = "— Confirmer ou choisir —";

/**
 * Liste « Catégorie » (T4, DEB-Q218), `null` quand elle n'est pas montrée : fiche absente, non modifiable (le Domaine
 * décide, DEB-Q50) ou en lecture seule (lot AC2), catégories non chargées. Seule une catégorie NETTE et connue est présélectionnée ; sinon l'invite est
 * choisie, si bien que choisir la catégorie proposée « à confirmer » est un changement, que le serveur rend net
 * (`Fiche.ChangerCategorie`). Pure.
 */
export function choixCategorie(etat: EtatDialogue): ChoixCategorie | null {
  const fiche = etat.fiche;
  if (fiche === null || !fiche.modifiable || !peutModifier(etat) || etat.categories.length === 0) return null;
  const options = etat.categories.map((categorie: CategorieVue) => ({ valeur: categorie.code, libelle: categorie.libelle }));
  const classement = fiche.classement;
  if (classement !== null && classement.nette && options.some((option) => option.valeur === classement.categorie)) return { options, selection: classement.categorie };
  const invite = classement !== null && !classement.nette ? INVITE_CONFIRMER : INVITE_CHOISIR;
  return { options: [{ valeur: "", libelle: invite }, ...options], selection: "" };
}
