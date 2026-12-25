import { describe, expect, it } from "vitest";

// Politique de contenu (lot AC3b, DEB-Q442) : hors du poste, le navigateur bloque tout style posé par ATTRIBUT, tout script en
// ligne et tout code évalué, sans erreur de compilation ni de test. Garde-fou mécanique : les sources sont lues, commentaires
// retirés ; une largeur calculée se pose par le CSSOM (`element.style.width = …`), que la politique admet.

const sources = import.meta.glob<string>("../src/**/*.ts", { query: "?raw", import: "default", eager: true });

const interdits: readonly (readonly [string, RegExp])[] = [
  ["attribut style", /\bstyle:|["'`]style["'`]|\bcssText\b|<style/],
  ["HTML interprété", /\b(?:innerHTML|outerHTML|insertAdjacentHTML|srcdoc)\b/],
  ["code évalué", /\beval\(|\bnew Function\b|javascript:/],
  ["adresse blob:", /\bcreateObjectURL\b|\bblob:/],
];

/** Constructions qu'interdit la politique dans `source`, commentaires retirés. Pure. */
function fautes(source: string): string[] {
  const code = source.replace(/\/\*[\s\S]*?\*\/|(?<!:)\/\/.*$/gm, "");
  return interdits.filter(([, motif]) => motif.test(code)).map(([nom]) => nom);
}

describe("sources du front compatibles avec la politique de contenu", () => {
  it("aucune construction interdite", () => {
    const trouvees = Object.entries(sources).flatMap(([fichier, source]) => fautes(source).map((faute) => `${fichier} : ${faute}`));
    expect(Object.keys(sources).length).toBeGreaterThan(20);
    expect(trouvees).toEqual([]);
  });

  it.each([
    ['el("div", "progress-bar", undefined, { style: `width: 40%` })', ["attribut style"]],
    ['barre.setAttribute("style", largeur)', ["attribut style"]],
    ["zone.innerHTML = texte", ["HTML interprété"]],
    ["new Function(texte)()", ["code évalué"]],
    ["lien.href = URL.createObjectURL(fichier)", ["adresse blob:"]],
    ["barre.style.width = largeur; // jamais innerHTML", []],
    ["/* { style: x } */ racine.style.setProperty(nom, valeur)", []],
  ])("témoin : %s", (source, attendu) => {
    expect(fautes(source)).toEqual(attendu);
  });
});
