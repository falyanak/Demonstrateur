import { el, rendreConversation, rendreFiche, type Disposition } from "./PageParties.ts";

// Maquette 1 « écran partagé » (E2, DEB-Q143) : la page d'avant E2, inchangée : conversation à gauche, fiche à droite
// (empilées en petit écran, DEB-Q152). Coquille : disposition seule.

export const disposition: Disposition = {
  disposer: (atelier) => el("div", "row g-4 dialogue-page", undefined, {}, [rendreConversation(atelier), rendreFiche(atelier)]),
};
