import {
  ContratInvalide,
  lireAgents,
  lireCategories,
  lireConsultation,
  lireDepotCas,
  lireDictee,
  lireErreur,
  lireFiche,
  lireLimitesDocuments,
  lireMenage,
  lireQuota,
  lireResumes,
  lireStatistiques,
  lireTour,
  type AgentVue,
  type CategorieVue,
  type ConsultationVue,
  type DepotCasVue,
  type DicteeVue,
  type ErreurVue,
  type FicheVue,
  type LimitesDocumentsVue,
  type MenageVue,
  type QuotaVue,
  type ResumeVue,
  type StatistiquesVue,
  type TourVue,
  type TypeDecision,
} from "./contrats.ts";

// Client de l'API (plan §5). Les effets (fetch, résolution d'URL) sont INJECTÉS : le client se teste sans réseau.

/** Issue d'un appel : valeur, ou erreur `{ code, message }` (refus métier 404/409/422, panne 503). */
export type Issue<T> = { readonly ok: true; readonly valeur: T } | { readonly ok: false; readonly statut: number; readonly erreur: ErreurVue };

export type Recuperer = (url: string, init: RequestInit) => Promise<Response>;

export const EN_TETE_AGENT = "X-Agent";

/**
 * Erreur d'un corps illisible : le statut seul est connu. 401 (lot AC1) : l'API exige l'identité Windows et la refuse sans
 * corps ; le message dit quoi faire. Pure.
 */
export function erreurInattendue(statut: number): ErreurVue {
  if (statut === 401) return { code: "identite.absente", message: "Votre identité Windows n'a pas été reconnue : rechargez la page, dans Edge de préférence." };
  return { code: "http.inattendu", message: `Réponse inattendue du serveur (HTTP ${statut}).` };
}

/**
 * Exception d'un appel (réseau coupé, réponse hors contrat) → erreur affichable ; jamais propagée à la page. Pure.
 */
export function erreurException(exception: unknown): ErreurVue {
  if (exception instanceof ContratInvalide) return { code: "contrat.invalide", message: exception.message };
  return { code: "reseau.indisponible", message: "Le serveur ne répond pas ; vérifier qu'il est lancé, puis réessayer." };
}

async function corpsJson(reponse: Response): Promise<unknown> {
  const texte = await reponse.text();
  if (texte === "") return null;
  try {
    return JSON.parse(texte) as unknown;
  } catch {
    return undefined;
  }
}

/** Réponse HTTP → issue ; `lire` vérifie le contrat du succès. */
export async function interpreter<T>(reponse: Response, lire: (v: unknown) => T): Promise<Issue<T>> {
  const corps = await corpsJson(reponse);
  if (reponse.ok) return { ok: true, valeur: lire(corps) };
  return { ok: false, statut: reponse.status, erreur: lireErreur(corps) ?? erreurInattendue(reponse.status) };
}

export interface ClientApi {
  agents(): Promise<Issue<AgentVue[]>>;
  /** Résumés de toutes les fiches, de la plus récente à la plus ancienne (F3). */
  lister(): Promise<Issue<ResumeVue[]>>;
  creerFiche(agent: string): Promise<Issue<FicheVue>>;
  /** Ménage des démonstrations (lot E3) : toutes les fiches supprimées ; refus `menage.indisponible` (422) hors du poste. */
  toutSupprimer(): Promise<Issue<MenageVue>>;
  /** Dépôt des cas de sonde dans leur dossier du poste (lot E8) ; refus `cas.depotIndisponible`, `menage.indisponible`. */
  deposerCas(): Promise<Issue<DepotCasVue>>;
  consulter(id: string): Promise<Issue<ConsultationVue>>;
  envoyerMessage(id: string, message: string): Promise<Issue<TourVue>>;
  /**
   * Documents joints à l'ouverture (lot PJ3) : `corps` multipart, type et délimiteur posés par le navigateur ; réponse d'un
   * tour (DEB-Q400) ; refus `document.*` (413, 415, 422), panne 503.
   */
  joindreDocuments(id: string, corps: FormData): Promise<Issue<TourVue>>;
  /** Limites des documents joints (DEB-Q399), pour l'affichage et la vérification de confort. */
  limitesDocuments(): Promise<Issue<LimitesDocumentsVue>>;
  modifierChamp(id: string, rubrique: string, valeur: string): Promise<Issue<FicheVue>>;
  accepter(id: string, rubrique: string): Promise<Issue<FicheVue>>;
  rejeter(id: string, rubrique: string): Promise<Issue<FicheVue>>;
  /** `version` (lot CE2, DEB-Q429) : celle de la fiche AFFICHÉE ; dépassée → 409 `fiche.modifiee`. De même pour décider et reprendre. */
  soumettre(id: string, confirme: boolean, version: number): Promise<Issue<FicheVue>>;
  decider(id: string, decision: TypeDecision, commentaire: string, version: number): Promise<Issue<FicheVue>>;
  reprendre(id: string, version: number): Promise<Issue<FicheVue>>;
  /** Catégories de la liste fermée, dans l'ordre du catalogue (lot T3, DEB-Q213). */
  categories(): Promise<Issue<CategorieVue[]>>;
  /** Choix de la catégorie par l'agent (`Brouillon` seul) ; refus `categorie.inconnue`, `fiche.nonModifiable` (422). */
  changerCategorie(id: string, categorie: string): Promise<Issue<FicheVue>>;
  /** Dictée (lot S1) : WAV canonique → texte ; refus `dictee.*` (422), panne 503. */
  dicter(audio: Uint8Array<ArrayBuffer>): Promise<Issue<DicteeVue>>;
  /** Reste du jour d'Albert (lot K6, DEB-Q329) : jamais en panne côté serveur (état `indisponible`, `sansQuota`). */
  quota(): Promise<Issue<QuotaVue>>;
  /** Statistiques de toutes les fiches (lot GR2, DEB-Q361), relues à chaque ouverture du panneau « Graphiques » (DEB-Q367). */
  statistiques(): Promise<Issue<StatistiquesVue>>;
  /** Adresse du .docx (lien de téléchargement, aucun appel). */
  urlDocument(id: string): string;
  /** Adresse du fichier des cas de sonde (lot E3b : fiches validées et leur dialogue ; lien, aucun appel). */
  urlCas(): string;
}

export function creerClient(recuperer: Recuperer, resoudre: (chemin: string) => string): ClientApi {
  const appeler = <T>(chemin: string, init: RequestInit, lire: (v: unknown) => T) =>
    recuperer(resoudre(chemin), init).then((reponse) => interpreter(reponse, lire));
  const json = { Accept: "application/json" };
  const envoyer = (corps: unknown): RequestInit => ({
    method: "POST",
    headers: { ...json, "Content-Type": "application/json" },
    body: JSON.stringify(corps),
  });
  const fiche = (id: string) => `api/fiches/${encodeURIComponent(id)}`;
  const rubrique = (id: string, segment: string, code: string) => `${fiche(id)}/${segment}/${encodeURIComponent(code)}`;
  const lire = (v: unknown) => lireFiche(v);
  return {
    agents: () => appeler("api/agents", { headers: json }, lireAgents),
    lister: () => appeler("api/fiches", { headers: json }, lireResumes),
    creerFiche: (agent) => appeler("api/fiches", { method: "POST", headers: { ...json, [EN_TETE_AGENT]: agent } }, lire),
    toutSupprimer: () => appeler("api/fiches", { method: "DELETE", headers: json }, lireMenage),
    deposerCas: () => appeler("api/fiches/cas/depot", { method: "POST", headers: json }, lireDepotCas),
    consulter: (id) => appeler(fiche(id), { headers: json }, lireConsultation),
    envoyerMessage: (id, message) => appeler(`${fiche(id)}/messages`, envoyer({ message }), lireTour),
    joindreDocuments: (id, corps) => appeler(`${fiche(id)}/documents`, { method: "POST", headers: json, body: corps }, lireTour),
    limitesDocuments: () => appeler("api/documents/limites", { headers: json }, lireLimitesDocuments),
    modifierChamp: (id, code, valeur) => appeler(rubrique(id, "champs", code), { ...envoyer({ valeur }), method: "PUT" }, lire),
    accepter: (id, code) => appeler(`${rubrique(id, "propositions", code)}/accepter`, { method: "POST", headers: json }, lire),
    rejeter: (id, code) => appeler(`${rubrique(id, "propositions", code)}/rejeter`, { method: "POST", headers: json }, lire),
    soumettre: (id, confirme, version) => appeler(`${fiche(id)}/soumettre`, envoyer({ confirme, version }), lire),
    decider: (id, decision, commentaire, version) => appeler(`${fiche(id)}/decision`, envoyer({ decision, commentaire, version }), lire),
    reprendre: (id, version) => appeler(`${fiche(id)}/reprendre`, envoyer({ version }), lire),
    categories: () => appeler("api/categories", { headers: json }, lireCategories),
    changerCategorie: (id, categorie) => appeler(`${fiche(id)}/categorie`, { ...envoyer({ categorie }), method: "PUT" }, lire),
    dicter: (audio) => appeler("api/dictee", { method: "POST", headers: { ...json, "Content-Type": "audio/wav" }, body: audio }, lireDictee),
    quota: () => appeler("api/quota", { headers: json }, lireQuota),
    statistiques: () => appeler("api/fiches/statistiques", { headers: json }, lireStatistiques),
    urlDocument: (id) => resoudre(`${fiche(id)}/document`),
    urlCas: () => resoudre("api/fiches/cas"),
  };
}
