import type { ClassementVue } from "./contrats.ts";
import type { Badge } from "./statuts.ts";

// Affichage de la catégorie d'une fiche (T4, DEB-Q217), commun aux pages Dialogue et Liste : un seul endroit, comme le
// badge du statut (DEB-Q61, lot X2, DEB-Q275). PUR.

/** Fiche sans classement : mode dégradé, ou fiche antérieure à T3 (DEB-Q217). */
export const SANS_CATEGORIE = "Sans catégorie";

/**
 * Badge de la catégorie : libellé du serveur ; « à confirmer » pour l'issue « incertain » (classement non net,
 * DEB-Q202) ; « Sans catégorie » sans classement. Couleurs déjà mesurées par contrastes.test.ts. Pure.
 */
export function badgeClassement(classement: ClassementVue | null): Badge {
  if (classement === null) return { texte: SANS_CATEGORIE, couleur: "secondary" };
  return classement.nette ? { texte: classement.libelle, couleur: "light" } : { texte: `${classement.libelle} · à confirmer`, couleur: "warning" };
}
