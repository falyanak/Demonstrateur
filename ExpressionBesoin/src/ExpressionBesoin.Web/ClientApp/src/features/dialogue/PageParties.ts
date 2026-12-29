import type { ClientApi, Issue } from "../../core/api.ts";
import type { FicheVue, TypeDecision } from "../../core/contrats.ts";
import { FUSEAU } from "../../core/dates.ts";
import { CIBLE_MESSAGE } from "./dictee.ts";
import { DOCUMENTS_EN_ATTENTE, documentsEnAttente, documentsOfferts, LECTURE_EN_COURS } from "./documents.ts";
import { peutModifier, type EtatDialogue, type Evenement } from "./etat.ts";
import { accepterDepot, rendreDocuments } from "./PageDocuments.ts";
import { ALERTE_QUOTA, bandeauQuota } from "./quota.ts";
import { actions, badgeCategorie, badgePrioriteAffiche, badgeStatut, blocs, choixCategorie, CYCLE_VIDE, DECISIONS, lignesCycle, noteDuree, noteEcartees, peutEnregistrer, peutEnvoyerMessage, progression, titreFiche, type Badge } from "./vue.ts";

// Parties de la page Dialogue (E2, DEB-Q147) : COQUILLE sans décision, extraite de PageDialogue.ts sans changement du
// DOM (conversation, en-tête et rubriques de la fiche, circuit, cycle de vie) ; les maquettes (PageMaquette*.ts) ne font
// que les disposer. L'état est lu par `atelier.etat()` au moment de l'action, jamais gardé par une partie.
// Fiche d'une autre personne (lot AC2, DEB-Q435) : ni zone de message, ni bouton de saisie, de proposition ou de circuit ;
// contenu, cycle et document restent. Le serveur refuse de toute façon (403).
// Mise en page (E1, DEB-Q142) : classes seules (dialogue-page, dialogue-colonne, dialogue-saisie, fiche-entete), le
// placement collant est dans main.scss.

type Attributs = Readonly<Record<string, string>>;

export type Commandable = HTMLButtonElement | HTMLInputElement | HTMLTextAreaElement | HTMLSelectElement;

/** Ce que la page (cycle de vie, état, appels de l'API) prête aux parties et aux maquettes. */
export interface Atelier {
  readonly id: string;
  readonly client: ClientApi;
  etat(): EtatDialogue;
  /** Événement appliqué au réducteur ; `reconstruire` : nouvelle disposition, sinon commandes rafraîchies seulement. */
  appliquer(evenement: Evenement, reconstruire: boolean): void;
  /** `envoiMessage` : tour de dialogue, la zone de message reprend le focus après la réponse (E4, DEB-Q155) ; `lecture` : envoi de documents (lot PJ3). */
  executer<T>(appel: () => Promise<Issue<T>>, succes: (valeur: T) => Evenement, envoiMessage?: boolean, lecture?: boolean): Promise<void>;
  /** Soumission, décision, reprise : consultation relue après l'action (DEB-Q80). */
  transitionner(appel: () => Promise<Issue<FicheVue>>): Promise<void>;
  /** Commande rafraîchie sans reconstruire la page : élément → condition d'activation. */
  commande<T extends Commandable>(element: T, actif: (e: EtatDialogue) => boolean): T;
  /** Bouton « Dicter » de la zone (S1) ; aucun si la dictée n'est pas offerte. */
  dicter(cible: string, zone: HTMLTextAreaElement): HTMLButtonElement[];
}

/** Une maquette : dispose les parties dans la racine de la page (E2, DEB-Q147). */
export interface Disposition {
  disposer(atelier: Atelier): HTMLElement;
}

/** Identifiant de la zone de message (focus après un tour, E4). */
export const ZONE_MESSAGE = "zone-message";

/** Identifiant du bandeau du quota (lot K6) : mis à jour sur place, sans reconstruire la page ni déplacer le focus. */
export const BANDEAU_QUOTA = "quota-jour";

export function el<K extends keyof HTMLElementTagNameMap>(balise: K, classe = "", texte?: string, attributs: Attributs = {}, enfants: readonly Node[] = []): HTMLElementTagNameMap[K] {
  const element = document.createElement(balise);
  if (classe !== "") element.className = classe;
  if (texte !== undefined) element.textContent = texte;
  for (const [nom, valeur] of Object.entries(attributs)) element.setAttribute(nom, valeur);
  element.append(...enfants);
  return element;
}

export function pastille(badge: Badge, classe = ""): HTMLSpanElement {
  return el("span", `badge text-bg-${badge.couleur} ${classe}`.trim(), badge.texte);
}

export function bouton(texte: string, classe: string, action: () => void): HTMLButtonElement {
  const b = el("button", `btn ${classe}`, texte, { type: "button" });
  b.addEventListener("click", action);
  return b;
}

/** Fil de conversation et zone de message ; `entete` remplace le titre « Dialogue » (jauge compacte de l'écran 1). */
export function rendreConversation(a: Atelier, options: { readonly classe?: string; readonly entete?: readonly Node[] } = {}): HTMLElement {
  const etat = a.etat();
  const offerts = documentsOfferts(etat);
  const fil = el("div", "dialogue-fil border rounded p-2 mb-2", undefined, { "aria-live": "polite" });
  const lectureSeule = !peutModifier(etat);
  if (etat.conversation.length === 0) fil.append(el("p", "text-body-secondary small mb-0", lectureSeule ? "Aucun échange pour l'instant." : `Décrivez votre besoin en quelques phrases${offerts ? ", ou joignez un document qui le décrit" : ""} ; l'assistant vous posera ensuite ses questions.`));
  for (const ligne of etat.conversation) {
    const agent = ligne.auteur === "Agent";
    const bulle = el("div", `dialogue-bulle ${agent ? "dialogue-agent" : "dialogue-ia"}${ligne.horsPerimetre ? " border border-warning" : ""}`);
    bulle.append(el("div", "small fw-semibold", agent ? "Agent" : "Assistant"), el("div", "dialogue-texte", ligne.texte));
    if (ligne.horsPerimetre) bulle.append(el("div", "small text-warning-emphasis mt-1", "Demande hors du périmètre du service informatique."));
    const note = noteEcartees(ligne.ecartees);
    if (note !== null) bulle.append(el("div", "small text-body-secondary mt-1", note));
    const duree = noteDuree(ligne.dureeMs);
    if (duree !== null) bulle.append(el("div", "small text-body-secondary mt-1", duree));
    fil.append(bulle);
  }
  if (etat.attente) fil.append(el("div", "text-body-secondary small", undefined, {}, [el("span", "spinner-border spinner-border-sm me-2", undefined, { "aria-hidden": "true" }), document.createTextNode(etat.lecture ? LECTURE_EN_COURS : "Réponse en cours…")]));
  const entete = options.entete ?? [el("h2", "h5", "Dialogue")];
  const classe = options.classe ?? "col-lg-5 dialogue-colonne";
  if (lectureSeule) return el("section", classe, undefined, {}, [...entete, fil]);

  const zone = a.commande(el("textarea", "form-control", undefined, { id: ZONE_MESSAGE, rows: "3", "aria-label": "Votre message", placeholder: "Votre message…" }), (e) => actions(e).dialoguer);
  zone.value = etat.message;
  zone.addEventListener("input", () => a.appliquer({ type: "message", texte: zone.value }, false));
  const envoyer = a.commande(el("button", "btn btn-primary", "Envoyer", { type: "submit" }), peutEnvoyerMessage);
  const formulaire = el("form", "d-flex gap-2 align-items-end", undefined, {}, [zone, ...a.dicter(CIBLE_MESSAGE, zone), envoyer]);
  const soumettreMessage = () => {
    if (!peutEnvoyerMessage(a.etat())) return; // Ctrl+Entrée ne passe pas par le bouton
    const texte = a.etat().message;
    void a.executer(() => a.client.envoyerMessage(a.id, texte), (tour) => ({ type: "tour", envoye: texte, tour }), true);
  };
  formulaire.addEventListener("submit", (evenement) => {
    evenement.preventDefault();
    soumettreMessage();
  });
  zone.addEventListener("keydown", (evenement) => {
    if (evenement.key === "Enter" && evenement.ctrlKey) {
      evenement.preventDefault();
      soumettreMessage();
    }
  });
  // E1 (DEB-Q142) : zone de saisie au pied de la colonne collante en grand écran ; contiguë au fil en petit écran (DEB-Q152).
  const saisie = el("div", "dialogue-saisie", undefined, {}, [...rendreDocuments(a), formulaire, el("div", "form-text", documentsEnAttente(etat) ? DOCUMENTS_EN_ATTENTE : "Ctrl+Entrée pour envoyer."), rendreQuota(etat)]);
  const colonne = el("section", classe, undefined, {}, [...entete, fil, saisie]);
  accepterDepot(a, colonne);
  return colonne;
}

/** Bandeau du quota du jour (lot K6, DEB-Q329) : zone annoncée (`role="status"`), remplie par `remplirQuota`. */
export function rendreQuota(etat: EtatDialogue): HTMLElement {
  return remplirQuota(el("div", "form-text d-flex flex-wrap align-items-center gap-2 mt-1", undefined, { id: BANDEAU_QUOTA, role: "status" }), etat);
}

/**
 * Contenu du bandeau d'après `bandeauQuota` (pur) : vide si rien à montrer ; pastille « Quota bas » quand le serveur lève
 * l'alerte (DEB-Q330). Rend l'élément reçu, mis à jour.
 */
export function remplirQuota(bandeau: HTMLElement, etat: EtatDialogue): HTMLElement {
  const vue = bandeauQuota(etat.quota);
  if (vue === null) bandeau.replaceChildren();
  else bandeau.replaceChildren(...(vue.alerte ? [el("span", "badge text-bg-warning", ALERTE_QUOTA)] : []), el("span", "", vue.texte));
  return bandeau;
}

/** Badge de la catégorie (T4, DEB-Q217), bordé, précédé d'un intitulé lu par les lecteurs d'écran seulement. */
export function pastilleCategorie(fiche: FicheVue): HTMLSpanElement {
  const badge = badgeCategorie(fiche);
  return el("span", `badge text-bg-${badge.couleur} border`, undefined, {}, [el("span", "visually-hidden", "Catégorie : "), document.createTextNode(badge.texte)]);
}

/**
 * Badge de la priorité d'un incident (lot U4, DEB-Q283), bordé comme celui de la catégorie ; aucun pour une demande, ni
 * tant que l'affichage est masqué (lot U4c, DEB-Q298).
 */
export function pastillesPriorite(fiche: FicheVue): HTMLSpanElement[] {
  const badge = badgePrioriteAffiche(fiche);
  return badge === null ? [] : [pastille(badge, "border")];
}

/**
 * Jauge de la fiche : numéro (ou « Nouvelle fiche »), badges du statut, de la catégorie (T4) et de la priorité d'un
 * incident (U4), progression des rubriques
 * obligatoires de la catégorie (T3) ;
 * `compacte` (maquette « par étapes », bouton d'écran à droite) : passe à la ligne en petit écran (main.scss).
 */
export function rendreJauge(fiche: FicheVue, extras: readonly Node[] = [], compacte = false): HTMLElement {
  const avance = progression(fiche);
  // Largeur par le CSSOM : la politique de contenu bloque un attribut style (AC3b), la jauge resterait vide.
  const remplissage = el("div", "progress-bar");
  remplissage.style.width = `${avance.pourcent}%`;
  const barre = el("div", "progress flex-grow-1", undefined, { role: "progressbar", "aria-label": "Rubriques obligatoires renseignées", "aria-valuenow": String(avance.pourcent), "aria-valuemin": "0", "aria-valuemax": "100" }, [remplissage]);
  return el("div", `d-flex align-items-center gap-2 mb-1${compacte ? " jauge-compacte" : ""}`, undefined, {}, [el("h2", "h5 mb-0", titreFiche(fiche)), pastille(badgeStatut(fiche.statut)), pastilleCategorie(fiche), ...pastillesPriorite(fiche), barre, el("span", "small text-nowrap", avance.texte), ...extras]);
}

/**
 * En-tête de la fiche (titre, badges, jauge ; ligne du demandeur, suivie de `choix` : liste « Catégorie », T4), collé en
 * haut de la zone qui défile (E1, DEB-Q142).
 */
export function rendreEnteteFiche(fiche: FicheVue, extras: readonly Node[] = [], compacte = false, choix: readonly Node[] = []): HTMLElement {
  return el("div", "fiche-entete mb-2", undefined, {}, [
    rendreJauge(fiche, extras, compacte),
    el("div", "d-flex flex-wrap align-items-center column-gap-3 row-gap-1", undefined, {}, [
      el("p", "small text-body-secondary mb-0", `${fiche.enTete.demandeur} — ${fiche.enTete.bureau} ; valideur : ${fiche.enTete.valideur}`),
      ...choix,
    ]),
  ]);
}

/**
 * Liste « Catégorie » (T4, DEB-Q218) : aucune si `choixCategorie` n'en montre pas ; un choix part aussitôt
 * (`PUT …/categorie`), une requête à la fois ; la fiche reçue met à jour badge, jauge et prochaine rubrique.
 */
export function rendreChoixCategorie(a: Atelier): HTMLElement[] {
  const choix = choixCategorie(a.etat());
  if (choix === null) return [];
  const liste = a.commande(el("select", "form-select form-select-sm w-auto", undefined, { id: "choix-categorie" }), (e) => actions(e).editer);
  for (const option of choix.options) {
    const element = new Option(option.libelle, option.valeur, false, option.valeur === choix.selection);
    element.disabled = option.valeur === "";
    liste.append(element);
  }
  liste.addEventListener("change", () => {
    const categorie = liste.value;
    void a.executer(() => a.client.changerCategorie(a.id, categorie), (f) => ({ type: "fiche", fiche: f }));
  });
  return [el("div", "d-flex align-items-center gap-2", undefined, {}, [el("label", "form-label small mb-0", "Catégorie", { for: "choix-categorie" }), liste])];
}

/** Rubriques par bloc : saisie, « Enregistrer », dictée, proposition à accepter ou rejeter (DEB-Q51). */
export function rendreRubriques(a: Atelier, fiche: FicheVue): HTMLElement[] {
  const lectureSeule = !peutModifier(a.etat());
  const elements: HTMLElement[] = [];
  for (const bloc of blocs(fiche, a.etat().brouillons)) {
    elements.push(el("h3", "h6 mt-3 border-bottom pb-1", bloc.titre));
    for (const rubrique of bloc.rubriques) {
      const identifiant = `rubrique-${rubrique.code}`;
      const entete = el("div", "d-flex align-items-center gap-2", undefined, {}, [
        el("label", "form-label mb-0 fw-semibold", rubrique.libelle + (rubrique.obligatoire ? " *" : ""), { for: identifiant }),
        pastille(rubrique.badge),
      ]);
      if (rubrique.questionnee && !lectureSeule) entete.append(el("span", "badge text-bg-light border", "question en cours"));
      const zone = a.commande(el("textarea", "form-control form-control-sm", undefined, { id: identifiant, rows: "2" }), (e) => actions(e).editer);
      zone.value = rubrique.saisie;
      const enregistrer = a.commande(
        bouton("Enregistrer", "btn-sm btn-outline-primary", () => {
          const valeur = a.etat().brouillons[rubrique.code] ?? "";
          void a.executer(() => a.client.modifierChamp(a.id, rubrique.code, valeur), (f) => ({ type: "fiche", fiche: f, enregistree: rubrique.code }));
        }),
        (e) => peutEnregistrer(e, rubrique.code),
      );
      zone.addEventListener("input", () => a.appliquer({ type: "brouillon", code: rubrique.code, texte: zone.value }, false));
      const champ = el("div", `mb-2${rubrique.questionnee && !lectureSeule ? " rubrique-questionnee" : ""}`, undefined, {}, [entete, el("div", "d-flex gap-2 align-items-start mt-1", undefined, {}, [zone, ...(lectureSeule ? [] : [...a.dicter(rubrique.code, zone), enregistrer])])]);
      if (rubrique.proposition !== null) {
        champ.append(
          el("div", "proposition border-start border-warning border-3 ps-2 mt-1 small", undefined, {}, [
            el("div", "proposition-valeur", undefined, {}, [el("span", "fw-semibold", "Proposition : "), document.createTextNode(rubrique.proposition.valeur)]),
            el("div", "text-body-secondary", rubrique.proposition.justification),
            ...(lectureSeule ? [] : [el("div", "d-flex gap-1 mt-1", undefined, {}, [
              a.commande(bouton("✓ Accepter", "btn-sm btn-outline-success", () => void a.executer(() => a.client.accepter(a.id, rubrique.code), (f) => ({ type: "fiche", fiche: f }))), (e) => actions(e).editer),
              a.commande(bouton("✗ Rejeter", "btn-sm btn-outline-danger", () => void a.executer(() => a.client.rejeter(a.id, rubrique.code), (f) => ({ type: "fiche", fiche: f }))), (e) => actions(e).editer),
            ])]),
          ]),
        );
      }
      elements.push(champ);
    }
  }
  return elements;
}

/**
 * Colonne de la fiche : en-tête collant (`extrasEntete` à droite de la jauge, `compacte`), `apresEntete` (bandeau de l'écran 2),
 * rubriques, circuit, cycle de vie.
 */
export function rendreFiche(a: Atelier, options: { readonly classe?: string; readonly extrasEntete?: readonly Node[]; readonly compacte?: boolean; readonly apresEntete?: readonly Node[] } = {}): HTMLElement {
  const fiche = a.etat().fiche;
  const section = el("section", options.classe ?? "col-lg-7");
  if (fiche === null) return section;
  section.append(rendreEnteteFiche(fiche, options.extrasEntete, options.compacte, rendreChoixCategorie(a)), ...(options.apresEntete ?? []), ...rendreRubriques(a, fiche), rendreCircuit(a), rendreCycle(a));
  return section;
}

/** Panneau « Cycle de vie » (L2, DEB-Q81). */
export function rendreCycle(a: Atelier): HTMLElement {
  const panneau = el("section", "border-top mt-3 pt-3", undefined, { "aria-labelledby": "titre-cycle" }, [el("h3", "h6", "Cycle de vie", { id: "titre-cycle" })]);
  const lignes = lignesCycle(a.etat().cycle, FUSEAU);
  if (lignes.length === 0) {
    panneau.append(el("p", "small text-body-secondary mb-0", CYCLE_VIDE));
    return panneau;
  }
  const liste = el("ol", "list-group list-group-numbered small");
  for (const ligne of lignes) {
    liste.append(
      el("li", "list-group-item d-flex flex-wrap align-items-center gap-2", undefined, {}, [
        el("span", "fw-semibold", ligne.etape),
        ligne.avant === null ? el("span", "text-body-secondary", "—") : pastille(ligne.avant),
        el("span", "", "→", { "aria-label": "devient" }),
        pastille(ligne.apres),
        el("span", "", ligne.acteur),
        el("span", "text-body-secondary ms-auto text-nowrap", ligne.le),
      ]),
    );
  }
  panneau.append(liste);
  return panneau;
}

/** Bas de la fiche : confirmation et soumission, simulation de la décision, reprise, téléchargement (DEB-Q53). */
export function rendreCircuit(a: Atelier): HTMLElement {
  const etat = a.etat();
  const fiche = etat.fiche;
  const pied = el("div", "border-top mt-3 pt-3 d-flex flex-column gap-2");
  if (fiche === null) return pied;
  const agir = peutModifier(etat);
  if (agir && fiche.statut === "Brouillon") {
    const case_ = a.commande(el("input", "form-check-input", undefined, { type: "checkbox", id: "confirmation" }), (e) => actions(e).editer);
    case_.checked = etat.confirme;
    case_.addEventListener("change", () => a.appliquer({ type: "confirmation", coche: case_.checked }, false));
    pied.append(
      el("div", "form-check", undefined, {}, [case_, el("label", "form-check-label", "Je confirme que le contenu de la fiche reflète fidèlement mon besoin.", { for: "confirmation" })]),
      el("div", "", undefined, {}, [
        a.commande(bouton("Soumettre", "btn-primary", () => void a.transitionner(() => a.client.soumettre(a.id, a.etat().confirme, fiche.version))), (e) => actions(e).soumettre),
      ]),
    );
  }
  if (agir && fiche.statut === "Soumise") {
    const choix = a.commande(el("select", "form-select form-select-sm w-auto", undefined, { "aria-label": "Décision" }), (e) => actions(e).decider);
    choix.append(...DECISIONS.map((d) => new Option(d.libelle, d.valeur, false, d.valeur === etat.decision)));
    choix.addEventListener("change", () => a.appliquer({ type: "decision", decision: choix.value as TypeDecision }, false));
    const commentaire = a.commande(el("textarea", "form-control form-control-sm", undefined, { rows: "2", placeholder: "Commentaire (obligatoire pour des compléments ou un refus)", "aria-label": "Commentaire" }), (e) => actions(e).decider);
    commentaire.value = etat.commentaire;
    commentaire.addEventListener("input", () => a.appliquer({ type: "commentaire", texte: commentaire.value }, false));
    pied.append(
      el("h3", "h6 mb-0", `Simulation de la décision du chef de service (${fiche.enTete.valideur})`),
      el("div", "d-flex gap-2 align-items-start", undefined, {}, [
        choix,
        commentaire,
        a.commande(bouton("Décider", "btn-sm btn-primary", () => void a.transitionner(() => a.client.decider(a.id, a.etat().decision, a.etat().commentaire, fiche.version))), (e) => actions(e).decider),
      ]),
    );
  }
  const derniere = fiche.decisions[fiche.decisions.length - 1];
  if (derniere !== undefined && derniere.commentaire !== null) pied.append(el("div", "small", `Commentaire de ${derniere.auteur} : ${derniere.commentaire}`));
  if (agir && fiche.statut === "ACompleter") {
    pied.append(el("div", "", undefined, {}, [a.commande(bouton("Reprendre la fiche", "btn-warning", () => void a.transitionner(() => a.client.reprendre(a.id, fiche.version))), (e) => actions(e).reprendre)]));
  }
  if (actions(etat).telecharger) {
    pied.append(el("div", "", undefined, {}, [el("a", "btn btn-success", "Télécharger la fiche (.docx)", { href: a.client.urlDocument(a.id), download: "" })]));
  }
  return pied;
}
