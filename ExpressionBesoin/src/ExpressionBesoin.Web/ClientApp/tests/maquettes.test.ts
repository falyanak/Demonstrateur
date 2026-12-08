import { describe, expect, it } from "vitest";
import { choisirMaquette, CLE_MAQUETTE, lireMaquette, maquetteDe, MAQUETTES, memoriserMaquette, type Maquette } from "../src/features/dialogue/maquettes.ts";

// Registre des maquettes de la page Dialogue (E2, DEB-Q143, DEB-Q147).

describe("registre", () => {
  it("deux maquettes, l'écran partagé d'abord (maquette par défaut)", () => {
    expect(MAQUETTES.map((maquette) => [maquette.code, maquette.libelle])).toEqual([
      ["partagee", "Écran partagé"],
      ["etapes", "Par étapes"],
    ]);
  });

  // Délai explicite (DEB-A24, W3r) : le premier import() dynamique transforme à froid tout le graphe de la page Dialogue ;
  // sur un agent de build chargé (21 processus de test), il dépasse les 5 s par défaut. Attente toujours bornée (règles §6).
  it.each(MAQUETTES.map((maquette) => [maquette.code, maquette] as const))("%s : module chargé à la demande, avec sa disposition", async (_code, maquette) => {
    const disposition = await maquette.charger();
    expect(typeof disposition.disposer).toBe("function");
  }, 30_000);
});

describe("choisirMaquette", () => {
  it.each([
    [["partagee", "etapes"], "etapes", "etapes"],
    [["partagee", "etapes"], "partagee", "partagee"],
    [["partagee", "etapes"], "retiree", "partagee"],
    [["partagee", "etapes"], null, "partagee"],
    [[], "etapes", null],
    [[], null, null],
  ])("%j, mémorisée %s → %s", (codes, memorise, attendu) => {
    expect(choisirMaquette(codes, memorise)).toBe(attendu);
  });
});

describe("maquetteDe", () => {
  const charger = () => Promise.reject(new Error("non chargée dans ce test"));
  const a: Maquette = { code: "a", libelle: "A", charger };
  const b: Maquette = { code: "b", libelle: "B", charger };

  it.each([
    ["b", b],
    ["a", a],
    ["inconnue", a],
    [null, a],
  ])("%s", (code, attendu) => {
    expect(maquetteDe([a, b], code)).toBe(attendu);
  });

  it("registre vide → null", () => {
    expect(maquetteDe([], "a")).toBeNull();
  });
});

describe("stockage tolérant", () => {
  it("lit et écrit sous la clé du projet", () => {
    const valeurs = new Map<string, string>();
    const stockage = { getItem: (k: string) => valeurs.get(k) ?? null, setItem: (k: string, v: string) => void valeurs.set(k, v) };
    expect(lireMaquette(stockage)).toBeNull();
    memoriserMaquette(stockage, "etapes");
    expect(valeurs.get(CLE_MAQUETTE)).toBe("etapes");
    expect(lireMaquette(stockage)).toBe("etapes");
    expect(CLE_MAQUETTE).toBe("expressionBesoin.maquette");
  });

  it("stockage absent ou qui lève : sans effet", () => {
    const leve = {
      getItem: (): string | null => {
        throw new Error("SecurityError");
      },
      setItem: (): void => {
        throw new Error("QuotaExceededError");
      },
    };
    expect(lireMaquette(undefined)).toBeNull();
    expect(lireMaquette(leve)).toBeNull();
    expect(() => memoriserMaquette(leve, "a")).not.toThrow();
    expect(() => memoriserMaquette(undefined, "a")).not.toThrow();
  });
});
