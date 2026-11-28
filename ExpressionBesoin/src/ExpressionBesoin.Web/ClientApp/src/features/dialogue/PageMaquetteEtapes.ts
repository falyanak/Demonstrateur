import { dernierMessageAssistant } from "./vue.ts";
import { bouton, el, rendreConversation, rendreFiche, rendreJauge, type Disposition } from "./PageParties.ts";

// Maquette 2 « par étapes » (E2, DEB-Q144 à DEB-Q146) : écran 1, la conversation en pleine largeur sous une jauge
// compacte, sans les rubriques ; écran 2, la fiche (rubriques, propositions, saisie et dictée, bas de page de la
// maquette 1) sous un bandeau portant le dernier message de l'assistant. L'écran vient de l'état (règle pure
// `ecranPour`, etat.ts) ; les deux boutons ne font qu'émettre l'événement `ecran`. Coquille : disposition seule.

const LARGEUR = "col-12 col-xxl-10 mx-auto";

export const disposition: Disposition = {
  disposer(atelier) {
    const etat = atelier.etat();
    const fiche = etat.fiche;
    if (fiche === null || etat.ecran === "dialogue") {
      const versFiche = bouton("Aller à la fiche", "btn-sm btn-outline-primary text-nowrap", () => atelier.appliquer({ type: "ecran", ecran: "fiche" }, true));
      const entete = fiche === null ? [] : [rendreJauge(fiche, [versFiche], true)];
      return el("div", "row g-4 dialogue-page dialogue-etapes", undefined, {}, [rendreConversation(atelier, { classe: `${LARGEUR} dialogue-colonne`, entete })]);
    }
    const versDialogue = bouton("Revoir la conversation", "btn-sm btn-outline-secondary text-nowrap", () => atelier.appliquer({ type: "ecran", ecran: "dialogue" }, true));
    const message = dernierMessageAssistant(etat.conversation);
    const bandeau = message === null ? [] : [el("div", "alert alert-secondary py-2 small dialogue-texte", undefined, { role: "status" }, [el("span", "fw-semibold", "Assistant : "), document.createTextNode(message)])];
    return el("div", "row g-4 dialogue-page dialogue-etapes", undefined, {}, [rendreFiche(atelier, { classe: LARGEUR, extrasEntete: [versDialogue], compacte: true, apresEntete: bandeau })]);
  },
};
