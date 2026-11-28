import { describe, expect, it } from "vitest";
import layout from "../../Views/Shared/_Layout.cshtml?raw";
import { attributBootstrap, choisirTheme } from "../src/core/theme.ts";

// Script du <head> de _Layout.cshtml (E6, DEB-Q169) : il pose le thème avant le premier affichage, sans attendre le
// module. Garde-fou mécanique : il est extrait du layout et exécuté sur la table de vérité de choisirTheme ; il doit
// rendre le même attribut dans chaque cas (stockage qui lève, matchMedia absent compris).

const balise = /<script id="theme-initial">([\s\S]*?)<\/script>/g;

function scriptDuLayout(): string {
  const trouves = [...layout.matchAll(balise)];
  expect(trouves).toHaveLength(1);
  return trouves[0]?.[1] ?? "";
}

type Memoire = string | null | "leve";

/** Exécute le script avec un stockage, une préférence du système et un document simulés ; rend l'attribut posé. */
function executer(script: string, memoire: Memoire, systemeSombre: boolean | "absent"): string | null {
  let attribut: string | null = null;
  const localStorage = {
    getItem: (cle: string) => {
      if (memoire === "leve") throw new Error("stockage interdit");
      return cle === "expressionBesoin.theme" ? memoire : null;
    },
  };
  const matchMedia =
    systemeSombre === "absent" ? undefined : (requete: string) => ({ matches: requete === "(prefers-color-scheme: dark)" && systemeSombre });
  const document = {
    documentElement: {
      setAttribute: (nom: string, valeur: string) => {
        if (nom === "data-bs-theme") attribut = valeur;
      },
    },
  };
  new Function("localStorage", "matchMedia", "document", script)(localStorage, matchMedia, document);
  return attribut;
}

describe("script theme-initial du layout", () => {
  it("présent une seule fois, dans le <head>, avant le corps de la page", () => {
    scriptDuLayout();
    expect(layout.indexOf('<script id="theme-initial">')).toBeLessThan(layout.indexOf("</head>"));
    expect(layout.indexOf("</head>")).toBeLessThan(layout.indexOf("<body"));
  });

  const memoires: Memoire[] = [null, "clair", "sombre", "bleu", "", "leve"];
  const systemes: (boolean | "absent")[] = [false, true, "absent"];
  const cas = memoires.flatMap((memoire) => systemes.map((systeme) => [memoire, systeme] as const));

  it.each(cas)("mémorisé %j, système sombre %s : même attribut que choisirTheme", (memoire, systeme) => {
    const attendu = attributBootstrap(choisirTheme(memoire === "leve" ? null : memoire, systeme === true));
    expect(executer(scriptDuLayout(), memoire, systeme)).toBe(attendu);
  });

  it("témoin : un script qui ignore le choix mémorisé est pris en défaut", () => {
    const fautif = scriptDuLayout().replace('memorise === "sombre" ||', "");
    expect(executer(fautif, "sombre", false)).not.toBe(attributBootstrap(choisirTheme("sombre", false)));
  });
});
