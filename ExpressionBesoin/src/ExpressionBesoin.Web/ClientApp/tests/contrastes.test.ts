import { compile } from "sass";
import { beforeAll, describe, expect, it } from "vitest";

// Contrastes mesurés (E6, DEB-Q171, RGAA 3.2 et 3.3) : main.scss compilé par le Sass du projet, valeurs RÉELLES des
// variables de Bootstrap et du projet dans les deux thèmes (aucune couleur recopiée) ; rapport de contraste WCAG 2
// (luminance relative) sur les paires effectivement affichées : texte ≥ 4,5:1 (RGAA 3.2), bordure de champ et focus
// ≥ 3:1 (RGAA 3.3). E6b (DEB-Q174) : boutons désactivés compris, lisibles eux aussi. E6c (DEB-Q175, DEB-Q176) : bordure
// des boutons désactivés ≥ 3:1 ; barre d'application colorée, mesurée avec ses propres variables. E7 (DEB-Q184) :
// remplissage violet de la jauge contre ses deux pistes (en-tête de la fiche, colonne Dialogue) ≥ 3:1.

type Rvb = readonly [number, number, number];
interface Couleur {
  readonly rvb: Rvb;
  readonly alpha: number;
}

// ---- Calcul (pur) --------------------------------------------------------------------------------------------------

function lireCouleur(texte: string): Couleur {
  const t = texte.trim().toLowerCase();
  const hex = /^#([0-9a-f]{3}|[0-9a-f]{6})$/.exec(t);
  if (hex !== null) {
    const h = hex[1] ?? "";
    const plein = h.length === 3 ? [...h].map((c) => c + c).join("") : h;
    return { rvb: [0, 2, 4].map((i) => parseInt(plein.slice(i, i + 2), 16)) as unknown as Rvb, alpha: 1 };
  }
  // rgb() et rgba(), virgules ou espaces, composantes en nombres ou en pourcentages (forme émise par Sass).
  const rgba = /^rgba?\(([^)]*)\)$/.exec(t);
  if (rgba !== null) {
    const parties = (rgba[1] ?? "").split(/[\s,/]+/).filter((p) => p !== "");
    const composante = (p: string) => (p.endsWith("%") ? (Number(p.slice(0, -1)) * 255) / 100 : Number(p));
    const alpha = (p: string | undefined) => (p === undefined ? 1 : p.endsWith("%") ? Number(p.slice(0, -1)) / 100 : Number(p));
    const [r, v, b, a] = parties;
    const rvb = [r, v, b].map((p) => composante(p ?? "")) as unknown as Rvb;
    if (parties.length >= 3 && parties.length <= 4 && rvb.every((c) => Number.isFinite(c))) return { rvb, alpha: alpha(a) };
  }
  throw new Error(`couleur illisible : « ${texte} »`);
}

/** Couleur posée sur un fond opaque (composition alpha dans l'espace sRGB, comme le navigateur). */
function surFond(couleur: Couleur, fond: Rvb): Rvb {
  const a = couleur.alpha;
  return [0, 1, 2].map((i) => a * (couleur.rvb[i] ?? 0) + (1 - a) * (fond[i] ?? 0)) as unknown as Rvb;
}

function luminance(rvb: Rvb): number {
  const [r, v, b] = rvb.map((c) => {
    const s = c / 255;
    return s <= 0.04045 ? s / 12.92 : ((s + 0.055) / 1.055) ** 2.4;
  }) as unknown as Rvb;
  return 0.2126 * r + 0.7152 * v + 0.0722 * b;
}

function rapport(premier: Rvb, second: Rvb): number {
  const [clair, fonce] = [luminance(premier), luminance(second)].sort((x, y) => y - x) as [number, number];
  return (clair + 0.05) / (fonce + 0.05);
}

describe("rapport de contraste (valeurs de référence WCAG)", () => {
  it.each([
    ["#000000", "#ffffff", 21],
    ["#777777", "#ffffff", 4.48],
    ["#ffffff", "#ffffff", 1],
    ["#767676", "#ffffff", 4.54],
  ])("%s sur %s → %s", (texte, fond, attendu) => {
    expect(rapport(lireCouleur(texte).rvb, lireCouleur(fond).rvb)).toBeCloseTo(attendu, 2);
  });

  it("lecture des formes émises : hexadécimal court, rgb en pourcentages, rgba", () => {
    expect(lireCouleur("#fff").rvb).toEqual([255, 255, 255]);
    expect(lireCouleur("rgb(100%, 0%, 50%)").rvb).toEqual([255, 0, 127.5]);
    expect(lireCouleur("rgba(33, 37, 41, 0.75)")).toEqual({ rvb: [33, 37, 41], alpha: 0.75 });
    expect(() => lireCouleur("var(--x)")).toThrow();
  });

  it("composition alpha : noir à 50 % sur blanc → gris moyen (127,5)", () => {
    expect(surFond(lireCouleur("rgba(0, 0, 0, 0.5)"), [255, 255, 255])).toEqual([127.5, 127.5, 127.5]);
  });
});

// ---- Lecture du CSS compilé ------------------------------------------------------------------------------------------

interface Bloc {
  readonly selecteurs: readonly string[];
  readonly declarations: ReadonlyMap<string, string>;
}

function blocs(css: string): Bloc[] {
  const sansCommentaires = css.replace(/\/\*[\s\S]*?\*\//g, "");
  return [...sansCommentaires.matchAll(/([^{}]+)\{([^{}]*)\}/g)].map((m) => {
    const tete = (m[1] ?? "").split(";").pop() ?? "";
    const declarations = new Map<string, string>();
    for (const ligne of (m[2] ?? "").split(";")) {
      const i = ligne.indexOf(":");
      if (i > 0) declarations.set(ligne.slice(0, i).trim(), ligne.slice(i + 1).replace("!important", "").trim());
    }
    return { selecteurs: tete.split(",").map((s) => s.trim().replace(/\s+/g, " ")), declarations };
  });
}

/** Déclarations de tous les blocs dont la liste de sélecteurs contient exactement `selecteur` (dans l'ordre). */
function regle(tous: readonly Bloc[], selecteur: string): Map<string, string> {
  const fusion = new Map<string, string>();
  for (const bloc of tous) if (bloc.selecteurs.includes(selecteur)) for (const [k, v] of bloc.declarations) fusion.set(k, v);
  return fusion;
}

type NomTheme = "clair" | "sombre";

let tous: Bloc[] = [];
const variables: Record<NomTheme, Map<string, string>> = { clair: new Map(), sombre: new Map() };

beforeAll(() => {
  const { css } = compile("src/styles/main.scss", {
    loadPaths: ["node_modules"],
    quietDeps: true,
    silenceDeprecations: ["import", "global-builtin", "color-functions", "if-function"],
  });
  tous = blocs(css);
  variables.clair = regle(tous, "[data-bs-theme=light]");
  variables.sombre = new Map([...variables.clair, ...regle(tous, "[data-bs-theme=dark]")]);
});

/** Valeur d'une propriété, `var(--x)` résolu dans le thème (une indirection après l'autre). */
function resoudre(theme: NomTheme, valeur: string, portee: ReadonlyMap<string, string> = variables[theme]): string {
  let v = valeur;
  for (let i = 0; i < 5; i++) {
    const ref = /^var\((--[a-z0-9-]+)\)$/.exec(v);
    if (ref === null) return v;
    const suivante = portee.get(ref[1] ?? "");
    if (suivante === undefined) throw new Error(`variable inconnue dans le thème ${theme} : ${ref[1]}`);
    v = suivante;
  }
  throw new Error(`indirection trop longue : ${valeur}`);
}

function variable(theme: NomTheme, nom: string): string {
  return resoudre(theme, `var(${nom})`);
}

function opaque(theme: NomTheme, nom: string): Rvb {
  const couleur = lireCouleur(variable(theme, nom));
  expect(couleur.alpha, `${nom} doit être opaque`).toBe(1);
  return couleur.rvb;
}

function contraste(theme: NomTheme, texte: string, fond: Rvb): number {
  return rapport(surFond(lireCouleur(resoudre(theme, texte)), fond), fond);
}

/** Couleur du texte d'un bouton à contour, sous le sélecteur le plus précis qui en définit une. */
function texteBouton(selecteurs: readonly string[]): string {
  for (const selecteur of selecteurs) {
    const couleur = regle(tous, selecteur).get("--bs-btn-color");
    if (couleur !== undefined) return couleur;
  }
  throw new Error(`aucune couleur de bouton pour ${selecteurs.join(" | ")}`);
}

// ---- Paires affichées ----------------------------------------------------------------------------------------------

const THEMES: readonly NomTheme[] = ["clair", "sombre"];
const FONDS = [
  ["page", "--bs-body-bg"],
  ["colonne Dialogue", "--bs-secondary-bg"],
] as const;
const TEXTE = 4.5;
const COMPOSANT = 3;

describe.each(THEMES)("thème %s", (theme) => {
  it.each(FONDS)("texte courant et texte secondaire sur le fond %s ≥ 4,5:1", (_nom, fond) => {
    const f = opaque(theme, fond);
    expect(contraste(theme, "var(--bs-body-color)", f)).toBeGreaterThanOrEqual(TEXTE);
    expect(contraste(theme, "var(--bs-secondary-color)", f)).toBeGreaterThanOrEqual(TEXTE);
  });

  it("bulle de l'agent (fond primaire atténué) et liens ≥ 4,5:1", () => {
    expect(contraste(theme, "var(--bs-body-color)", opaque(theme, "--bs-primary-bg-subtle"))).toBeGreaterThanOrEqual(TEXTE);
    expect(contraste(theme, "var(--bs-link-color)", opaque(theme, "--bs-body-bg"))).toBeGreaterThanOrEqual(TEXTE);
  });

  it.each(["danger", "secondary"])("alerte %s : texte sur son fond ≥ 4,5:1", (couleur) => {
    const fond = opaque(theme, `--bs-${couleur}-bg-subtle`);
    expect(contraste(theme, `var(--bs-${couleur}-text-emphasis)`, fond)).toBeGreaterThanOrEqual(TEXTE);
  });

  it.each(FONDS)("bordure des champs et contour du focus sur le fond %s ≥ 3:1", (_nom, fond) => {
    const f = opaque(theme, fond);
    expect(contraste(theme, "var(--bordure-champ)", f)).toBeGreaterThanOrEqual(COMPOSANT);
    expect(contraste(theme, "var(--contour-focus)", f)).toBeGreaterThanOrEqual(COMPOSANT);
  });

  const boutons = ["primary", "secondary", "success", "danger"].flatMap((couleur) =>
    FONDS.map(([nom, fond]) => [couleur, nom, fond] as const),
  );
  it.each(boutons)("bouton à contour %s sur le fond %s ≥ 4,5:1", (couleur, nom, fond) => {
    const bouton = `.btn-outline-${couleur}`;
    const contexte = nom === "colonne Dialogue" ? `.dialogue-colonne ${bouton}` : null;
    const selecteurs = [...(theme === "sombre" ? [`[data-bs-theme=dark] ${bouton}`] : []), ...(contexte === null ? [] : [contexte]), bouton];
    expect(contraste(theme, texteBouton(selecteurs), opaque(theme, fond))).toBeGreaterThanOrEqual(TEXTE);
  });

  it("barre des graphiques de la page Liste (lot GR2, DEB-Q366) sur la page ≥ 3:1", () => {
    const couleur = regle(tous, ".graphique-barre").get("background-color") ?? "";
    expect(couleur).toBe("var(--bs-primary)");
    expect(contraste(theme, couleur, opaque(theme, "--bs-body-bg"))).toBeGreaterThanOrEqual(COMPOSANT);
  });

  it("texte d'erreur (.text-danger) sur la page ≥ 4,5:1", () => {
    const selecteurs = theme === "sombre" ? ["[data-bs-theme=dark] .text-danger", ".text-danger"] : [".text-danger"];
    const couleur = selecteurs.map((s) => regle(tous, s).get("color")).find((c) => c !== undefined) ?? "";
    const valeur = /^RGBA\(var\(--bs-danger-rgb\)/i.test(couleur) ? `rgb(${variable(theme, "--bs-danger-rgb")})` : couleur;
    expect(contraste(theme, valeur, opaque(theme, "--bs-body-bg"))).toBeGreaterThanOrEqual(TEXTE);
  });

  it.each(FONDS)("bouton désactivé (toute couleur) sur le fond %s : opacité pleine, fond transparent, texte ≥ 4,5:1, bordure ≥ 3:1", (_nom, fond) => {
    const desactive = regle(tous, ".btn:disabled");
    expect(desactive.get("--bs-btn-disabled-opacity")).toBe("1");
    expect(desactive.get("--bs-btn-disabled-bg")).toBe("transparent");
    expect(contraste(theme, desactive.get("--bs-btn-disabled-color") ?? "", opaque(theme, fond))).toBeGreaterThanOrEqual(TEXTE);
    expect(contraste(theme, desactive.get("--bs-btn-disabled-border-color") ?? "", opaque(theme, fond))).toBeGreaterThanOrEqual(COMPOSANT);
  });

  describe("barre d'application colorée (E6c, DEB-Q176)", () => {
    /** Variables vues dans la barre : celles du thème, redéfinies par `.barre-app`. */
    const dansBarre = () => new Map([...variables[theme], ...regle(tous, ".barre-app")]);
    const fondBarre = () => {
      const fond = lireCouleur(resoudre(theme, regle(tous, ".barre-app").get("background-color") ?? "", dansBarre()));
      expect(fond.alpha).toBe(1);
      return fond.rvb;
    };
    const dans = (valeur: string) => rapport(surFond(lireCouleur(resoudre(theme, valeur, dansBarre())), fondBarre()), fondBarre());

    it("titre et nom (texte de la barre), libellés (texte secondaire) ≥ 4,5:1", () => {
      expect(regle(tous, ".barre-app").get("color")).toBe("var(--barre-texte)");
      expect(dans("var(--barre-texte)")).toBeGreaterThanOrEqual(TEXTE);
      expect(dans("var(--bs-secondary-color)")).toBeGreaterThanOrEqual(TEXTE);
    });

    it("bascule du thème (bouton à contour clair) ≥ 4,5:1 ; désactivée : texte ≥ 4,5:1, bordure ≥ 3:1", () => {
      expect(dans(regle(tous, ".btn-outline-light").get("--bs-btn-color") ?? "")).toBeGreaterThanOrEqual(TEXTE);
      const desactive = regle(tous, ".btn:disabled");
      expect(dans(desactive.get("--bs-btn-disabled-color") ?? "")).toBeGreaterThanOrEqual(TEXTE);
      expect(dans(desactive.get("--bs-btn-disabled-border-color") ?? "")).toBeGreaterThanOrEqual(COMPOSANT);
    });

    it("contour du focus ≥ 3:1 ; listes Maquette et Agent repérables (fond ou bordure) ≥ 3:1", () => {
      expect(dans("var(--contour-focus)")).toBeGreaterThanOrEqual(COMPOSANT);
      const liste = Math.max(dans("var(--bordure-champ)"), rapport(opaque(theme, "--bs-body-bg"), fondBarre()));
      expect(liste).toBeGreaterThanOrEqual(COMPOSANT);
    });
  });

  // Jauge (E7, DEB-Q184) : piste de Bootstrap (`--bs-secondary-bg`) dans l'en-tête de la fiche ; fond de la page dans la
  // colonne Dialogue (jauge compacte de la maquette 2, `.dialogue-colonne .progress`).
  it.each([
    ["en-tête de la fiche", "--bs-secondary-bg"],
    ["colonne Dialogue", "--bs-body-bg"],
  ] as const)("remplissage violet de la jauge sur sa piste (%s) ≥ 3:1", (_nom, piste) => {
    expect(regle(tous, ".progress").get("--bs-progress-bar-bg")).toBe("var(--jauge-remplissage)");
    expect(regle(tous, ".progress").get("--bs-progress-bg")).toBe("var(--bs-secondary-bg)");
    expect(contraste(theme, "var(--jauge-remplissage)", opaque(theme, piste))).toBeGreaterThanOrEqual(COMPOSANT);
  });

  it.each(["secondary", "info", "success", "warning", "danger", "light"])("badge text-bg-%s ≥ 4,5:1", (couleur) => {
    const texte = regle(tous, `.text-bg-${couleur}`).get("color") ?? "";
    const fond = lireCouleur(`rgb(${variable(theme, `--bs-${couleur}-rgb`)})`).rvb;
    expect(contraste(theme, texte, fond)).toBeGreaterThanOrEqual(TEXTE);
  });
});

describe("bascule du thème : libellé du thème proposé (E6b, DEB-Q173)", () => {
  it("clair : « Thème sombre » seul affiché ; sombre : « Thème clair » seul affiché", () => {
    expect(regle(tous, ".bascule-vers-sombre").get("display")).toBeUndefined();
    expect(regle(tous, ".bascule-vers-clair").get("display")).toBe("none");
    expect(regle(tous, "[data-bs-theme=dark] .bascule-vers-sombre").get("display")).toBe("none");
    expect(regle(tous, "[data-bs-theme=dark] .bascule-vers-clair").get("display")).toBe("inline");
  });
});

describe("témoins : la mesure prend en défaut les couleurs d'origine de Bootstrap", () => {
  it("contour du focus du thème (bleu) sous 3:1 sur la barre colorée : la barre doit le redéfinir", () => {
    const barre = lireCouleur(resoudre("clair", regle(tous, ".barre-app").get("background-color") ?? "")).rvb;
    expect(contraste("clair", "var(--contour-focus)", barre)).toBeLessThan(COMPOSANT);
  });

  it("bouton plein désactivé d'origine (opacité 0,65) sous 4,5:1 sur la page claire", () => {
    const opacite = Number(regle(tous, ".btn").get("--bs-btn-disabled-opacity"));
    const primaire = regle(tous, ".btn-primary");
    const page = opaque("clair", "--bs-body-bg");
    const avecOpacite = (valeur: string) => surFond({ rvb: lireCouleur(resoudre("clair", valeur)).rvb, alpha: opacite }, page);
    expect(opacite).toBe(0.65);
    expect(rapport(avecOpacite(primaire.get("--bs-btn-disabled-color") ?? ""), avecOpacite(primaire.get("--bs-btn-disabled-bg") ?? ""))).toBeLessThan(TEXTE);
  });

  it("bordure d'origine des champs (--bs-border-color) sous 3:1 sur la page claire", () => {
    expect(contraste("clair", "var(--bs-border-color)", opaque("clair", "--bs-body-bg"))).toBeLessThan(COMPOSANT);
  });

  it("bouton à contour secondaire d'origine sous 4,5:1 sur la colonne Dialogue claire", () => {
    expect(contraste("clair", regle(tous, ".btn-outline-secondary").get("--bs-btn-color") ?? "", opaque("clair", "--bs-secondary-bg"))).toBeLessThan(TEXTE);
  });

  it("texte primaire d'origine sous 4,5:1 sur la page sombre", () => {
    expect(contraste("sombre", regle(tous, ".btn-outline-primary").get("--bs-btn-color") ?? "", opaque("sombre", "--bs-body-bg"))).toBeLessThan(TEXTE);
  });
});
