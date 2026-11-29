import type { ContextePage, Page } from "../../core/aiguillage.ts";
import { erreurException } from "../../core/api.ts";
import { cheminDialogue } from "../../core/chemins.ts";
import { casExportables, depotOffert, focusMenage, MENAGE_INITIAL, messageDepot, reduireMenage, vueCas, vueMenage, type AvisMenage, type BoutonMenage, type EtatMenage, type EvenementMenage } from "./menage.ts";
import { AUCUNE_FICHE, FUSEAU, lignes, type LigneListe } from "./vue.ts";

// Page Liste, à l'accueil (F3, DEB-Q59) : COQUILLE sans décision. Les lignes viennent de vue.ts ; ici, seulement le DOM
// (textContent, jamais innerHTML) et les appels de l'API. « Nouvelle fiche » crée un brouillon pour l'agent courant puis
// ouvre sa page Dialogue (DEB-Q48). La liste se recharge à chaque affichage, retour arrière compris (DEB-Q63).
// Ménage (lot E3) : zone `#menage` rendue par le serveur sur le poste seulement ; confirmation en deux temps décidée par
// menage.ts, liste rechargée après la suppression ; lien d'export des cas de sonde à côté (lot E3b), remplacé par un
// bouton inactif tant que la liste affichée ne compte aucune fiche validée (lot E3e, DEB-Q183 : vueCas). Lot E8
// (DEB-Q185) : si la zone porte data-depot="oui", bouton « Déposer les cas de sonde » à la place du lien : le serveur
// écrit le fichier horodaté dans le dossier du poste ; un dépôt à la fois ; issue annoncée sous les boutons.

function el<K extends keyof HTMLElementTagNameMap>(balise: K, classe = "", texte?: string, enfants: readonly Node[] = []): HTMLElementTagNameMap[K] {
  const element = document.createElement(balise);
  if (classe !== "") element.className = classe;
  if (texte !== undefined) element.textContent = texte;
  element.append(...enfants);
  return element;
}

function lien(texte: string, adresse: string, classe: string): HTMLAnchorElement {
  const a = el("a", `btn btn-sm ${classe}`, texte);
  a.href = adresse;
  return a;
}

function lienCas(texte: string, adresse: string): HTMLAnchorElement {
  const a = el("a", "btn btn-outline-secondary", texte);
  a.href = adresse;
  a.dataset["menage"] = "cas";
  return a;
}

function boutonMenage(vue: BoutonMenage, classe: string, cle: string, action: () => void): HTMLButtonElement {
  const bouton = el("button", `btn ${classe}`, vue.texte);
  bouton.type = "button";
  bouton.disabled = !vue.actif;
  bouton.dataset["menage"] = cle;
  bouton.addEventListener("click", action);
  return bouton;
}

const ENTETES = ["N°", "Intitulé", "Demandeur", "Créée le", "Statut", "Actions"] as const;

function tableau(liste: readonly LigneListe[], adresse: (chemin: string) => string, document: (id: string) => string): HTMLTableElement {
  const entete = el("thead", "", undefined, [el("tr", "", undefined, ENTETES.map((titre) => el("th", "", titre)))]);
  for (const th of entete.querySelectorAll("th")) th.scope = "col";
  const corps = el("tbody", "", undefined, liste.map((ligne) => {
    const actions = [lien("Ouvrir", adresse(ligne.ouvrir), "btn-outline-primary")];
    if (ligne.telecharger) actions.push(lien("Télécharger", document(ligne.id), "btn-outline-success"));
    return el("tr", "", undefined, [
      el("td", "text-nowrap", ligne.numero),
      el("td", "", ligne.intitule),
      el("td", "", ligne.demandeur),
      el("td", "text-nowrap", ligne.creeeLe),
      el("td", "", undefined, [el("span", `badge text-bg-${ligne.badge.couleur}`, ligne.badge.texte)]),
      el("td", "text-nowrap", undefined, [el("div", "d-flex gap-1", undefined, actions)]),
    ]);
  }));
  return el("table", "table table-sm table-hover align-middle", undefined, [entete, corps]);
}

export const page: Page = {
  monter(racine: HTMLElement, { client, agent, aller, adresse }: ContextePage): void {
    racine.dataset["monte"] = "oui";
    const bouton = racine.querySelector<HTMLButtonElement>("#nouvelle-fiche");
    const message = racine.querySelector<HTMLElement>("#liste-erreur");
    const zone = racine.querySelector<HTMLElement>("#liste");
    if (bouton === null || message === null || zone === null) return;

    // Ménage (lot E3) : `fiches` = nombre de la liste affichée, `cas` = ses fiches validées (E3e), null tant qu'elle
    // n'est pas chargée.
    const zoneMenage = racine.querySelector<HTMLElement>("#menage");
    const boutonsMenage = el("div", "d-flex flex-wrap gap-2 align-items-center");
    const avisMenage = el("p", "mt-2 mb-0");
    avisMenage.setAttribute("role", "status");
    const avisCas = el("p", "mt-1 mb-0");
    avisCas.setAttribute("role", "status");
    zoneMenage?.replaceChildren(boutonsMenage, avisMenage, avisCas);
    const depot = depotOffert(zoneMenage?.dataset["depot"]);
    let depotEnCours = false;
    let etatMenage: EtatMenage = MENAGE_INITIAL;
    let fiches: number | null = null;
    let cas: number | null = null;

    // Seule la DERNIÈRE demande s'affiche : une réponse lente arrivée après une plus récente est ignorée.
    let demande = 0;
    const charger = async () => {
      const numero = ++demande;
      fiches = null;
      cas = null;
      rendreMenage(null);
      zone.replaceChildren(el("p", "text-body-secondary", "Chargement…"));
      try {
        const issue = await client.lister();
        if (numero !== demande) return;
        if (!issue.ok) {
          zone.replaceChildren(el("p", "text-danger", issue.erreur.message));
          return;
        }
        const liste = lignes(issue.valeur, FUSEAU);
        fiches = liste.length;
        cas = casExportables(liste);
        rendreMenage(null);
        zone.replaceChildren(liste.length === 0 ? el("p", "text-body-secondary", AUCUNE_FICHE) : tableau(liste, adresse, (id) => client.urlDocument(id)));
      } catch (exception) {
        if (numero === demande) zone.replaceChildren(el("p", "text-danger", erreurException(exception).message));
      }
    };

    const supprimer = async () => {
      try {
        const issue = await client.toutSupprimer();
        envoyerMenage(issue.ok ? { type: "supprimees", nombre: issue.valeur.supprimees } : { type: "echec", message: issue.erreur.message });
        if (issue.ok) void charger();
      } catch (exception) {
        envoyerMenage({ type: "echec", message: erreurException(exception).message });
      }
    };

    const deposer = async () => {
      depotEnCours = true;
      rendreMenage(null);
      let avis: AvisMenage;
      try {
        const issue = await client.deposerCas();
        avis = issue.ok ? { texte: messageDepot(issue.valeur), erreur: false } : { texte: issue.erreur.message, erreur: true };
      } catch (exception) {
        avis = { texte: erreurException(exception).message, erreur: true };
      }
      depotEnCours = false;
      avisCas.textContent = avis.texte;
      avisCas.className = `mt-1 mb-0 ${avis.erreur ? "text-danger" : "text-body-secondary"}`;
      rendreMenage("cas");
    };

    function envoyerMenage(evenement: EvenementMenage): void {
      const avant = etatMenage;
      etatMenage = reduireMenage(etatMenage, evenement);
      rendreMenage(focusMenage(avant, etatMenage));
      if (avant.etape === "confirmation" && etatMenage.etape === "envoi") void supprimer();
    }

    function rendreMenage(focus: "annuler" | "demander" | "cas" | null): void {
      if (zoneMenage === null) return;
      // Les boutons sont recréés : celui qui avait le focus le retrouve, sauf changement d'étape.
      const garde = document.activeElement instanceof HTMLElement ? document.activeElement.dataset["menage"] : undefined;
      const vue = vueMenage(etatMenage, fiches);
      const vueExport = vueCas(cas, depot, depotEnCours);
      const exporter = depot
        ? boutonMenage(vueExport, "btn-outline-secondary", "cas", () => void deposer())
        : vueExport.actif
          ? lienCas(vueExport.texte, client.urlCas())
          : boutonMenage(vueExport, "btn-outline-secondary", "cas", () => undefined);
      const elements: Node[] = [
        exporter,
        boutonMenage(vue.demander, "btn-outline-danger", "demander", () => envoyerMenage({ type: "demander", nombre: fiches ?? 0 })),
      ];
      if (vue.question !== null) elements.push(el("span", "fw-semibold", vue.question));
      if (vue.confirmer !== null) elements.push(boutonMenage(vue.confirmer, "btn-danger", "confirmer", () => envoyerMenage({ type: "confirmer" })));
      if (vue.annuler !== null) elements.push(boutonMenage(vue.annuler, "btn-outline-secondary", "annuler", () => envoyerMenage({ type: "annuler" })));
      boutonsMenage.replaceChildren(...elements);
      avisMenage.textContent = vue.avis?.texte ?? "";
      avisMenage.className = `mt-2 mb-0 ${vue.avis?.erreur === true ? "text-danger" : "text-body-secondary"}`;
      const cle = focus ?? garde;
      const cible = cle === undefined ? null : boutonsMenage.querySelector<HTMLElement>(`[data-menage="${cle}"]`);
      if (cible !== null && !(cible instanceof HTMLButtonElement && cible.disabled)) cible.focus();
    }

    // Page restituée par le cache du navigateur (retour arrière) : la liste peut avoir changé depuis.
    globalThis.addEventListener("pageshow", (evenement) => {
      if (evenement.persisted) void charger();
    });
    void charger();

    bouton.addEventListener("click", async () => {
      const courant = agent();
      if (courant === null) {
        message.textContent = "Choisissez d'abord un agent dans l'en-tête.";
        return;
      }
      bouton.disabled = true;
      message.textContent = "";
      try {
        const issue = await client.creerFiche(courant);
        if (issue.ok) {
          aller(cheminDialogue(issue.valeur.id));
          return;
        }
        message.textContent = issue.erreur.message;
      } catch (exception) {
        message.textContent = erreurException(exception).message;
      }
      bouton.disabled = false;
    });
  },
};
