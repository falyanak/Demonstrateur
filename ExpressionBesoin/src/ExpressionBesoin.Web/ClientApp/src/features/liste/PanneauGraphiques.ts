import type { Barre, Graphique, Tuile, VueGraphiques } from "./graphiques.ts";

// Panneau « Graphiques » de la page Liste (lot GR2, DEB-Q366, DEB-Q367) : COQUILLE sans décision, chargée par
// `import()` à la première ouverture. Textes et largeurs viennent de graphiques.ts ; ici, seulement le DOM
// (textContent, jamais innerHTML ; largeur des barres posée par le CSSOM). Chaque graphique est un vrai tableau HTML
// (figure, figcaption, en-têtes) : le nombre en texte, la barre en plus, masquée aux lecteurs d'écran.

function el<K extends keyof HTMLElementTagNameMap>(balise: K, classe = "", texte?: string, enfants: readonly Node[] = []): HTMLElementTagNameMap[K] {
  const element = document.createElement(balise);
  if (classe !== "") element.className = classe;
  if (texte !== undefined) element.textContent = texte;
  element.append(...enfants);
  return element;
}

function entete(texte: string, classe = ""): HTMLTableCellElement {
  const th = el("th", classe, texte);
  th.scope = "col";
  return th;
}

function tuile({ libelle, valeur, detail }: Tuile): HTMLDivElement {
  const elements: Node[] = [el("dt", "small text-body-secondary fw-normal", libelle), el("dd", "fs-4 fw-semibold", valeur)];
  if (detail !== null) elements.push(el("dd", "small text-body-secondary", detail));
  return el("div", "graphiques-tuile", undefined, elements);
}

function ligne({ libelle, nombre, largeur }: Barre): HTMLTableRowElement {
  const nom = el("th", "fw-normal", libelle);
  nom.scope = "row";
  const barre = el("div", "graphique-barre");
  barre.style.width = largeur;
  barre.setAttribute("aria-hidden", "true");
  return el("tr", "", undefined, [nom, el("td", "graphique-piste", undefined, [barre]), el("td", "text-end text-nowrap", nombre)]);
}

function figure({ titre, entete: colonne, barres }: Graphique): HTMLElement {
  const tableau = el("table", "table table-sm align-middle mb-0", undefined, [
    el("thead", "", undefined, [el("tr", "", undefined, [entete(colonne), entete("Répartition"), entete("Fiches", "text-end")])]),
    el("tbody", "", undefined, barres.map(ligne)),
  ]);
  return el("figure", "graphique col-lg-6", undefined, [el("figcaption", "fw-semibold mb-1", titre), el("div", "table-responsive", undefined, [tableau])]);
}

/** Panneau rempli SUR PLACE : chiffres, puis les deux graphiques côte à côte sur grand écran. */
export function remplir(panneau: HTMLElement, vue: VueGraphiques): void {
  panneau.replaceChildren(
    el("dl", "graphiques-tuiles", undefined, vue.tuiles.map(tuile)),
    el("div", "row g-3", undefined, vue.graphiques.map(figure)),
  );
}
