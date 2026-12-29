import type { ContextePage, Page } from "../../core/aiguillage.ts";
import { erreurException } from "../../core/api.ts";
import { cheminDialogue } from "../../core/chemins.ts";
import { casExportables, depotOffert, focusMenage, MENAGE_INITIAL, messageDepot, reduireMenage, vueCas, vueMenage, type AvisMenage, type BoutonMenage, type EtatMenage, type EvenementMenage } from "./menage.ts";
import { CHARGEMENT_STATISTIQUES, STATISTIQUES_INDISPONIBLES, vueDe } from "./graphiques.ts";
import { ajuster, appliquer, ariaSort, AUCUNE_CORRESPONDANCE, CLE_STOCKAGE, COLONNES, compteur, depuisStockage, FILTRES, indexer, indicateurTri, OPTIONS_STATUT, optionsCategorie, optionsModele, reduireGrille, valeurDuFiltre, versStockage, type ChampTexte, type Colonne, type EtatGrille, type EvenementGrille, type IndexGrille, type OptionGrille } from "./grille.ts";
import { AUCUNE_FICHE, FUSEAU, lignes, type LigneListe } from "./vue.ts";

// Page Liste, à l'accueil (F3, DEB-Q59) : COQUILLE sans décision. Les lignes viennent de vue.ts ; ici, seulement le DOM
// (textContent, jamais innerHTML) et les appels de l'API. « Nouvelle fiche » crée un brouillon pour l'agent courant puis
// ouvre sa page Dialogue (DEB-Q48). La liste se recharge à chaque affichage, retour arrière compris (DEB-Q63).
// Ménage (lot E3) : zone `#menage` rendue par le serveur sur le poste seulement ; confirmation en deux temps décidée par
// menage.ts, liste rechargée après la suppression ; lien d'export des cas de sonde à côté (lot E3b), remplacé par un
// bouton inactif tant que la liste affichée ne compte aucune fiche validée (lot E3e, DEB-Q183 : vueCas). Lot E8
// (DEB-Q185) : si la zone porte data-depot="oui", bouton « Déposer les cas de sonde » à la place du lien : le serveur
// écrit le fichier horodaté dans le dossier du poste ; un dépôt à la fois ; issue annoncée sous les boutons.
// Grille (lot X2, DEB-Q275) : tri et filtres décidés par grille.ts sur la liste déjà chargée, aucune requête ; l'état
// est gardé pour l'onglet (stockage de session, écrit à chaque changement, relu au montage : lot X2d, DEB-Q277) ;
// « Réinitialiser » le remet à zéro. Les lignes du tableau sont créées une fois par chargement, puis seulement
// réordonnées : en-têtes et champs de filtre restent en place (le focus aussi), leurs valeurs resynchronisées.
// Colonne « Login Windows » (lot Y2, DEB-Q307) : après Demandeur ; en-tête, filtre et tri viennent de COLONNES.
// Colonne « Temps de l'assistant » (lot TC2, DEB-Q355, DEB-Q356) : après Login Windows, texte de vue.ts aligné à droite ;
// champ « au moins N s » (texte, clavier numérique) dont la saisie est gardée telle quelle, jugée par grille.ts.
// Colonne « Modèle » (lot HY13, DEB-Q453) : après Temps de l'assistant ; liste des modèles présents, jugée par grille.ts.
// Bouton « Graphiques » (lot GR2, DEB-Q367) : panneau repliable au-dessus du tableau, fermé à chaque chargement de la
// page (retour arrière compris) ; son module (PanneauGraphiques.ts) chargé à la première ouverture, les statistiques
// relues à CHAQUE ouverture, la dernière seule affichée ; tout échec (module, réseau, statut, contrat) → « Statistiques
// indisponibles », la liste n'en est pas touchée.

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

function ligneTableau(ligne: LigneListe, adresse: (chemin: string) => string, document: (id: string) => string): HTMLTableRowElement {
  const actions = [lien("Ouvrir", adresse(ligne.ouvrir), "btn-outline-primary")];
  if (ligne.telecharger) actions.push(lien("Télécharger", document(ligne.id), "btn-outline-success"));
  return el("tr", "", undefined, [
    el("td", "text-nowrap", ligne.numero),
    el("td", "", ligne.intitule),
    el("td", "", ligne.demandeur),
    el("td", "text-nowrap", ligne.creePar),
    el("td", "text-nowrap text-end", ligne.temps),
    el("td", "", undefined, ligne.modeles.flatMap((nom) => [el("span", "text-nowrap", nom), new Text(" ")])),
    el("td", "text-nowrap", ligne.creeeLe),
    el("td", "", undefined, [el("span", `badge text-bg-${ligne.badge.couleur}`, ligne.badge.texte)]),
    el("td", "", undefined, [el("span", `badge text-bg-${ligne.categorie.couleur} border`, ligne.categorie.texte)]),
    el("td", "text-nowrap", undefined, [el("div", "d-flex gap-1", undefined, actions)]),
  ]);
}

function choix(options: readonly OptionGrille[], valeur: string, nom: string, envoyer: (valeur: string) => void): HTMLSelectElement {
  const select = el("select", "form-select form-select-sm grille-filtre-liste");
  select.setAttribute("aria-label", nom);
  select.append(...options.map((option) => new Option(option.libelle, option.valeur, false, option.valeur === valeur)));
  select.addEventListener("change", () => envoyer(select.value));
  return select;
}

function champ(nom: ChampTexte, titre: string, valeur: string, envoyer: (evenement: EvenementGrille) => void): HTMLInputElement {
  const saisie = el("input", "form-control form-control-sm");
  saisie.type = "search";
  saisie.value = valeur;
  saisie.setAttribute("aria-label", `Filtrer la colonne ${titre} (contient)`);
  saisie.addEventListener("input", () => envoyer({ type: "texte", champ: nom, valeur: saisie.value }));
  return saisie;
}

function champSeuil(valeur: string, envoyer: (evenement: EvenementGrille) => void): HTMLInputElement {
  const saisie = el("input", "form-control form-control-sm");
  saisie.type = "text";
  saisie.inputMode = "numeric";
  saisie.placeholder = "au moins (s)";
  saisie.value = valeur;
  saisie.setAttribute("aria-label", "Filtrer la colonne Temps de l'assistant (au moins N secondes)");
  saisie.addEventListener("input", () => envoyer({ type: "seuil", valeur: saisie.value }));
  return saisie;
}

function filtre(colonne: Colonne, titre: string, etat: EtatGrille, index: IndexGrille, envoyer: (evenement: EvenementGrille) => void): HTMLInputElement | HTMLSelectElement | null {
  const filtreColonne = FILTRES[colonne];
  if (filtreColonne === null) return null;
  switch (filtreColonne.type) {
    case "texte":
      return champ(filtreColonne.champ, titre, etat.filtres[filtreColonne.champ], envoyer);
    case "seuil":
      return champSeuil(etat.filtres.seuil, envoyer);
    case "modele":
      return choix(optionsModele(index), etat.filtres.modele, "Filtrer la colonne Modèle", (valeur) => envoyer({ type: "modele", valeur }));
    case "statut":
      return choix(OPTIONS_STATUT, etat.filtres.statut, "Filtrer la colonne Statut", (valeur) => envoyer({ type: "statut", valeur }));
    case "categorie":
      return choix(optionsCategorie(index), etat.filtres.categorie, "Filtrer la colonne Catégorie", (valeur) => envoyer({ type: "categorie", valeur }));
  }
}

/** Grille relue du stockage de session de l'onglet ; stockage indisponible : état initial. */
function relire(): EtatGrille {
  try {
    return depuisStockage(globalThis.sessionStorage.getItem(CLE_STOCKAGE));
  } catch {
    return depuisStockage(null);
  }
}

/** Grille écrite dans le stockage de session ; un refus (stockage désactivé, plein) laisse l'état en mémoire. */
function memoriser(etat: EtatGrille): void {
  try {
    globalThis.sessionStorage.setItem(CLE_STOCKAGE, versStockage(etat));
  } catch {
    // Sans effet sur l'écran : seul un retour à la liste perdrait l'état.
  }
}

interface Grille {
  readonly racine: HTMLElement;
  rendre(etat: EtatGrille): void;
}

/** Tableau triable et filtrable : en-têtes, champs et lignes créés une fois ; `rendre` ne fait que les réordonner. */
function grille(lignesListe: readonly LigneListe[], index: IndexGrille, etat: EtatGrille, envoyer: (evenement: EvenementGrille) => void, adresse: (chemin: string) => string, document: (id: string) => string): Grille {
  const entetes = COLONNES.map(({ colonne, titre }) => {
    const repere = el("span", "ms-1");
    repere.setAttribute("aria-hidden", "true");
    const bouton = el("button", "btn btn-link btn-sm p-0 fw-semibold text-reset text-decoration-none text-nowrap", titre, [repere]);
    bouton.type = "button";
    bouton.addEventListener("click", () => envoyer({ type: "trier", colonne }));
    const th = el("th", "", undefined, [bouton]);
    th.scope = "col";
    return { colonne, th, repere };
  });
  const actions = el("th", "", "Actions");
  actions.scope = "col";
  const controles = COLONNES.map(({ colonne, titre }) => ({ colonne, element: filtre(colonne, titre, etat, index, envoyer) }));
  const filtres = el("tr", "", undefined, [...controles.map(({ element }) => el("td", "", undefined, element === null ? [] : [element])), el("td")]);
  const corps = el("tbody");
  const rangees = lignesListe.map((ligne) => ligneTableau(ligne, adresse, document));
  const vide = el("td", "text-body-secondary", AUCUNE_CORRESPONDANCE);
  vide.colSpan = COLONNES.length + 1;
  const aucune = el("tr", "", undefined, [vide]);
  const compte = el("p", "small text-body-secondary mb-0");
  compte.setAttribute("role", "status");
  const reinitialiser = el("button", "btn btn-sm btn-outline-secondary", "Réinitialiser");
  reinitialiser.type = "button";
  reinitialiser.setAttribute("aria-label", "Réinitialiser le tri et les filtres");
  reinitialiser.addEventListener("click", () => envoyer({ type: "reinitialiser" }));
  const tableau = el("table", "table table-sm table-hover align-middle", undefined, [el("thead", "", undefined, [el("tr", "", undefined, [...entetes.map((entete) => entete.th), actions]), filtres]), corps]);
  return {
    racine: el("div", "", undefined, [el("div", "d-flex flex-wrap align-items-center gap-2 mb-1", undefined, [compte, reinitialiser]), el("div", "table-responsive", undefined, [tableau])]),
    rendre(courant: EtatGrille): void {
      const rangs = appliquer(index, courant);
      corps.replaceChildren(...(rangs.length === 0 ? [aucune] : rangs.flatMap((rang) => rangees[rang] ?? [])));
      for (const { colonne, th, repere } of entetes) {
        const sens = ariaSort(courant.tri, colonne);
        if (sens === null) th.removeAttribute("aria-sort");
        else th.setAttribute("aria-sort", sens);
        repere.textContent = indicateurTri(courant.tri, colonne);
      }
      compte.textContent = compteur(rangs.length, lignesListe.length);
      // Valeur réécrite seulement si elle diffère : le champ en cours de saisie garde son curseur.
      for (const { colonne, element } of controles) {
        const filtreColonne = FILTRES[colonne];
        if (element === null || filtreColonne === null) continue;
        const valeur = valeurDuFiltre(filtreColonne, courant.filtres);
        if (element.value !== valeur) element.value = valeur;
      }
    },
  };
}

export const page: Page = {
  monter(racine: HTMLElement, { client, agent, aller, adresse }: ContextePage): void {
    racine.dataset["monte"] = "oui";
    const bouton = racine.querySelector<HTMLButtonElement>("#nouvelle-fiche");
    const message = racine.querySelector<HTMLElement>("#liste-erreur");
    const zone = racine.querySelector<HTMLElement>("#liste");
    if (bouton === null || message === null || zone === null) return;

    // Panneau « Graphiques » (lot GR2, DEB-Q367) : `ouverture` numérote les ouvertures, une fermeture l'avance aussi.
    const boutonGraphiques = el("button", "btn btn-outline-secondary ms-2", "Graphiques");
    boutonGraphiques.type = "button";
    boutonGraphiques.setAttribute("aria-expanded", "false");
    boutonGraphiques.setAttribute("aria-controls", "graphiques");
    const panneau = el("section", "graphiques-panneau mt-3");
    panneau.id = "graphiques";
    panneau.hidden = true;
    panneau.setAttribute("aria-label", "Graphiques de la liste");
    bouton.after(boutonGraphiques);
    zone.before(panneau);
    let modulePanneau: Promise<typeof import("./PanneauGraphiques.ts")> | null = null;
    let ouverture = 0;
    const annonce = (texte: string): HTMLParagraphElement => {
      const p = el("p", "text-body-secondary mb-0", texte);
      p.setAttribute("role", "status");
      return p;
    };
    const fermerGraphiques = (): void => {
      ouverture++;
      panneau.hidden = true;
      panneau.replaceChildren();
      boutonGraphiques.setAttribute("aria-expanded", "false");
    };
    const ouvrirGraphiques = async (): Promise<void> => {
      const numero = ++ouverture;
      panneau.hidden = false;
      boutonGraphiques.setAttribute("aria-expanded", "true");
      panneau.replaceChildren(annonce(CHARGEMENT_STATISTIQUES));
      // Module introuvable (réseau, version remplacée) : oublié, retenté à la prochaine ouverture.
      modulePanneau ??= import("./PanneauGraphiques.ts").catch((erreur: unknown) => {
        modulePanneau = null;
        throw erreur;
      });
      try {
        const [module, issue] = await Promise.all([modulePanneau, client.statistiques()]);
        if (numero !== ouverture) return;
        const vue = vueDe(issue);
        if (vue === null) panneau.replaceChildren(annonce(STATISTIQUES_INDISPONIBLES));
        else module.remplir(panneau, vue);
      } catch {
        if (numero === ouverture) panneau.replaceChildren(annonce(STATISTIQUES_INDISPONIBLES));
      }
    };
    boutonGraphiques.addEventListener("click", () => {
      if (panneau.hidden) void ouvrirGraphiques();
      else fermerGraphiques();
    });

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
    // Grille : état relu du stockage de session (DEB-Q277), gardé d'un chargement à l'autre ; vue du dernier chargement.
    let etatGrille: EtatGrille = relire();
    let vueGrille: Grille | null = null;
    const envoyerGrille = (evenement: EvenementGrille): void => {
      etatGrille = reduireGrille(etatGrille, evenement);
      memoriser(etatGrille);
      vueGrille?.rendre(etatGrille);
    };

    // Seule la DERNIÈRE demande s'affiche : une réponse lente arrivée après une plus récente est ignorée.
    let demande = 0;
    const charger = async () => {
      const numero = ++demande;
      fiches = null;
      cas = null;
      vueGrille = null;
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
        if (liste.length === 0) {
          zone.replaceChildren(el("p", "text-body-secondary", AUCUNE_FICHE));
          return;
        }
        const index = indexer(issue.valeur);
        etatGrille = ajuster(etatGrille, index);
        memoriser(etatGrille);
        vueGrille = grille(liste, index, etatGrille, envoyerGrille, adresse, (id) => client.urlDocument(id));
        vueGrille.rendre(etatGrille);
        zone.replaceChildren(vueGrille.racine);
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
      if (evenement.persisted) {
        fermerGraphiques();
        void charger();
      }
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
