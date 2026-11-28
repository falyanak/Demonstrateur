// Thème clair / sombre (E6, DEB-Q157, DEB-Q169, DEB-Q170) : règle PURE. Premier affichage selon la préférence du
// système, puis le choix du bouton, mémorisé par navigateur (préférence de confort, jamais une donnée de la fiche).
// Le script du <head> de _Layout.cshtml (id « theme-initial ») applique la MÊME règle avant le premier affichage :
// tests/themeInitial.test.ts l'exécute sur la table de vérité de choisirTheme (garde-fou mécanique, DEB-Q169).

export type Theme = "clair" | "sombre";

export const CLE_THEME = "expressionBesoin.theme";

/** Requête média de la préférence du système, lue par la coquille (main.ts) et le script du <head>. */
export const REQUETE_SOMBRE = "(prefers-color-scheme: dark)";

/** Thème retenu : le choix mémorisé s'il est connu, sinon la préférence du système. Pure. */
export function choisirTheme(memorise: string | null, systemeSombre: boolean): Theme {
  if (memorise === "clair" || memorise === "sombre") return memorise;
  return systemeSombre ? "sombre" : "clair";
}

/** Valeur de l'attribut `data-bs-theme` de Bootstrap 5.3. Pure. */
export function attributBootstrap(theme: Theme): "light" | "dark" {
  return theme === "sombre" ? "dark" : "light";
}

/** Thème après un clic sur la bascule. Pure. */
export function basculer(theme: Theme): Theme {
  return theme === "sombre" ? "clair" : "sombre";
}

/** État annoncé par la bascule « Thème sombre » (`aria-pressed`). Pure. */
export function bascule(theme: Theme): "true" | "false" {
  return theme === "sombre" ? "true" : "false";
}

/** Lecture tolérante du stockage du navigateur : indisponible (navigation privée, politique) → `null`. */
export function lireTheme(stockage: Pick<Storage, "getItem"> | undefined): string | null {
  try {
    return stockage?.getItem(CLE_THEME) ?? null;
  } catch {
    return null;
  }
}

/** Écriture tolérante : un stockage indisponible ne fait pas échouer la page. */
export function memoriserTheme(stockage: Pick<Storage, "setItem"> | undefined, theme: Theme): void {
  try {
    stockage?.setItem(CLE_THEME, theme);
  } catch {
    // Préférence de confort seulement : rien à faire.
  }
}
