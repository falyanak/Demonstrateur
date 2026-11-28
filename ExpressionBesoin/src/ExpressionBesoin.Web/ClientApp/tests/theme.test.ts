import { describe, expect, it } from "vitest";
import { attributBootstrap, bascule, basculer, choisirTheme, CLE_THEME, lireTheme, memoriserTheme, REQUETE_SOMBRE } from "../src/core/theme.ts";

// Thème clair / sombre (E6, DEB-Q157, DEB-Q170) : règle pure, table de vérité écrite à la main.

describe("choisirTheme", () => {
  it.each([
    [null, false, "clair"],
    [null, true, "sombre"],
    ["clair", false, "clair"],
    ["clair", true, "clair"],
    ["sombre", false, "sombre"],
    ["sombre", true, "sombre"],
    ["bleu", false, "clair"],
    ["bleu", true, "sombre"],
    ["", true, "sombre"],
    ["Sombre", false, "clair"],
  ])("mémorisé %j, système sombre %s → %s", (memorise, systemeSombre, attendu) => {
    expect(choisirTheme(memorise, systemeSombre)).toBe(attendu);
  });
});

describe("attribut, bascule, état annoncé", () => {
  it("attribut data-bs-theme de Bootstrap", () => {
    expect(attributBootstrap("clair")).toBe("light");
    expect(attributBootstrap("sombre")).toBe("dark");
  });

  it("la bascule passe d'un thème à l'autre, deux clics ramènent au départ", () => {
    expect(basculer("clair")).toBe("sombre");
    expect(basculer("sombre")).toBe("clair");
    expect(basculer(basculer("clair"))).toBe("clair");
  });

  it("aria-pressed de la bascule « Thème sombre »", () => {
    expect(bascule("sombre")).toBe("true");
    expect(bascule("clair")).toBe("false");
  });

  it("clé et requête partagées avec le script du <head>", () => {
    expect(CLE_THEME).toBe("expressionBesoin.theme");
    expect(REQUETE_SOMBRE).toBe("(prefers-color-scheme: dark)");
  });
});

describe("stockage tolérant", () => {
  it("lecture : valeur, absence, stockage absent ou qui lève", () => {
    expect(lireTheme({ getItem: (cle) => (cle === CLE_THEME ? "sombre" : "autre") })).toBe("sombre");
    expect(lireTheme({ getItem: () => null })).toBeNull();
    expect(lireTheme(undefined)).toBeNull();
    expect(
      lireTheme({
        getItem: () => {
          throw new Error("stockage interdit");
        },
      }),
    ).toBeNull();
  });

  it("écriture : clé et valeur ; stockage absent ou qui lève sans erreur", () => {
    const ecrits: [string, string][] = [];
    memoriserTheme({ setItem: (cle, valeur) => void ecrits.push([cle, valeur]) }, "sombre");
    expect(ecrits).toEqual([["expressionBesoin.theme", "sombre"]]);
    expect(() => memoriserTheme(undefined, "clair")).not.toThrow();
    expect(() =>
      memoriserTheme(
        {
          setItem: () => {
            throw new Error("quota");
          },
        },
        "clair",
      ),
    ).not.toThrow();
  });
});
