import type { Issue } from "../../core/api.ts";
import type { AxeQuotaVue, QuotaVue } from "../../core/contrats.ts";

// Reste du jour d'Albert sur la page Dialogue (lot K6, DEB-Q329, DEB-Q330, DEB-Q337, DEB-Q338) : fonctions PURES, sans
// DOM. Le serveur décide de tout (état, alerte sous 10 %, DEB-Q50) ; ici, seulement le texte affiché et le moment de
// relire `api/quota`.

/** Quota tenu pour indisponible quand `GET api/quota` échoue vu du navigateur (DEB-Q338) : jamais une erreur de la page. */
export const QUOTA_INDISPONIBLE: QuotaVue = { etat: "indisponible", requetes: null, tokens: null, alerte: false, modele: null };

/** Intitulé du bandeau, devant le reste. */
export const INTITULE_QUOTA = "Reste du jour d'Albert : ";

/** Intitulé du modèle, en tête du bandeau (lot HY12, DEB-Q452). */
export const INTITULE_MODELE = "Modèle : ";

/** Pastille de l'alerte (DEB-Q330), décidée par le serveur. */
export const ALERTE_QUOTA = "Quota bas";

/** Bandeau du quota : texte et alerte ; `null` = rien à afficher (pas encore lu, ou profil sans quota). */
export interface BandeauQuota { readonly texte: string; readonly alerte: boolean }

/** Séparateur des milliers à la française : espace fine insécable (U+202F), comme `Intl` en `fr-FR`. */
const ESPACE_FINE = "\u202f";

/** Entier positif ou nul groupé par milliers (« 2 235 695 ») ; sans `Intl`, pour des octets stables partout. Pure. */
export function milliers(n: number, separateur = ESPACE_FINE): string {
  const chiffres = String(n);
  let resultat = "";
  for (let i = 0; i < chiffres.length; i++) {
    if (i > 0 && (chiffres.length - i) % 3 === 0) resultat += separateur;
    resultat += chiffres[i];
  }
  return resultat;
}

/** Libellés d'un axe : pluriel, et forme « illimité » accordée. */
export interface Unite { readonly nom: string; readonly illimite: string }

export const REQUETES: Unite = { nom: "requêtes", illimite: "requêtes illimitées" };
export const TOKENS: Unite = { nom: "tokens", illimite: "tokens illimités" };

/** Un axe : « 328 requêtes sur 500 » ; limite nulle → illimité ; reste inconnu → « reste inconnu sur 500 requêtes ». Pure. */
export function texteAxe(axe: AxeQuotaVue, unite: Unite): string {
  if (axe.limite === null) return unite.illimite;
  if (axe.reste === null) return `reste inconnu sur ${milliers(axe.limite)} ${unite.nom}`;
  return `${milliers(axe.reste)} ${unite.nom} sur ${milliers(axe.limite)}`;
}

/**
 * Bandeau du quota (DEB-Q329) : rien avant la première lecture ni pour un profil sans quota ; « indisponible » sans
 * alerte ; sinon le reste des requêtes puis des tokens, alerte telle que reçue. Le nom du modèle, tel que reçu, ouvre
 * le bandeau, quota lu ou non (DEB-Q452) ; inconnu, il est omis. Pure.
 */
export function bandeauQuota(quota: QuotaVue | null): BandeauQuota | null {
  if (quota === null || quota.etat === "sansQuota") return null;
  const modele = quota.modele === null ? "" : `${INTITULE_MODELE}${quota.modele}. `;
  if (quota.etat === "indisponible" || quota.requetes === null || quota.tokens === null) return { texte: `${modele}${INTITULE_QUOTA}indisponible.`, alerte: false };
  return { texte: `${modele}${INTITULE_QUOTA}${texteAxe(quota.requetes, REQUETES)}, ${texteAxe(quota.tokens, TOKENS)}.`, alerte: quota.alerte };
}

/** Issue de `GET api/quota` → quota affiché ; un échec (réseau, contrat, statut) vaut « indisponible » (DEB-Q338). Pure. */
export function quotaDe(issue: Issue<QuotaVue>): QuotaVue {
  return issue.ok ? issue.valeur : QUOTA_INDISPONIBLE;
}

/**
 * Relire `api/quota` après une action (DEB-Q329, DEB-Q337) : après un tour de dialogue seulement (message ou envoi de
 * documents, lot PJ3), réussi, refusé (panne d'Albert comprise) ou dépassé (lot CE2) ; jamais après une autre action, ni après une dictée. Pure.
 */
export function relireQuotaApres(evenement: { readonly type: string }, envoiMessage: boolean): boolean {
  return envoiMessage && (evenement.type === "tour" || evenement.type === "documents" || evenement.type === "refus" || evenement.type === "depassee");
}
