import type { Issue } from "../../core/api.ts";
import { SANS_CATEGORIE } from "../../core/categorie.ts";
import type { CompteCategorieVue, CompteStatutVue, StatistiquesVue } from "../../core/contrats.ts";
import { dureeCumulee } from "../../core/duree.ts";
import { badgeStatut } from "../../core/statuts.ts";
import { milliers } from "../dialogue/quota.ts";

// Panneau « Graphiques » de la page Liste (lot GR2, DEB-Q361, DEB-Q362, DEB-Q366, DEB-Q367) : fonctions PURES, sans DOM.
// Le serveur compte tout (DEB-Q50, DEB-Q365) ; ici, seulement les textes, la largeur des barres (présentation : part du
// plus grand nombre DU graphique) et l'issue d'un échec. Rendu par PanneauGraphiques.ts (coquille).

/** Texte du panneau quand `GET api/fiches/statistiques` échoue vu du navigateur (DEB-Q367) : jamais une erreur de la page. */
export const STATISTIQUES_INDISPONIBLES = "Statistiques indisponibles";

/** Texte du panneau pendant la lecture. */
export const CHARGEMENT_STATISTIQUES = "Chargement des statistiques…";

/** Temps moyen sans aucune validée mesurée (DEB-Q362), comme une fiche sans temps dans la liste (DEB-Q355). */
export const SANS_TEMPS = "—";

/** Un chiffre en tête du panneau ; `detail` : précision sous le chiffre, `null` sans précision. */
export interface Tuile { readonly libelle: string; readonly valeur: string; readonly detail: string | null }

/** Une ligne d'un graphique : libellé, nombre en texte, largeur de la barre en CSS (« 33.3% »). */
export interface Barre { readonly libelle: string; readonly nombre: string; readonly largeur: string }

/** Un graphique : vrai tableau HTML (DEB-Q366), `entete` = titre de la colonne des libellés. */
export interface Graphique { readonly titre: string; readonly entete: string; readonly barres: readonly Barre[] }

export interface VueGraphiques { readonly tuiles: readonly Tuile[]; readonly graphiques: readonly Graphique[] }

/**
 * Largeur d'une barre : `nombre × 100 / maximum` pour cent, au dixième, moitié vers le haut, en entiers (aucun
 * flottant) ; plus grand nombre du graphique nul → « 0.0% ». Point décimal : c'est une valeur CSS. Pure.
 */
export function largeurBarre(nombre: number, maximum: number): string {
  if (maximum <= 0) return "0.0%";
  const millieme = nombre * 1000;
  const dixiemes = Math.floor(millieme / maximum) + (millieme % maximum >= maximum / 2 ? 1 : 0);
  return `${Math.floor(dixiemes / 10)}.${dixiemes % 10}%`;
}

/**
 * Précision du temps moyen (DEB-Q362) : « 6 validées mesurées sur 7 », singulier pour 0 et 1 ; aucune validée →
 * « aucune fiche validée ». Pure.
 */
export function precisionTemps(mesurees: number, validees: number): string {
  if (validees === 0) return "aucune fiche validée";
  return mesurees > 1 ? `${milliers(mesurees)} validées mesurées sur ${milliers(validees)}` : `${mesurees} validée mesurée sur ${milliers(validees)}`;
}

function barres<T extends { readonly nombre: number }>(comptes: readonly T[], libelle: (compte: T) => string): Barre[] {
  const maximum = comptes.reduce((plus, compte) => Math.max(plus, compte.nombre), 0);
  return comptes.map((compte) => ({ libelle: libelle(compte), nombre: milliers(compte.nombre), largeur: largeurBarre(compte.nombre, maximum) }));
}

/**
 * Vue du panneau : quatre chiffres (fiches, brouillons, terminées, temps moyen de l'assistant des validées), puis la
 * répartition par statut (libellés de `core/statuts.ts`) et par catégorie (libellés du serveur, « Sans catégorie » pour
 * la dernière entrée). Nombre de validées LU dans `parStatut`, jamais recompté. Pure.
 */
export function vueGraphiques(statistiques: StatistiquesVue): VueGraphiques {
  const validees = statistiques.parStatut.reduce((nombre, compte) => (compte.statut === "Validee" ? compte.nombre : nombre), 0);
  const temps = statistiques.tempsMoyenValideesMs;
  return {
    tuiles: [
      { libelle: "Fiches", valeur: milliers(statistiques.total), detail: null },
      { libelle: "Brouillons", valeur: milliers(statistiques.brouillons), detail: null },
      { libelle: "Terminées", valeur: milliers(statistiques.terminees), detail: "validées ou refusées" },
      { libelle: "Temps moyen de l'assistant", valeur: temps === null ? SANS_TEMPS : dureeCumulee(temps), detail: precisionTemps(statistiques.valideesMesurees, validees) },
    ],
    graphiques: [
      { titre: "Fiches par statut", entete: "Statut", barres: barres<CompteStatutVue>(statistiques.parStatut, (compte) => badgeStatut(compte.statut).texte) },
      { titre: "Fiches par catégorie", entete: "Catégorie", barres: barres<CompteCategorieVue>(statistiques.parCategorie, (compte) => compte.libelle ?? SANS_CATEGORIE) },
    ],
  };
}

/** Issue de la lecture → vue du panneau ; échec (statut, panne) → `null`, rendu « Statistiques indisponibles ». Pure. */
export function vueDe(issue: Issue<StatistiquesVue>): VueGraphiques | null {
  return issue.ok ? vueGraphiques(issue.valeur) : null;
}
