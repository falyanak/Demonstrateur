import type { Disposition } from "./PageParties.ts";

// Maquettes de la page Dialogue (E2, DEB-Q143, DEB-Q147) : registre PUR ; chaque maquette est un module de disposition
// chargé à la demande (un fichier par maquette). Une maquette future = un module et une ligne ici, rien côté serveur.
// Choix mémorisé par navigateur (comme l'agent courant, DEB-Q6) : préférence de confort, jamais une donnée de la fiche.

export interface Maquette {
  readonly code: string;
  readonly libelle: string;
  readonly charger: () => Promise<Disposition>;
}

/** Registre, dans l'ordre du sélecteur ; la première est la maquette par défaut (DEB-Q143). */
export const MAQUETTES: readonly Maquette[] = [
  { code: "partagee", libelle: "Écran partagé", charger: () => import("./PageMaquettePartagee.ts").then((module) => module.disposition) },
  { code: "etapes", libelle: "Par étapes", charger: () => import("./PageMaquetteEtapes.ts").then((module) => module.disposition) },
];

export const CLE_MAQUETTE = "expressionBesoin.maquette";

/** Maquette retenue : celle mémorisée si elle existe encore, sinon la première ; `null` sans maquette. Pure. */
export function choisirMaquette(codes: readonly string[], memorise: string | null): string | null {
  if (memorise !== null && codes.includes(memorise)) return memorise;
  return codes[0] ?? null;
}

/** Maquette du registre pour un code ; à défaut la première (code inconnu ou retiré). Pure. */
export function maquetteDe(registre: readonly Maquette[], code: string | null): Maquette | null {
  return registre.find((maquette) => maquette.code === code) ?? registre[0] ?? null;
}

/** Lecture tolérante du stockage du navigateur : indisponible (navigation privée, politique) → `null`. */
export function lireMaquette(stockage: Pick<Storage, "getItem"> | undefined): string | null {
  try {
    return stockage?.getItem(CLE_MAQUETTE) ?? null;
  } catch {
    return null;
  }
}

/** Écriture tolérante : un stockage indisponible ne fait pas échouer la page. */
export function memoriserMaquette(stockage: Pick<Storage, "setItem"> | undefined, code: string): void {
  try {
    stockage?.setItem(CLE_MAQUETTE, code);
  } catch {
    // Préférence de confort seulement : rien à faire.
  }
}
