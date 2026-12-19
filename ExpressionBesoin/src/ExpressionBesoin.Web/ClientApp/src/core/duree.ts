// Mise en forme des durées reçues du serveur (DEB-Q50 : la durée est calculée par le serveur, ici seulement son texte).
// Une seule règle d'arrondi pour la bulle de la page Dialogue (lot Z1, DEB-Q318) et la colonne « Temps de l'assistant »
// de la page Liste (lot TC2, DEB-Q355) : en entiers, sans flottant ni `Intl`, moitié vers le haut.

/** Arrondi entier de `valeur / pas`, moitié vers le haut ; `valeur` et `pas` entiers positifs. Pur. */
function arrondi(valeur: number, pas: number): number {
  return Math.floor(valeur / pas) + (valeur % pas >= pas / 2 ? 1 : 0);
}

/** Secondes à une décimale, virgule française : 4167 → « 4,2 s ». Pure. */
export function secondesDixiemes(dureeMs: number): string {
  const dixiemes = arrondi(dureeMs, 100);
  return `${Math.floor(dixiemes / 10)},${dixiemes % 10} s`;
}

/**
 * Durée cumulée (lot TC2, DEB-Q355) : sous une minute, comme la bulle (« 4,2 s ») ; au-delà, minutes et secondes sur
 * deux chiffres, à la seconde la plus proche (« 2 min 05 s »), sans heures. La frontière se juge sur la valeur ARRONDIE :
 * 59 950 ms ne s'écrit jamais « 60,0 s » mais « 1 min 00 s ». Pure.
 */
export function dureeCumulee(dureeMs: number): string {
  if (arrondi(dureeMs, 100) < 600) return secondesDixiemes(dureeMs);
  const secondes = arrondi(dureeMs, 1000);
  return `${Math.floor(secondes / 60)} min ${String(secondes % 60).padStart(2, "0")} s`;
}
