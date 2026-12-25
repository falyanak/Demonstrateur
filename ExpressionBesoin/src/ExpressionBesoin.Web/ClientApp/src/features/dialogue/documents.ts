import type { DocumentJointVue, ErreurVue, FormatDocument, LimitesDocumentsVue } from "../../core/contrats.ts";
import { peutModifier, type EtatDialogue } from "./etat.ts";
import { milliers } from "./quota.ts";

// Documents joints à l'ouverture d'une fiche (lot PJ3, plan-v5 §3.2) : fonctions PURES, sans DOM. Le serveur seul juge
// (DEB-Q50) : ici, les textes affichés et une vérification de confort (nombre, poids total, poids par format connu,
// DEB-Q407) sur les limites qu'il annonce (`GET api/documents/limites`) ; format réel et caractères sont jugés par lui.

/** Ce que la page lit d'un fichier choisi (`File` du navigateur) : nom et poids, jamais le contenu. */
export type FichierPese = Pick<File, "name" | "size">;

/** Extensions proposées par le sélecteur de fichiers. */
export const EXTENSIONS_ACCEPTEES = ".txt,.md,.docx";

/** Nom du champ des fichiers dans l'envoi multipart (le serveur lit toute section de fichier, DEB-Q398). */
export const CHAMP_DOCUMENTS = "documents";

/** Indication sous la zone de message tant que des fichiers sont listés sans être envoyés (DEB-Q411). */
export const DOCUMENTS_EN_ATTENTE = "Envoyez ou retirez d'abord les documents.";

/** Attente de la réponse à un envoi : plus longue qu'un tour ordinaire (médiane mesurée : 15 s, plan-v5 §3.7). */
export const LECTURE_EN_COURS = "Lecture des documents en cours… (de 10 à 40 secondes)";

/** Fichier illisible au moment de l'envoi : modifié, déplacé ou supprimé depuis son choix, ou dossier déposé. */
export const FICHIER_ILLISIBLE: ErreurVue = {
  code: "document.fichierIllisible",
  message: "Un fichier de la liste n'est plus lisible (modifié ou déplacé depuis son ajout) : retirez-le, puis joignez-le de nouveau.",
};

/** Espace insécable (U+00A0) des nombres d'une mention, comme `DecisionsDocuments.Nombre` ; le quota, lui, prend U+202F. */
const ESPACE_INSECABLE = "\u00a0";

/** Format annoncé par l'extension, casse ignorée ; `null` si elle n'est pas connue. Pure. */
export function formatDe(nom: string): FormatDocument | null {
  const point = nom.lastIndexOf(".");
  const extension = point < 0 ? "" : nom.slice(point + 1).toLowerCase();
  return extension === "txt" || extension === "md" || extension === "docx" ? extension : null;
}

/**
 * Mention d'un envoi dans le fil (DEB-Q395, DEB-Q405) : MÊME texte que `DecisionsDocuments.Mention`, que l'historique
 * rendra au rechargement (`tests/contrats/mention-documents-reference.json`). Pure.
 */
export function mention(documents: readonly DocumentJointVue[]): string {
  return documents.map((d) => `Document joint : ${d.nom} (${milliers(d.caracteres, ESPACE_INSECABLE)} caractères)`).join("\n");
}

/** Poids lisible : octets sous 1 Ko, sinon Ko ou Mo à une décimale, arrondi VERS LE HAUT (un dépassement se voit). Pure. */
export function poids(octets: number): string {
  if (octets < 1024) return `${octets} octet${octets < 2 ? "" : "s"}`;
  const [unite, nom] = octets < 1048576 ? [1024, "Ko"] : [1048576, "Mo"];
  const dixiemes = Math.ceil((octets * 10) / unite);
  const decimale = dixiemes % 10;
  return `${Math.floor(dixiemes / 10)}${decimale === 0 ? "" : `,${decimale}`} ${nom}`;
}

/** Limites annoncées par le serveur, en une phrase. Pure. */
export function texteLimites(limites: LimitesDocumentsVue): string {
  const { txt, md, docx } = limites.octetsMaxParFormat;
  const nombre = limites.fichiersMax === 1 ? "1 fichier" : `${limites.fichiersMax} fichiers au plus`;
  return `${nombre}, ${milliers(limites.caracteresMax)} caractères en tout ; txt (${poids(txt)}), md (${poids(md)}) ou docx (${poids(docx)}). PDF non accepté pour l'instant.`;
}

/**
 * Vérification de confort (DEB-Q407) : un message par écart, aucun sans limites connues (DEB-Q414). Un poids total au-delà
 * du plafond de la requête sera toujours refusé par le serveur (la requête pèse plus que ses fichiers). Un écart ferme
 * l'envoi : il n'est donc relevé que si le refus est CERTAIN. Un docx nommé `.txt` ou `.md` est lu comme un docx par le
 * serveur (DEB-Q387) : sous le plafond du docx, lui seul peut trancher (DEB-Q418). Pure.
 */
export function ecarts(fichiers: readonly FichierPese[], limites: LimitesDocumentsVue | null): string[] {
  if (limites === null) return [];
  const resultat: string[] = [];
  if (fichiers.length > limites.fichiersMax) resultat.push(`${fichiers.length} fichiers joints pour ${limites.fichiersMax} au plus.`);
  const total = fichiers.reduce((somme, fichier) => somme + fichier.size, 0);
  if (total > limites.octetsMaxEnvoi) resultat.push(`${poids(total)} en tout pour ${poids(limites.octetsMaxEnvoi)} au plus.`);
  for (const fichier of fichiers) {
    const format = formatDe(fichier.name);
    if (format === null) continue;
    const max = limites.octetsMaxParFormat[format];
    if (fichier.size > Math.max(max, limites.octetsMaxParFormat.docx)) resultat.push(`${fichier.name} : ${poids(fichier.size)} pour ${poids(max)} au plus (${format}).`);
  }
  return resultat;
}

/** Zone des documents montrée (DEB-Q412) : fiche modifiable, par cette personne (lot AC2), dont la conversation est vide. Pure. */
export function documentsOfferts(etat: EtatDialogue): boolean {
  return etat.fiche !== null && etat.fiche.modifiable && peutModifier(etat) && etat.conversation.length === 0;
}

/** Ajouter ou retirer un fichier : zone montrée, aucune requête en cours. Pure. */
export function peutJoindre(etat: EtatDialogue): boolean {
  return documentsOfferts(etat) && !etat.attente;
}

/** « Envoyer les documents » : au moins un fichier et aucun écart connu. Pure. */
export function peutEnvoyerDocuments(etat: EtatDialogue): boolean {
  return peutJoindre(etat) && etat.fichiers.length > 0 && ecarts(etat.fichiers, etat.limites).length === 0;
}

/** Fichiers listés, pas encore envoyés : un message parti avant eux fermerait l'envoi de documents (DEB-Q411). Pure. */
export function documentsEnAttente(etat: EtatDialogue): boolean {
  return documentsOfferts(etat) && etat.fichiers.length > 0;
}

/** Limites à charger après la consultation : seulement si la zone est montrée, une seule fois. Pure. */
export function limitesAcharger(etat: EtatDialogue): boolean {
  return documentsOfferts(etat) && etat.limites === null;
}
