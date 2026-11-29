// Ménage des démonstrations, à l'accueil (lot E3, DEB-Q148) : confirmation en deux temps DANS la page (jamais
// window.confirm, qui bloquerait la page). État, transitions et modèle d'affichage PURS, sans DOM ; la coquille
// PageListe.ts ne fait que le DOM et l'appel `DELETE api/fiches`. Aucune règle métier : le serveur seul permet ou refuse
// (`menage.indisponible`), la page ne fait qu'afficher sa réponse.

import type { DepotCasVue } from "../../core/contrats.ts";

/** Message affiché sous les boutons : issue du dernier ménage, réussi ou refusé. */
export interface AvisMenage { readonly texte: string; readonly erreur: boolean }

export type EtatMenage =
  | { readonly etape: "repos"; readonly avis: AvisMenage | null }
  | { readonly etape: "confirmation"; readonly nombre: number }
  | { readonly etape: "envoi"; readonly nombre: number };

export type EvenementMenage =
  | { readonly type: "demander"; readonly nombre: number }
  | { readonly type: "annuler" }
  | { readonly type: "confirmer" }
  | { readonly type: "supprimees"; readonly nombre: number }
  | { readonly type: "echec"; readonly message: string };

export const MENAGE_INITIAL: EtatMenage = { etape: "repos", avis: null };

/** Issue d'un ménage réussi, au singulier ou au pluriel. Pure. */
export function messageSupprimees(nombre: number): string {
  if (nombre === 0) return "Aucune fiche à supprimer.";
  return nombre === 1 ? "1 fiche supprimée." : `${nombre} fiches supprimées.`;
}

/**
 * Question de la confirmation : ce qui disparaît, la numérotation qui repart de zéro, et le rappel d'exporter d'abord
 * les cas de sonde (lot E3b, DEB-Q180). Pure.
 */
export function questionMenage(nombre: number): string {
  const objet = nombre === 1 ? "la fiche" : `les ${nombre} fiches`;
  return `Supprimer ${objet} ? Dialogues et cycles de vie sont effacés, la numérotation repart de zéro ; exportez d'abord les cas de sonde.`;
}

/** Libellé du lien d'export des cas de sonde (lot E3b), à côté du bouton du ménage. */
export const LIBELLE_CAS = "Exporter les cas de sonde";

/**
 * Nombre de cas de sonde exportables (lot E3e, DEB-Q183) : fiches validées de la liste affichée, les seules
 * qu'exporte `GET api/fiches/cas` (DEB-Q179). `telecharger` vient du statut calculé par le serveur, comme le lien
 * « Télécharger » (DEB-Q50). Pure.
 */
export function casExportables(liste: readonly { readonly telecharger: boolean }[]): number {
  return liste.reduce((total, ligne) => (ligne.telecharger ? total + 1 : total), 0);
}

/** Libellé du bouton de dépôt des cas dans leur dossier du poste (lot E8, DEB-Q185), à la place du lien d'export. */
export const LIBELLE_DEPOT = "Déposer les cas de sonde";

/** Libellé du bouton pendant un dépôt (lot E8) : inactif, un seul dépôt à la fois. */
export const LIBELLE_DEPOT_EN_COURS = "Dépôt…";

/** Dépôt offert par le serveur (attribut `data-depot` de la zone du ménage, lot E8) : « oui » seulement. Pure. */
export function depotOffert(attribut: string | undefined): boolean {
  return attribut === "oui";
}

/**
 * Bouton d'export des cas de sonde (lot E3e, DEB-Q183) : actif seulement quand la liste est chargée et compte au moins
 * un cas, sinon le fichier n'en contiendrait aucun. `cas` : `null` tant que la liste n'est pas chargée (ou en échec).
 * Lot E8 (DEB-Q185) : `depot` → libellé du dépôt dans le dossier ; `enCours` → inactif, « Dépôt… ». Pure.
 */
export function vueCas(cas: number | null, depot = false, enCours = false): BoutonMenage {
  return {
    texte: enCours ? LIBELLE_DEPOT_EN_COURS : depot ? LIBELLE_DEPOT : LIBELLE_CAS,
    actif: !enCours && cas !== null && cas > 0,
  };
}

/** Issue d'un dépôt réussi (lot E8) : nombre de cas, au singulier ou au pluriel, et nom du fichier écrit. Pure. */
export function messageDepot(depot: DepotCasVue): string {
  return `${depot.cas === 1 ? "1 cas déposé" : `${depot.cas} cas déposés`} dans ${depot.fichier}.`;
}

/**
 * Transitions de l'état. Un événement hors de son étape est sans effet (double clic, réponse tardive) : seul
 * « demander » quitte le repos, et seulement s'il y a des fiches ; seule la confirmation part en envoi. Pure.
 */
export function reduireMenage(etat: EtatMenage, evenement: EvenementMenage): EtatMenage {
  switch (evenement.type) {
    case "demander":
      return etat.etape === "repos" && evenement.nombre > 0 ? { etape: "confirmation", nombre: evenement.nombre } : etat;
    case "annuler":
      return etat.etape === "confirmation" ? MENAGE_INITIAL : etat;
    case "confirmer":
      return etat.etape === "confirmation" ? { etape: "envoi", nombre: etat.nombre } : etat;
    case "supprimees":
      return etat.etape === "envoi" ? { etape: "repos", avis: { texte: messageSupprimees(evenement.nombre), erreur: false } } : etat;
    case "echec":
      return etat.etape === "envoi" ? { etape: "repos", avis: { texte: evenement.message, erreur: true } } : etat;
  }
}

export interface BoutonMenage { readonly texte: string; readonly actif: boolean }

/** Ce que la coquille affiche : un bouton au repos ; la question, « Confirmer » et « Annuler » ensuite. */
export interface VueMenage {
  readonly demander: BoutonMenage;
  readonly question: string | null;
  readonly confirmer: BoutonMenage | null;
  readonly annuler: BoutonMenage | null;
  readonly avis: AvisMenage | null;
}

export const LIBELLE_MENAGE = "Supprimer toutes les fiches";

/**
 * Modèle d'affichage. `fiches` : nombre de fiches de la liste affichée, `null` tant qu'elle n'est pas chargée (ou en
 * échec) : le bouton n'est actif qu'au repos, la liste chargée et non vide. Pure.
 */
export function vueMenage(etat: EtatMenage, fiches: number | null): VueMenage {
  switch (etat.etape) {
    case "repos":
      return {
        demander: { texte: LIBELLE_MENAGE, actif: fiches !== null && fiches > 0 },
        question: null,
        confirmer: null,
        annuler: null,
        avis: etat.avis,
      };
    case "confirmation":
      return {
        demander: { texte: LIBELLE_MENAGE, actif: false },
        question: questionMenage(etat.nombre),
        confirmer: { texte: "Confirmer la suppression", actif: true },
        annuler: { texte: "Annuler", actif: true },
        avis: null,
      };
    case "envoi":
      return {
        demander: { texte: LIBELLE_MENAGE, actif: false },
        question: questionMenage(etat.nombre),
        confirmer: { texte: "Suppression…", actif: false },
        annuler: { texte: "Annuler", actif: false },
        avis: null,
      };
  }
}

/**
 * Bouton qui reçoit le focus après un changement d'étape : « Annuler » à l'ouverture de la confirmation (l'action sûre
 * d'abord), « Supprimer toutes les fiches » au retour au repos ; `null` sans changement d'étape. La coquille ne le donne
 * qu'à un bouton actif. Pure.
 */
export function focusMenage(avant: EtatMenage, apres: EtatMenage): "annuler" | "demander" | null {
  if (avant.etape === apres.etape) return null;
  if (apres.etape === "confirmation") return "annuler";
  return apres.etape === "repos" ? "demander" : null;
}
