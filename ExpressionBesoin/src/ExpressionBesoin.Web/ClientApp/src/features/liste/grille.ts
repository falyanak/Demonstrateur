import { SANS_CATEGORIE } from "../../core/categorie.ts";
import type { ResumeVue, Statut } from "../../core/contrats.ts";
import { badgeStatut } from "../../core/statuts.ts";

// Grille de la page Liste (lot X2, DEB-Q273, DEB-Q275) : tri et filtres PURS sur les résumés déjà chargés, sans DOM,
// sans requête, sans dépendance. Aucune règle métier : statut et catégorie viennent du serveur, seul leur affichage
// est comparé. Coût : les clés (textes normalisés, instants, libellés) sont calculées UNE fois par chargement
// (`indexer`) ; chaque frappe ou clic ne fait que filtrer puis trier des clés déjà prêtes (`appliquer`).
// Colonne « Login Windows » (lot Y2, DEB-Q307) : login du créateur reçu du serveur (`creePar`, DEB-Q306), affiché tel
// quel, trié et filtré comme N°, Intitulé et Demandeur ; absent (fiche antérieure à Y) : toujours en fin.
// Colonne « Temps de l'assistant » (lot TC2, DEB-Q355, DEB-Q356) : temps cumulé reçu du serveur (`tempsCumuleMs`), trié
// sur la valeur reçue (jamais sur son texte), absent en fin ; filtre « au moins N s » : entier saisi, comparé en ms.
// Colonne « Modèle » (lot HY13, DEB-Q453) : modèles d'IA reçus du serveur (`modeles`), triés sur leurs noms à la suite, absents
// en fin ; filtre par liste des modèles présents : une fiche passée d'un modèle à l'autre sort pour CHACUN des siens.

export type Colonne = "numero" | "intitule" | "demandeur" | "creePar" | "tempsCumule" | "modele" | "creeeLe" | "statut" | "categorie";
export type Sens = "croissant" | "decroissant";
export interface Tri { readonly colonne: Colonne; readonly sens: Sens }

/** Colonnes filtrées par « contient » (casse et accents ignorés). */
export type ChampTexte = "numero" | "intitule" | "demandeur" | "creePar";

/** Valeur « tous » des listes Statut et Catégorie. */
export const TOUS = "";
/** Valeur de la liste Catégorie pour les fiches sans classement : jamais un code du catalogue (lettres seules). */
export const CATEGORIE_ABSENTE = "-";
/** Valeur de la liste Modèle pour les fiches dont aucun modèle n'est connu : jamais le nom d'un modèle. */
export const MODELE_ABSENT = "-";
const SANS_MODELE = "Sans modèle";

export interface Filtres {
  readonly numero: string;
  readonly intitule: string;
  readonly demandeur: string;
  readonly creePar: string;
  /**
   * Seuil « au moins N s » de la colonne Temps de l'assistant (DEB-Q356), texte TEL QUE SAISI : vide, ou toute saisie qui
   * n'est pas un entier ≥ 0, ne filtre rien (`seuilMs`).
   */
  readonly seuil: string;
  /** `TOUS`, `MODELE_ABSENT` ou le nom d'un modèle présent dans la liste chargée. */
  readonly modele: string;
  /** `TOUS` ou un statut du contrat. */
  readonly statut: Statut | typeof TOUS;
  /** `TOUS`, `CATEGORIE_ABSENTE` ou un code de catégorie présent dans la liste chargée. */
  readonly categorie: string;
}

/**
 * État de la grille : gardé pour l'onglet, dans son stockage de session (DEB-Q277, qui révise DEB-Q276) : retrouvé au
 * retour arrière, à l'actualisation et au retour par le lien de l'en-tête ; remis à zéro par « Réinitialiser ».
 */
export interface EtatGrille {
  /** `null` : ordre du serveur, plus récente d'abord (DEB-Q63). */
  readonly tri: Tri | null;
  readonly filtres: Filtres;
}

export const GRILLE_INITIALE: EtatGrille = {
  tri: null,
  filtres: { numero: "", intitule: "", demandeur: "", creePar: "", seuil: "", modele: TOUS, statut: TOUS, categorie: TOUS },
};

export type EvenementGrille =
  | { readonly type: "trier"; readonly colonne: Colonne }
  | { readonly type: "texte"; readonly champ: ChampTexte; readonly valeur: string }
  | { readonly type: "seuil"; readonly valeur: string }
  | { readonly type: "modele"; readonly valeur: string }
  | { readonly type: "statut"; readonly valeur: string }
  | { readonly type: "categorie"; readonly valeur: string }
  | { readonly type: "reinitialiser" };

/** Colonnes de la grille, dans l'ordre de l'écran (la colonne Actions, ni triée ni filtrée, suit). */
export const COLONNES: readonly { readonly colonne: Colonne; readonly titre: string }[] = [
  { colonne: "numero", titre: "N°" },
  { colonne: "intitule", titre: "Intitulé" },
  { colonne: "demandeur", titre: "Demandeur" },
  { colonne: "creePar", titre: "Login Windows" },
  { colonne: "tempsCumule", titre: "Temps de l'assistant" },
  { colonne: "modele", titre: "Modèle" },
  { colonne: "creeeLe", titre: "Créée le" },
  { colonne: "statut", titre: "Statut" },
  { colonne: "categorie", titre: "Catégorie" },
];

/** Filtre d'une colonne : « contient » sur un champ, seuil « au moins N s », listes Modèle, Statut et Catégorie, ou aucun. */
export type FiltreColonne =
  | { readonly type: "texte"; readonly champ: ChampTexte }
  | { readonly type: "seuil" }
  | { readonly type: "modele" }
  | { readonly type: "statut" }
  | { readonly type: "categorie" }
  | null;

/** Filtre de chaque colonne ; « Créée le » : tri seulement (DEB-Q275). */
export const FILTRES: Readonly<Record<Colonne, FiltreColonne>> = {
  numero: { type: "texte", champ: "numero" },
  intitule: { type: "texte", champ: "intitule" },
  demandeur: { type: "texte", champ: "demandeur" },
  creePar: { type: "texte", champ: "creePar" },
  tempsCumule: { type: "seuil" },
  modele: { type: "modele" },
  creeeLe: null,
  statut: { type: "statut" },
  categorie: { type: "categorie" },
};

export const AUCUNE_CORRESPONDANCE = "Aucune fiche ne correspond aux filtres.";

/** Statuts dans l'ordre du cycle de vie (plan §3), pour la liste Statut. */
const STATUTS: readonly Statut[] = ["Brouillon", "Soumise", "ACompleter", "Validee", "Refusee"];

function estStatut(valeur: string): valeur is Statut {
  return (STATUTS as readonly string[]).includes(valeur);
}

/** Sens suivant d'une colonne : croissant, décroissant, puis ordre du serveur ; une autre colonne repart en croissant. */
function triSuivant(tri: Tri | null, colonne: Colonne): Tri | null {
  if (tri === null || tri.colonne !== colonne) return { colonne, sens: "croissant" };
  return tri.sens === "croissant" ? { colonne, sens: "decroissant" } : null;
}

function estColonne(valeur: unknown): valeur is Colonne {
  return COLONNES.some((entree) => entree.colonne === valeur);
}

/** Réducteur de la grille. Pur. */
export function reduireGrille(etat: EtatGrille, evenement: EvenementGrille): EtatGrille {
  switch (evenement.type) {
    case "trier":
      return { ...etat, tri: triSuivant(etat.tri, evenement.colonne) };
    case "texte":
      return { ...etat, filtres: { ...etat.filtres, [evenement.champ]: evenement.valeur } };
    case "seuil":
      return { ...etat, filtres: { ...etat.filtres, seuil: evenement.valeur } };
    case "modele":
      return { ...etat, filtres: { ...etat.filtres, modele: evenement.valeur } };
    case "statut":
      return { ...etat, filtres: { ...etat.filtres, statut: estStatut(evenement.valeur) ? evenement.valeur : TOUS } };
    case "categorie":
      return { ...etat, filtres: { ...etat.filtres, categorie: evenement.valeur } };
    case "reinitialiser":
      return GRILLE_INITIALE;
  }
}

/** Texte comparé par « contient » : sans accents (décomposition NFD, marques retirées), en minuscules. Pure. */
export function normaliser(texte: string): string {
  return texte.normalize("NFD").replace(/\p{M}/gu, "").toLocaleLowerCase("fr");
}

/** Comparaison des textes à la française, nombres compris (« EB-2026-0010 » après « EB-2026-0009 »). Créée une fois. */
const COLLATION = new Intl.Collator("fr", { numeric: true });

/** Clés d'une ligne, calculées une fois par chargement ; `null` : valeur absente, toujours en fin de tri. */
interface Entree {
  /** Position dans l'ordre du serveur : départage de tout tri (tri STABLE dans les deux sens). */
  readonly rang: number;
  readonly tri: Readonly<Record<Colonne, string | number | null>>;
  readonly cherche: Readonly<Record<ChampTexte, string | null>>;
  readonly statut: Statut;
  readonly categorie: string | null;
  /** Temps cumulé reçu (ms), comparé au seuil ; `null` : sans temps, exclu dès qu'un seuil est actif (DEB-Q356). */
  readonly temps: number | null;
  /** Modèles reçus, dans leur ordre ; vide : aucun connu. */
  readonly modeles: readonly string[];
}

export interface OptionGrille { readonly valeur: string; readonly libelle: string }

export interface IndexGrille {
  readonly entrees: readonly Entree[];
  /** Liste Catégorie : catégories PRÉSENTES dans la liste chargée (aucune requête), puis « Sans catégorie » s'il y a lieu. */
  readonly categories: readonly OptionGrille[];
  /** Liste Modèle (lot HY13) : modèles PRÉSENTS dans la liste chargée, puis « Sans modèle » s'il y a lieu. */
  readonly modeles: readonly OptionGrille[];
}

function instant(texte: string): number | null {
  const valeur = Date.parse(texte);
  return Number.isNaN(valeur) ? null : valeur;
}

/** Texte des modèles d'une fiche (lot HY13), clé du tri : noms séparés par une virgule ; `null` si aucun. Pure. */
export function texteModeles(modeles: readonly string[]): string | null {
  return modeles.length === 0 ? null : modeles.join(", ");
}

/** Options des modèles présents, dans l'ordre alphabétique, puis « Sans modèle » si une fiche n'en a aucun. Pure. */
function modelesPresents(resumes: readonly ResumeVue[]): OptionGrille[] {
  const options = [...new Set(resumes.flatMap((resume) => resume.modeles))]
    .sort(COLLATION.compare)
    .map((modele) => ({ valeur: modele, libelle: modele }));
  return resumes.some((resume) => resume.modeles.length === 0) ? [...options, { valeur: MODELE_ABSENT, libelle: SANS_MODELE }] : options;
}

/** Index des résumés, dans l'ordre du serveur. Pur. */
export function indexer(resumes: readonly ResumeVue[]): IndexGrille {
  const entrees = resumes.map((resume, rang): Entree => ({
    rang,
    tri: {
      numero: resume.numero,
      intitule: resume.intitule,
      demandeur: resume.demandeur,
      creePar: resume.creePar,
      tempsCumule: resume.tempsCumuleMs,
      modele: texteModeles(resume.modeles),
      creeeLe: instant(resume.creeeLe),
      statut: badgeStatut(resume.statut).texte,
      categorie: resume.classement?.libelle ?? null,
    },
    cherche: {
      numero: resume.numero === null ? null : normaliser(resume.numero),
      intitule: resume.intitule === null ? null : normaliser(resume.intitule),
      demandeur: normaliser(resume.demandeur),
      creePar: resume.creePar === null ? null : normaliser(resume.creePar),
    },
    statut: resume.statut,
    categorie: resume.classement?.categorie ?? null,
    temps: resume.tempsCumuleMs,
    modeles: resume.modeles,
  }));
  const presentes = new Map<string, string>();
  let absente = false;
  for (const resume of resumes) {
    if (resume.classement === null) absente = true;
    else if (!presentes.has(resume.classement.categorie)) presentes.set(resume.classement.categorie, resume.classement.libelle);
  }
  const categories = [...presentes]
    .map(([valeur, libelle]) => ({ valeur, libelle }))
    .sort((a, b) => COLLATION.compare(a.libelle, b.libelle) || (a.valeur < b.valeur ? -1 : a.valeur > b.valeur ? 1 : 0));
  return {
    entrees,
    categories: absente ? [...categories, { valeur: CATEGORIE_ABSENTE, libelle: SANS_CATEGORIE }] : categories,
    modeles: modelesPresents(resumes),
  };
}

/** Options de la liste Statut : « Tous », puis les cinq statuts dans l'ordre du cycle de vie. */
export const OPTIONS_STATUT: readonly OptionGrille[] = [
  { valeur: TOUS, libelle: "Tous" },
  ...STATUTS.map((statut) => ({ valeur: statut, libelle: badgeStatut(statut).texte })),
];

/** Options de la liste Catégorie : « Toutes », puis celles de l'index. Pure. */
export function optionsCategorie(index: IndexGrille): OptionGrille[] {
  return [{ valeur: TOUS, libelle: "Toutes" }, ...index.categories];
}

/** Options de la liste Modèle (lot HY13) : « Tous », puis celles de l'index. Pure. */
export function optionsModele(index: IndexGrille): OptionGrille[] {
  return [{ valeur: TOUS, libelle: "Tous" }, ...index.modeles];
}

/** Valeur gardée si la liste l'offre encore, « tous » sinon. */
function offerte(valeur: string, options: readonly OptionGrille[]): string {
  return options.some((option) => option.valeur === valeur) ? valeur : TOUS;
}

/**
 * État gardé après un rechargement (retour arrière, ménage) : une catégorie ou un modèle choisi qui n'est plus dans la liste
 * chargée n'a plus d'option ; le filtre repasse à « tous » plutôt que de cacher toutes les lignes. Même état si rien ne
 * change. Pure.
 */
export function ajuster(etat: EtatGrille, index: IndexGrille): EtatGrille {
  const categorie = offerte(etat.filtres.categorie, index.categories);
  const modele = offerte(etat.filtres.modele, index.modeles);
  if (categorie === etat.filtres.categorie && modele === etat.filtres.modele) return etat;
  return { ...etat, filtres: { ...etat.filtres, categorie, modele } };
}

/**
 * Seuil en ms d'une saisie « au moins N s » (DEB-Q356) : chiffres seuls, espaces autour ignorés (N × 1000) ; vide ou
 * toute autre saisie (signe, décimale, lettre) : `null`, aucun filtre. Pure.
 */
export function seuilMs(saisie: string): number | null {
  const texteSeuil = saisie.trim();
  return /^[0-9]+$/.test(texteSeuil) ? Number(texteSeuil) * 1000 : null;
}

function contient(cible: string | null, requete: string): boolean {
  return requete === "" || (cible !== null && cible.includes(requete));
}

/** Une fiche mixte est retenue pour chacun de ses modèles ; `MODELE_ABSENT` : aucun modèle connu. */
function porteModele(modeles: readonly string[], filtre: string): boolean {
  return filtre === TOUS || (filtre === MODELE_ABSENT ? modeles.length === 0 : modeles.includes(filtre));
}

function comparerCles(a: string | number, b: string | number): number {
  return typeof a === "number" && typeof b === "number" ? a - b : COLLATION.compare(String(a), String(b));
}

/**
 * Rangs (ordre du serveur) des lignes retenues par les filtres, combinés par ET, dans l'ordre du tri. Valeurs absentes
 * en fin quel que soit le sens ; égalités départagées par l'ordre du serveur. Pure.
 */
export function appliquer(index: IndexGrille, etat: EtatGrille): number[] {
  const { filtres, tri } = etat;
  const requetes = {
    numero: normaliser(filtres.numero.trim()),
    intitule: normaliser(filtres.intitule.trim()),
    demandeur: normaliser(filtres.demandeur.trim()),
    creePar: normaliser(filtres.creePar.trim()),
  };
  const seuil = seuilMs(filtres.seuil);
  const retenues = index.entrees.filter((entree) =>
    contient(entree.cherche.numero, requetes.numero)
    && contient(entree.cherche.intitule, requetes.intitule)
    && contient(entree.cherche.demandeur, requetes.demandeur)
    && contient(entree.cherche.creePar, requetes.creePar)
    && (seuil === null || (entree.temps !== null && entree.temps >= seuil))
    && porteModele(entree.modeles, filtres.modele)
    && (filtres.statut === TOUS || entree.statut === filtres.statut)
    && (filtres.categorie === TOUS || (entree.categorie ?? CATEGORIE_ABSENTE) === filtres.categorie));
  if (tri === null) return retenues.map((entree) => entree.rang);
  const signe = tri.sens === "croissant" ? 1 : -1;
  return retenues
    .sort((a, b) => {
      const x = a.tri[tri.colonne];
      const y = b.tri[tri.colonne];
      if (x === null || y === null) return x === y ? a.rang - b.rang : x === null ? 1 : -1;
      return signe * Math.sign(comparerCles(x, y)) || a.rang - b.rang;
    })
    .map((entree) => entree.rang);
}

/** Valeur de `aria-sort` de l'en-tête ; `null` : attribut retiré (colonne non triée). Pure. */
export function ariaSort(tri: Tri | null, colonne: Colonne): "ascending" | "descending" | null {
  if (tri === null || tri.colonne !== colonne) return null;
  return tri.sens === "croissant" ? "ascending" : "descending";
}

/**
 * Clé de la grille dans le stockage de session de l'onglet (DEB-Q277) ; préfixée par l'application, l'origine
 * `https://localhost` étant partagée par les sous-applications du serveur.
 */
export const CLE_STOCKAGE = "Demonstrateur.grilleListe";

function estObjet(valeur: unknown): valeur is Readonly<Record<string, unknown>> {
  return typeof valeur === "object" && valeur !== null && !Array.isArray(valeur);
}

function texte(valeur: unknown): string {
  return typeof valeur === "string" ? valeur : "";
}

/** Texte à stocker pour l'état de la grille. Pur. */
export function versStockage(etat: EtatGrille): string {
  return JSON.stringify(etat);
}

/**
 * Grille relue du stockage de session (`null` : rien de stocké) : texte illisible, ou toute partie absente ou
 * illisible, reprend sa valeur initiale, jamais d'exception ; la catégorie et le modèle sont contrôlés ensuite par `ajuster`. Un état
 * écrit avant TC2 (sans seuil) se relit avec un seuil vide (DEB-Q356), avant HY13 (sans modèle) sur « Tous ». Pure.
 */
export function depuisStockage(stocke: string | null): EtatGrille {
  let grille: unknown;
  try {
    grille = stocke === null ? null : JSON.parse(stocke);
  } catch {
    return GRILLE_INITIALE;
  }
  if (!estObjet(grille)) return GRILLE_INITIALE;
  const tri = grille["tri"];
  const filtres = estObjet(grille["filtres"]) ? grille["filtres"] : {};
  const statut = texte(filtres["statut"]);
  return {
    tri: estObjet(tri) && estColonne(tri["colonne"]) && (tri["sens"] === "croissant" || tri["sens"] === "decroissant")
      ? { colonne: tri["colonne"], sens: tri["sens"] }
      : null,
    filtres: {
      numero: texte(filtres["numero"]),
      intitule: texte(filtres["intitule"]),
      demandeur: texte(filtres["demandeur"]),
      creePar: texte(filtres["creePar"]),
      seuil: texte(filtres["seuil"]),
      modele: texte(filtres["modele"]),
      statut: estStatut(statut) ? statut : TOUS,
      categorie: texte(filtres["categorie"]),
    },
  };
}

/** Valeur affichée par le champ ou la liste de filtre d'une colonne (resynchronisée après « Réinitialiser »). Pure. */
export function valeurDuFiltre(filtre: NonNullable<FiltreColonne>, filtres: Filtres): string {
  switch (filtre.type) {
    case "texte":
      return filtres[filtre.champ];
    case "seuil":
      return filtres.seuil;
    case "modele":
      return filtres.modele;
    case "statut":
      return filtres.statut;
    case "categorie":
      return filtres.categorie;
  }
}

/** Repère visuel du sens (masqué aux lecteurs d'écran, qui lisent `aria-sort`). Pure. */
export function indicateurTri(tri: Tri | null, colonne: Colonne): string {
  const sens = ariaSort(tri, colonne);
  return sens === null ? "" : sens === "ascending" ? "▲" : "▼";
}

/** Compteur « n fiches sur m » (0 et 1 au singulier). Pur. */
export function compteur(visibles: number, total: number): string {
  return `${visibles} ${visibles > 1 ? "fiches" : "fiche"} sur ${total}`;
}
