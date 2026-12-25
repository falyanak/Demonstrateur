import type { ContextePage, Page } from "../../core/aiguillage.ts";
import { erreurException, type Issue } from "../../core/api.ts";
import type { ConsultationVue, FicheVue } from "../../core/contrats.ts";
import { enregistrer, microDisponible, type Enregistrement } from "../../core/micro.ts";
import { CIBLE_MESSAGE, erreurMicro, SECONDES_MAX } from "./dictee.ts";
import { limitesAcharger } from "./documents.ts";
import { apresRefusDepasse, apresTransition, categoriesAcharger, commencer, estDepassee, ETAT_INITIAL, focusApres, reduire, type EtatDialogue, type Evenement } from "./etat.ts";
import { maquetteDe, MAQUETTES } from "./maquettes.ts";
import { ignorerDepotsHorsZone, remplirVerification, VERIFICATION_DOCUMENTS } from "./PageDocuments.ts";
import { BANDEAU_QUOTA, bouton, el, remplirQuota, ZONE_MESSAGE, type Atelier, type Commandable, type Disposition } from "./PageParties.ts";
import { quotaDe, QUOTA_INDISPONIBLE, relireQuotaApres } from "./quota.ts";
import { bandeauLectureSeule, boutonDictee } from "./vue.ts";

// Page Dialogue (F2, DEB-Q48 à DEB-Q53) : COQUILLE sans décision. L'état vient du réducteur (etat.ts), l'affichage du
// modèle (vue.ts) ; ici, seulement le cycle de vie de la page : état, appels de l'API, dictée, rendu.
// Une saisie (frappe) ne reconstruit pas la page : elle met l'état à jour et rafraîchit les commandes, le focus reste.
// Page dépassée (lot CE2) : un refus qui prouve que la fiche a changé ailleurs fait tout relire ; les saisies en cours restent.
// Panneau « Cycle de vie » (L2) : consultation relue après chaque transition (DEB-Q80).
// Catégorie (T4) : liste fermée chargée une fois, après la consultation ; badge et choix rendus par PageParties.ts.
// Dictée (S1) : boutons « Dicter » si la vue l'offre (data-dictee) et si le navigateur a un micro ; le texte reçu passe
// par le réducteur (insertion au curseur), jamais envoyé ni enregistré de lui-même (DEB-Q133).
// Maquettes (E2, DEB-Q143, DEB-Q147) : la disposition des parties (PageParties.ts) est déléguée à la maquette courante,
// chargée à la demande ; un changement dans l'en-tête la remplace à chaud, l'état (brouillons compris) est gardé.
// Quota du jour (lot K6, DEB-Q329, DEB-Q337, DEB-Q338) : `api/quota` lu au chargement et après chaque tour, jamais par
// minuterie, hors de l'attente de la page ; le bandeau est mis à jour sur place (focus gardé) ; un échec vaut
// « indisponible », jamais une erreur affichée.
// Documents joints (lot PJ3) : zone rendue par PageDocuments.ts ; limites lues une fois après la consultation, bloc mis à
// jour sur place ; un échec laisse l'envoi possible, sans limites affichées (DEB-Q414).

export const page: Page = {
  async monter(racine: HTMLElement, contexte: ContextePage): Promise<void> {
    const { client } = contexte;
    const id = racine.dataset["fiche"] ?? "";
    let etat: EtatDialogue = ETAT_INITIAL;
    const dicteeOfferte = racine.dataset["dictee"] === "oui" && microDisponible();
    let enregistrement: Enregistrement | null = null;
    let disposition: Disposition | null = null;
    let chargement = 0; // dernier chargement de maquette demandé : un plus ancien qui finit après lui est ignoré
    let lectureQuota = 0; // dernière lecture du quota demandée : une plus ancienne qui finit après elle est ignorée
    // Commandes à rafraîchir sans reconstruire la page : élément → condition d'activation.
    let commandes: { readonly element: Commandable; readonly actif: (e: EtatDialogue) => boolean }[] = [];

    const appliquer = (evenement: Evenement, reconstruire: boolean) => {
      etat = reduire(etat, evenement);
      if (reconstruire) rendre();
      else rafraichir();
    };

    async function lancer(produire: () => Promise<Evenement>, envoiMessage = false, lecture = false): Promise<void> {
      const depart = commencer(etat, lecture);
      if (depart === null) return;
      etat = depart;
      rendre();
      let evenement: Evenement;
      try {
        evenement = await produire();
      } catch (exception) {
        evenement = { type: "refus", erreur: erreurException(exception) };
      }
      // Fiche changée ailleurs (lot CE2, DEB-Q429) : relue dans la même attente, avant d'afficher le refus.
      if (estDepassee(evenement)) evenement = apresRefusDepasse(evenement.erreur, await relire());
      appliquer(evenement, true);
      // E4 (DEB-Q155) : après un tour, la zone de message reprend le focus pour enchaîner la saisie (rendue de nouveau).
      if (focusApres(evenement, envoiMessage) === CIBLE_MESSAGE) document.getElementById(ZONE_MESSAGE)?.focus();
      if (relireQuotaApres(evenement, envoiMessage)) void chargerQuota();
    }

    /** Consultation relue ; jamais une exception : un échec est une issue. */
    function relire(): Promise<Issue<ConsultationVue>> {
      return client.consulter(id).catch((exception: unknown): Issue<ConsultationVue> => ({ ok: false, statut: 0, erreur: erreurException(exception) }));
    }

    // Quota du jour : l'état seul change, le bandeau est rempli sur place (aucune reconstruction, le focus reste).
    async function chargerQuota(): Promise<void> {
      const demande = ++lectureQuota;
      let quota = QUOTA_INDISPONIBLE;
      try {
        quota = quotaDe(await client.quota());
      } catch {
        // réseau coupé ou contrat invalide : « indisponible » (DEB-Q338)
      }
      if (demande !== lectureQuota) return;
      etat = reduire(etat, { type: "quota", quota });
      const bandeau = document.getElementById(BANDEAU_QUOTA);
      if (bandeau !== null) remplirQuota(bandeau, etat);
    }

    function executer<T>(appel: () => Promise<Issue<T>>, succes: (valeur: T) => Evenement, envoiMessage = false, lecture = false): Promise<void> {
      return lancer(async () => {
        const issue = await appel();
        return issue.ok ? succes(issue.valeur) : { type: "refus", erreur: issue.erreur };
      }, envoiMessage, lecture);
    }

    // Soumission, décision, reprise : les routes qui changent le statut (plan §5). La consultation est relue dans la même
    // attente (DEB-Q80) ; une panne de la relecture n'efface pas l'action réussie (apresTransition).
    function transitionner(appel: () => Promise<Issue<FicheVue>>): Promise<void> {
      return lancer(async () => {
        const action = await appel();
        if (!action.ok) return { type: "refus", erreur: action.erreur };
        return apresTransition(action.valeur, await relire());
      });
    }

    // Dictée : départ (le micro est demandé), puis arrêt par un second clic ou au bout de SECONDES_MAX.
    async function basculerDictee(cible: string, zone: HTMLTextAreaElement): Promise<void> {
      if (etat.dictee.phase === "enregistrement") {
        await terminerDictee();
        return;
      }
      if (etat.dictee.phase !== "inactive") return;
      appliquer({ type: "dicteeDebut", cible, position: zone.selectionStart }, true);
      try {
        enregistrement = await enregistrer(SECONDES_MAX, () => void terminerDictee());
      } catch (exception) {
        appliquer({ type: "dicteeEchec", erreur: erreurMicro(exception) }, true);
      }
    }

    async function terminerDictee(): Promise<void> {
      const courant = enregistrement;
      if (courant === null || etat.dictee.phase !== "enregistrement") return;
      enregistrement = null;
      appliquer({ type: "dicteeEnvoi" }, true);
      let audio: Uint8Array<ArrayBuffer>;
      try {
        audio = await courant.arreter();
      } catch (exception) {
        appliquer({ type: "dicteeEchec", erreur: erreurMicro(exception) }, true);
        return;
      }
      let evenement: Evenement;
      try {
        const issue = await client.dicter(audio);
        evenement = issue.ok ? { type: "dicteeTexte", texte: issue.valeur.texte } : { type: "dicteeEchec", erreur: issue.erreur };
      } catch (exception) {
        evenement = { type: "dicteeEchec", erreur: erreurException(exception) };
      }
      appliquer(evenement, true);
    }

    function dicter(cible: string, zone: HTMLTextAreaElement): HTMLButtonElement[] {
      if (!dicteeOfferte) return [];
      const vue = boutonDictee(etat, cible);
      const b = commande(
        bouton(vue.libelle, `btn-sm text-nowrap ${vue.enCours ? "btn-danger" : "btn-outline-secondary"}`, () => void basculerDictee(cible, zone)),
        (e) => boutonDictee(e, cible).actif,
      );
      b.setAttribute("aria-pressed", String(vue.enCours));
      b.title = "Dicter au micro (deux minutes au plus) : le texte s'insère au curseur, à relire avant d'envoyer.";
      return [b];
    }

    function rafraichir(): void {
      for (const { element, actif } of commandes) element.disabled = !actif(etat);
    }

    function commande<T extends Commandable>(element: T, actif: (e: EtatDialogue) => boolean): T {
      commandes.push({ element, actif });
      return element;
    }

    const atelier: Atelier = { id, client, etat: () => etat, appliquer, executer, transitionner, commande, dicter };

    // Bouton de fermeture de l'alerte : intitulé accessible (RGAA 6.1, bouton sans texte visible).
    function fermeture(): HTMLButtonElement {
      const b = bouton("", "btn-close py-2", () => appliquer({ type: "fermerErreur" }, true));
      b.setAttribute("aria-label", "Fermer le message d'erreur");
      return b;
    }

    function rendre(): void {
      commandes = [];
      // E4 (DEB-Q156) : alerte en dernier, collée au bas de la zone qui défile (main.scss, .alerte-page) : visible où que
      // l'agent soit dans la page, sans masquer le bas de la fiche ; annoncée (role="alert"), fermée par l'agent.
      const erreur = etat.erreur === null ? [] : [
        el("div", "alert alert-danger alert-dismissible py-2 shadow alerte-page", undefined, { role: "alert" }, [
          document.createTextNode(etat.erreur.message),
          fermeture(),
        ]),
      ];
      if (etat.fiche === null || disposition === null) {
        // Fiche ou maquette pas encore chargée (ou fiche introuvable) : rien d'autre à montrer que l'attente ou l'erreur.
        const attente = etat.attente || (etat.fiche !== null && etat.erreur === null) ? [el("p", "text-body-secondary", "Chargement de la fiche…")] : [];
        racine.replaceChildren(...attente, ...erreur);
        return;
      }
      // Fiche d'une autre personne (lot AC2) : bandeau au-dessus des deux maquettes.
      const lectureSeule = bandeauLectureSeule(etat);
      const bandeau = lectureSeule === null ? [] : [el("div", "alert alert-secondary py-2", lectureSeule, { role: "note" })];
      racine.replaceChildren(...bandeau, disposition.disposer(atelier), ...erreur);
      rafraichir();
      const fil = racine.querySelector(".dialogue-fil");
      if (fil !== null) fil.scrollTop = fil.scrollHeight;
    }

    // Maquette chargée à la demande ; un échec de chargement (réseau) s'affiche comme une erreur de la page.
    async function chargerMaquette(code: string | null): Promise<void> {
      const demande = ++chargement;
      const maquette = maquetteDe(MAQUETTES, code);
      if (maquette === null) return;
      try {
        const chargee = await maquette.charger();
        if (demande !== chargement) return;
        disposition = chargee;
        rendre();
      } catch (exception) {
        if (demande === chargement) appliquer({ type: "refus", erreur: erreurException(exception) }, true);
      }
    }

    // Liste fermée des catégories (T4, DEB-Q218), chargée APRÈS la consultation réussie : une erreur de chargement
    // n'est pas effacée par l'arrivée de la fiche et ne masque pas celle de la consultation ; en échec, le badge seul reste.
    async function chargerCategories(): Promise<void> {
      if (!categoriesAcharger(etat)) return;
      let evenement: Evenement;
      try {
        const issue = await client.categories();
        evenement = issue.ok ? { type: "categories", categories: issue.valeur } : { type: "categoriesEchec", erreur: issue.erreur };
      } catch (exception) {
        evenement = { type: "categoriesEchec", erreur: erreurException(exception) };
      }
      appliquer(evenement, true);
    }

    // Limites des documents : l'état et le bloc de vérification seuls changent (aucune reconstruction, le focus reste).
    async function chargerLimites(): Promise<void> {
      if (!limitesAcharger(etat)) return;
      const issue = await client.limitesDocuments().catch(() => null);
      if (issue === null || !issue.ok) return;
      appliquer({ type: "limites", limites: issue.valeur }, false);
      const bloc = document.getElementById(VERIFICATION_DOCUMENTS);
      if (bloc !== null) remplirVerification(bloc, etat);
    }

    ignorerDepotsHorsZone();
    contexte.surMaquette((code) => void chargerMaquette(code));
    rendre();
    await Promise.all([
      chargerMaquette(contexte.maquette()),
      chargerQuota(),
      executer(() => client.consulter(id), (consultation) => ({ type: "consultation", consultation })).then(() => Promise.all([chargerCategories(), chargerLimites()])),
    ]);
  },
};
