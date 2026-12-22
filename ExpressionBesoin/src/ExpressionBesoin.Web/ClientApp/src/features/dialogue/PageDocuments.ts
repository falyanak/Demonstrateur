import type { Issue } from "../../core/api.ts";
import type { TourVue } from "../../core/contrats.ts";
import { CHAMP_DOCUMENTS, documentsOfferts, ecarts, EXTENSIONS_ACCEPTEES, FICHIER_ILLISIBLE, peutEnvoyerDocuments, peutJoindre, poids, texteLimites } from "./documents.ts";
import type { EtatDialogue } from "./etat.ts";
import { bouton, el, type Atelier } from "./PageParties.ts";

// Zone « documents joints » (lot PJ3, DEB-Q376, DEB-Q406) : COQUILLE sans décision, commune aux deux maquettes. Fichiers
// choisis ou déposés → liste retirable → « Envoyer les documents » ; tout est décidé par documents.ts et le réducteur.

/** Bouton « Joindre un document » : reprend le focus après un ajout ou un retrait (la page est reconstruite). */
const BOUTON_JOINDRE = "joindre-document";

/** Limites et écarts : remplis sur place à l'arrivée des limites, sans reconstruire la page (focus gardé). */
export const VERIFICATION_DOCUMENTS = "verification-documents";

/** Vrai si le glisser transporte des fichiers (et non du texte). */
function porteFichiers(evenement: DragEvent): boolean {
  return evenement.dataTransfer?.types.includes("Files") === true;
}

function ajouter(a: Atelier, fichiers: readonly File[]): void {
  if (fichiers.length === 0) return;
  a.appliquer({ type: "fichiersAjoutes", fichiers }, true);
  document.getElementById(BOUTON_JOINDRE)?.focus();
}

/**
 * Octets relus au moment de l'envoi : un fichier modifié ou déplacé depuis son choix échoue ICI, avec son message, et non
 * dans `fetch`, où il passerait pour un serveur injoignable.
 */
async function envoyer(a: Atelier): Promise<Issue<TourVue>> {
  const corps = new FormData();
  try {
    for (const fichier of a.etat().fichiers) corps.append(CHAMP_DOCUMENTS, new Blob([await fichier.arrayBuffer()]), fichier.name);
  } catch {
    return { ok: false, statut: 0, erreur: FICHIER_ILLISIBLE };
  }
  return a.client.joindreDocuments(a.id, corps);
}

/** Contenu du bloc des limites et des écarts (rouge d'emphase : `text-danger` passe sous 4,5:1 sur le gris de la colonne) ; rend l'élément reçu, mis à jour. */
export function remplirVerification(bloc: HTMLElement, etat: EtatDialogue): HTMLElement {
  bloc.replaceChildren(
    ...(etat.limites === null ? [] : [el("div", "form-text mt-0", texteLimites(etat.limites))]),
    ...ecarts(etat.fichiers, etat.limites).map((ecart) => el("div", "small text-danger-emphasis", ecart)),
  );
  return bloc;
}

/** Zone des documents ; rien si elle n'est pas offerte (DEB-Q412). */
export function rendreDocuments(a: Atelier): HTMLElement[] {
  const etat = a.etat();
  if (!documentsOfferts(etat)) return [];
  const champ = el("input", "d-none", undefined, { type: "file", multiple: "", accept: EXTENSIONS_ACCEPTEES, tabindex: "-1", "aria-hidden": "true" });
  champ.addEventListener("change", () => ajouter(a, [...(champ.files ?? [])]));
  const joindre = a.commande(bouton("Joindre un document", "btn-sm btn-outline-primary", () => champ.click()), peutJoindre);
  joindre.id = BOUTON_JOINDRE;
  joindre.setAttribute("aria-describedby", VERIFICATION_DOCUMENTS);
  const lignes = etat.fichiers.map((fichier, rang) => {
    const retirer = a.commande(
      bouton("Retirer", "btn-sm btn-outline-secondary py-0", () => {
        a.appliquer({ type: "fichierRetire", rang }, true);
        document.getElementById(BOUTON_JOINDRE)?.focus();
      }),
      peutJoindre,
    );
    retirer.setAttribute("aria-label", `Retirer ${fichier.name}`);
    return el("li", "d-flex align-items-center gap-2 mb-1", undefined, {}, [
      el("span", "text-truncate", fichier.name, { title: fichier.name }),
      el("span", "text-body-secondary text-nowrap", poids(fichier.size)),
      retirer,
    ]);
  });
  const liste = lignes.length === 0 ? [] : [el("ul", "list-unstyled small mb-1", undefined, { "aria-label": "Documents à envoyer" }, lignes)];
  const envoi = lignes.length === 0 ? [] : [
    a.commande(
      bouton("Envoyer les documents", "btn-sm btn-primary", () => void a.executer(() => envoyer(a), (tour) => ({ type: "documents", tour }), true, true)),
      peutEnvoyerDocuments,
    ),
  ];
  return [
    el("div", "zone-documents rounded p-2 mb-2", undefined, { role: "group", "aria-label": "Documents joints" }, [
      ...liste,
      el("div", "d-flex flex-wrap align-items-center gap-2", undefined, {}, [joindre, ...envoi, el("span", "form-text mt-0", "ou déposez vos fichiers ici"), champ]),
      remplirVerification(el("div", "", undefined, { id: VERIFICATION_DOCUMENTS, role: "status" }), etat),
    ]),
  ];
}

/** Dépôt de fichiers sur toute la colonne de la conversation, tant que la zone est offerte. */
export function accepterDepot(a: Atelier, colonne: HTMLElement): void {
  if (!documentsOfferts(a.etat())) return;
  const survoler = (actif: boolean) => colonne.classList.toggle("depot-actif", actif);
  colonne.addEventListener("dragover", (evenement) => {
    if (!porteFichiers(evenement) || !peutJoindre(a.etat())) return;
    evenement.preventDefault();
    survoler(true);
  });
  colonne.addEventListener("dragleave", (evenement) => {
    if (!(evenement.relatedTarget instanceof Node && colonne.contains(evenement.relatedTarget))) survoler(false);
  });
  colonne.addEventListener("drop", (evenement) => {
    survoler(false);
    if (!porteFichiers(evenement)) return;
    evenement.preventDefault();
    ajouter(a, [...(evenement.dataTransfer?.files ?? [])]);
  });
}

/**
 * Fichier lâché hors de la zone : sans cette garde, le navigateur quitterait la page pour l'ouvrir et la saisie en cours
 * serait perdue. Posée une fois par la page.
 */
export function ignorerDepotsHorsZone(): void {
  document.addEventListener("dragover", (evenement) => {
    if (evenement.defaultPrevented || !porteFichiers(evenement)) return;
    evenement.preventDefault();
    if (evenement.dataTransfer !== null) evenement.dataTransfer.dropEffect = "none";
  });
  document.addEventListener("drop", (evenement) => {
    if (porteFichiers(evenement)) evenement.preventDefault();
  });
}
