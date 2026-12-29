// Contrat JSON de l'API (plan §5, DEB-Q43) : mêmes octets testés par xUnit (FicheVue, ContratJson) et Vitest
// (tests/contrats/fiche-reference.json). Lecture vérifiée : un écart de forme lève, il n'est jamais deviné.

export type Statut = "Brouillon" | "Soumise" | "Validee" | "ACompleter" | "Refusee";
export type Origine = "Vide" | "AccepteeIA" | "Manuelle";
export type TypeDecision = "Valider" | "DemanderComplements" | "Refuser";

export interface PropositionVue { readonly valeur: string; readonly justification: string }

export interface RubriqueVue {
  readonly code: string;
  readonly libelle: string;
  readonly bloc: string;
  readonly obligatoire: boolean;
  readonly valeur: string | null;
  readonly origine: Origine;
  readonly proposition: PropositionVue | null;
}

export interface EnTeteVue { readonly demandeur: string; readonly bureau: string; readonly valideur: string; readonly creeeLe: string }

export interface DecisionVue { readonly type: TypeDecision; readonly auteur: string; readonly le: string; readonly commentaire: string | null }

/**
 * Catégorie de la demande retenue pour la fiche (lot T3, DEB-Q212) : code et libellé du catalogue du serveur, jamais
 * recopiés par le front (DEB-Q213) ; `nette` faux pour l'issue « incertain » du triage (DEB-Q202).
 */
export interface ClassementVue { readonly categorie: string; readonly libelle: string; readonly nette: boolean }

/** Priorité d'un incident, calculée par le serveur (lot U3, DEB-Q281, DEB-Q297), jamais par le front (DEB-Q50). */
export type Priorite = "P1" | "P2" | "P3" | "P4" | "aQualifier";

/** Faits relevés d'un incident (lot U3, DEB-Q297) : valeur des consignes de relevé, `null` si inconnu. */
export interface FaitsVue {
  readonly impact: "personne" | "service" | "tous" | null;
  readonly bloque: "oui" | "non" | null;
  readonly contournement: "oui" | "non" | null;
  readonly securite: "oui" | "non" | null;
}

/** Qualification d'un incident (lot U3, DEB-Q297) : priorité et faits ; `null` pour une demande. */
export interface QualificationVue { readonly priorite: Priorite; readonly faits: FaitsVue }

/** Format d'un document joint (lot PJ2, DEB-Q371, DEB-Q390 : PDF refusé pour l'instant). */
export type FormatDocument = "txt" | "md" | "docx";

/** Document joint à l'ouverture (lot PJ2, DEB-Q396) : nom affiché, format, octets reçus, caractères comptés par le serveur. */
export interface DocumentJointVue { readonly nom: string; readonly format: FormatDocument; readonly octets: number; readonly caracteres: number }

/** Une catégorie de la liste fermée (`GET api/categories`, lot T3, DEB-Q213), dans l'ordre du catalogue. */
export interface CategorieVue { readonly code: string; readonly libelle: string }

export interface FicheVue {
  readonly id: string;
  readonly numero: string | null;
  readonly statut: Statut;
  readonly enTete: EnTeteVue;
  readonly rubriques: readonly RubriqueVue[];
  readonly obligatoires: number;
  readonly remplies: number;
  readonly complete: boolean;
  readonly modifiable: boolean;
  readonly prochaineRubrique: string | null;
  readonly confirmeeLe: string | null;
  readonly decisions: readonly DecisionVue[];
  /** `null` sans classement (mode dégradé, fiche antérieure à T3) ; champ exigé (DEB-Q216). */
  readonly classement: ClassementVue | null;
  /** `null` pour une demande (lot U3, DEB-Q297) ; champ exigé. */
  readonly qualification: QualificationVue | null;
  /** Documents joints à l'ouverture (lot PJ2, DEB-Q396), dans l'ordre de l'envoi ; `null` sans envoi ; champ exigé. */
  readonly documents: readonly DocumentJointVue[] | null;
  /** Version affichée (lots CE1, CE2, DEB-Q424), renvoyée pour soumettre, décider, reprendre ; champ exigé, en dernier. */
  readonly version: number;
}

export type AuteurEchange = "Agent" | "IA";

/**
 * Un échange du dialogue ; `dureeMs` (lot Z1, DEB-Q317) : temps de réponse de l'IA en millisecondes, calculé par le
 * serveur pour une réponse qui suit un message de l'agent, `null` sinon ; champ exigé, en dernier.
 */
export interface EchangeVue { readonly auteur: AuteurEchange; readonly texte: string; readonly le: string; readonly dureeMs: number | null }

/** Étape du cycle de vie, calculée par le Domaine (`Transitions.EtapeDe`, DEB-Q74), jamais par le front. */
export type Etape = "Creation" | "Soumission" | "Validation" | "DemandeComplements" | "Refus" | "Reprise";

/** Une transition du cycle de vie (DEB-Q77) : `avant` nul à la création. */
export interface TransitionVue { readonly etape: Etape; readonly avant: Statut | null; readonly apres: Statut; readonly acteur: string; readonly le: string }

/**
 * Droits de la personne qui consulte (lot AC2, DEB-Q435), décidés par le serveur : `modifier` faux → page en lecture
 * seule ; `creePar` : login du créateur, `null` pour une fiche antérieure à Y.
 */
export interface DroitsVue { readonly modifier: boolean; readonly creePar: string | null }

/** `GET api/fiches/{id}` : fiche, historique du dialogue (DEB-Q21), cycle de vie dans l'ordre du serveur (DEB-Q77, DEB-Q79), droits (lot AC2). */
export interface ConsultationVue { readonly fiche: FicheVue; readonly historique: readonly EchangeVue[]; readonly cycle: readonly TransitionVue[]; readonly droits: DroitsVue }

export interface EcartVue { readonly position: number; readonly code: string; readonly motif: string }

/** `POST api/fiches/{id}/messages` : un tour de dialogue (DEB-Q22, DEB-Q23) ; `dureeMs` en dernier (lot Z1, DEB-Q317), exigé. */
export interface TourVue {
  readonly message: string;
  readonly horsPerimetre: boolean;
  readonly ecartees: readonly EcartVue[];
  readonly fiche: FicheVue;
  readonly dureeMs: number | null;
}

export interface AgentVue { readonly identifiant: string; readonly nom: string; readonly bureau: string; readonly valideur: string }

/** Ligne de la liste (`GET api/fiches`, F3) : colonnes dénormalisées, sans les rubriques (plan §4, performance). */
export interface ResumeVue {
  readonly id: string;
  readonly numero: string | null;
  readonly intitule: string | null;
  readonly demandeur: string;
  readonly statut: Statut;
  readonly creeeLe: string;
  readonly confirmeeLe: string | null;
  /** Même forme que celui de la fiche (lot X1, DEB-Q274) ; `null` sans classement ; champ exigé. */
  readonly classement: ClassementVue | null;
  /** Login Windows du créateur, `DOMAINE\nom` (lot Y1, DEB-Q306) ; `null` pour une fiche antérieure à Y ; champ exigé. */
  readonly creePar: string | null;
  /**
   * Temps cumulé des réponses de l'assistant, en ms (lot TC1, DEB-Q353, DEB-Q355) : somme des durées des bulles, calculée
   * par le serveur ; `null` sans aucun tour mesuré (jamais 0 à sa place) ; champ exigé.
   */
  readonly tempsCumuleMs: number | null;
  /**
   * Modèles d'IA distincts de la fiche (lot HY13, DEB-Q453), noms exacts, dans l'ordre de leur première réponse ; `[]` si
   * aucun n'est connu (fiche antérieure, IA scénarisée) ; champ exigé, en dernier.
   */
  readonly modeles: readonly string[];
}

export interface ErreurVue { readonly code: string; readonly message: string }

/** `POST api/dictee` : texte d'une dictée (lot S1), à insérer dans la zone de l'agent. */
export interface DicteeVue { readonly texte: string }

/** `DELETE api/fiches` : nombre de fiches supprimées par le ménage des démonstrations (lot E3, DEB-Q148). */
export interface MenageVue { readonly supprimees: number }

/** `POST api/fiches/cas/depot` : nombre de cas de sonde déposés et nom du fichier écrit (lot E8, DEB-Q185). */
export interface DepotCasVue { readonly cas: number; readonly fichier: string }

/**
 * `GET api/documents/limites` (lot PJ2, DEB-Q378, DEB-Q399) : limites des réglages, pour l'affichage et une vérification de
 * confort ; le serveur seul juge (DEB-Q50). Mêmes octets que `FicheVueTests` (`tests/contrats/limites-documents-reference.json`).
 */
export interface LimitesDocumentsVue {
  readonly octetsMaxEnvoi: number;
  readonly caracteresMax: number;
  readonly fichiersMax: number;
  readonly octetsMaxParFormat: { readonly txt: number; readonly md: number; readonly docx: number };
}

type Objet = Readonly<Record<string, unknown>>;

const STATUTS: readonly string[] = ["Brouillon", "Soumise", "Validee", "ACompleter", "Refusee"];
const ORIGINES: readonly string[] = ["Vide", "AccepteeIA", "Manuelle"];
const DECISIONS: readonly string[] = ["Valider", "DemanderComplements", "Refuser"];
const AUTEURS: readonly string[] = ["Agent", "IA"];
const ETAPES: readonly string[] = ["Creation", "Soumission", "Validation", "DemandeComplements", "Refus", "Reprise"];
const PRIORITES: readonly string[] = ["P1", "P2", "P3", "P4", "aQualifier"];
const IMPACTS: readonly string[] = ["personne", "service", "tous"];
const OUI_NON: readonly string[] = ["oui", "non"];
const FORMATS: readonly string[] = ["txt", "md", "docx"];

export class ContratInvalide extends Error {
  constructor(chemin: string, attendu: string) {
    super(`Contrat de l'API : ${chemin} devait être ${attendu}.`);
    this.name = "ContratInvalide";
  }
}

function objet(valeur: unknown, chemin: string): Objet {
  if (typeof valeur !== "object" || valeur === null || Array.isArray(valeur)) throw new ContratInvalide(chemin, "un objet");
  return valeur as Objet;
}

function texte(o: Objet, cle: string, chemin: string): string {
  const v = o[cle];
  if (typeof v !== "string") throw new ContratInvalide(`${chemin}.${cle}`, "un texte");
  return v;
}

function texteOuNul(o: Objet, cle: string, chemin: string): string | null {
  return o[cle] === null ? null : texte(o, cle, chemin);
}

function booleen(o: Objet, cle: string, chemin: string): boolean {
  const v = o[cle];
  if (typeof v !== "boolean") throw new ContratInvalide(`${chemin}.${cle}`, "un booléen");
  return v;
}

function entier(o: Objet, cle: string, chemin: string): number {
  const v = o[cle];
  if (typeof v !== "number" || !Number.isInteger(v)) throw new ContratInvalide(`${chemin}.${cle}`, "un entier");
  return v;
}

/** Durée en millisecondes (lot Z1) : `null`, ou entier positif ou nul ; champ absent → `ContratInvalide`. */
function dureeOuNul(o: Objet, cle: string, chemin: string): number | null {
  if (o[cle] === null) return null;
  const v = entier(o, cle, chemin);
  if (v < 0) throw new ContratInvalide(`${chemin}.${cle}`, "un entier positif ou nul");
  return v;
}

function parmi<T extends string>(o: Objet, cle: string, chemin: string, valeurs: readonly string[]): T {
  const v = texte(o, cle, chemin);
  if (!valeurs.includes(v)) throw new ContratInvalide(`${chemin}.${cle}`, `l'une de ${valeurs.join(", ")}`);
  return v as T;
}

function tableau<T>(o: Objet, cle: string, chemin: string, lire: (v: unknown, c: string) => T): T[] {
  const v = o[cle];
  if (!Array.isArray(v)) throw new ContratInvalide(`${chemin}.${cle}`, "un tableau");
  return v.map((element, i) => lire(element, `${chemin}.${cle}[${i}]`));
}

function lireProposition(v: unknown, c: string): PropositionVue | null {
  if (v === null) return null;
  const o = objet(v, c);
  return { valeur: texte(o, "valeur", c), justification: texte(o, "justification", c) };
}

function lireRubrique(v: unknown, c: string): RubriqueVue {
  const o = objet(v, c);
  return {
    code: texte(o, "code", c),
    libelle: texte(o, "libelle", c),
    bloc: texte(o, "bloc", c),
    obligatoire: booleen(o, "obligatoire", c),
    valeur: texteOuNul(o, "valeur", c),
    origine: parmi<Origine>(o, "origine", c, ORIGINES),
    proposition: lireProposition(o["proposition"], `${c}.proposition`),
  };
}

function lireDecision(v: unknown, c: string): DecisionVue {
  const o = objet(v, c);
  return {
    type: parmi<TypeDecision>(o, "type", c, DECISIONS),
    auteur: texte(o, "auteur", c),
    le: texte(o, "le", c),
    commentaire: texteOuNul(o, "commentaire", c),
  };
}

/** Classement d'une fiche : `null`, ou objet complet ; champ absent → `ContratInvalide` (DEB-Q216, comme `cycle`). */
function lireClassement(v: unknown, c: string): ClassementVue | null {
  if (v === null) return null;
  const o = objet(v, c);
  return { categorie: texte(o, "categorie", c), libelle: texte(o, "libelle", c), nette: booleen(o, "nette", c) };
}

/** Valeur d'un fait : `null`, ou l'une de `valeurs` ; champ absent → `ContratInvalide` (lot U3). */
function faitOuNul<T extends string>(o: Objet, cle: string, chemin: string, valeurs: readonly string[]): T | null {
  return o[cle] === null ? null : parmi<T>(o, cle, chemin, valeurs);
}

/** Qualification d'une fiche : `null`, ou objet complet ; champ absent → `ContratInvalide` (lot U3, comme le classement). */
function lireQualification(v: unknown, c: string): QualificationVue | null {
  if (v === null) return null;
  const o = objet(v, c);
  const cf = `${c}.faits`;
  const f = objet(o["faits"], cf);
  return {
    priorite: parmi<Priorite>(o, "priorite", c, PRIORITES),
    faits: {
      impact: faitOuNul<"personne" | "service" | "tous">(f, "impact", cf, IMPACTS),
      bloque: faitOuNul<"oui" | "non">(f, "bloque", cf, OUI_NON),
      contournement: faitOuNul<"oui" | "non">(f, "contournement", cf, OUI_NON),
      securite: faitOuNul<"oui" | "non">(f, "securite", cf, OUI_NON),
    },
  };
}

/** Entier strictement positif (limites, tailles) ; champ absent → `ContratInvalide`. */
function positif(o: Objet, cle: string, chemin: string): number {
  const v = entier(o, cle, chemin);
  if (v <= 0) throw new ContratInvalide(`${chemin}.${cle}`, "un entier strictement positif");
  return v;
}

function lireDocumentJoint(v: unknown, c: string): DocumentJointVue {
  const o = objet(v, c);
  return {
    nom: texte(o, "nom", c),
    format: parmi<FormatDocument>(o, "format", c, FORMATS),
    octets: positif(o, "octets", c),
    caracteres: positif(o, "caracteres", c),
  };
}

/** Documents d'une fiche : `null`, ou tableau complet ; champ absent → `ContratInvalide` (lot PJ2, comme la qualification). */
function lireDocuments(o: Objet, cle: string, chemin: string): DocumentJointVue[] | null {
  return o[cle] === null ? null : tableau(o, cle, chemin, lireDocumentJoint);
}

/** Fiche reçue de l'API, vérifiée champ par champ. Pure. */
export function lireFiche(valeur: unknown, chemin = "fiche"): FicheVue {
  const o = objet(valeur, chemin);
  const e = objet(o["enTete"], `${chemin}.enTete`);
  const ce = `${chemin}.enTete`;
  return {
    id: texte(o, "id", chemin),
    numero: texteOuNul(o, "numero", chemin),
    statut: parmi<Statut>(o, "statut", chemin, STATUTS),
    enTete: {
      demandeur: texte(e, "demandeur", ce),
      bureau: texte(e, "bureau", ce),
      valideur: texte(e, "valideur", ce),
      creeeLe: texte(e, "creeeLe", ce),
    },
    rubriques: tableau(o, "rubriques", chemin, lireRubrique),
    obligatoires: entier(o, "obligatoires", chemin),
    remplies: entier(o, "remplies", chemin),
    complete: booleen(o, "complete", chemin),
    modifiable: booleen(o, "modifiable", chemin),
    prochaineRubrique: texteOuNul(o, "prochaineRubrique", chemin),
    confirmeeLe: texteOuNul(o, "confirmeeLe", chemin),
    decisions: tableau(o, "decisions", chemin, lireDecision),
    classement: lireClassement(o["classement"], `${chemin}.classement`),
    qualification: lireQualification(o["qualification"], `${chemin}.qualification`),
    documents: lireDocuments(o, "documents", chemin),
    version: entier(o, "version", chemin),
  };
}

/** Catégories de la liste fermée (GET api/categories, lot T3), dans l'ordre du serveur. Pure. */
export function lireCategories(valeur: unknown): CategorieVue[] {
  if (!Array.isArray(valeur)) throw new ContratInvalide("categories", "un tableau");
  return valeur.map((v, i) => {
    const c = `categories[${i}]`;
    const o = objet(v, c);
    return { code: texte(o, "code", c), libelle: texte(o, "libelle", c) };
  });
}

function lireEchange(v: unknown, c: string): EchangeVue {
  const o = objet(v, c);
  return {
    auteur: parmi<AuteurEchange>(o, "auteur", c, AUTEURS),
    texte: texte(o, "texte", c),
    le: texte(o, "le", c),
    dureeMs: dureeOuNul(o, "dureeMs", c),
  };
}

function lireEcart(v: unknown, c: string): EcartVue {
  const o = objet(v, c);
  return { position: entier(o, "position", c), code: texte(o, "code", c), motif: texte(o, "motif", c) };
}

function lireTransition(v: unknown, c: string): TransitionVue {
  const o = objet(v, c);
  return {
    etape: parmi<Etape>(o, "etape", c, ETAPES),
    avant: o["avant"] === null ? null : parmi<Statut>(o, "avant", c, STATUTS),
    apres: parmi<Statut>(o, "apres", c, STATUTS),
    acteur: texte(o, "acteur", c),
    le: texte(o, "le", c),
  };
}

function lireDroits(v: unknown, c: string): DroitsVue {
  const o = objet(v, c);
  return { modifier: booleen(o, "modifier", c), creePar: texteOuNul(o, "creePar", c) };
}

/** Consultation d'une fiche (GET api/fiches/{id}) ; `cycle` exigé (L1, DEB-Q79), `droits` aussi (lot AC2). Pure. */
export function lireConsultation(valeur: unknown): ConsultationVue {
  const o = objet(valeur, "consultation");
  return {
    fiche: lireFiche(o["fiche"], "consultation.fiche"),
    historique: tableau(o, "historique", "consultation", lireEchange),
    cycle: tableau(o, "cycle", "consultation", lireTransition),
    droits: lireDroits(o["droits"], "consultation.droits"),
  };
}

/** Réponse d'un tour de dialogue (POST api/fiches/{id}/messages). Pure. */
export function lireTour(valeur: unknown): TourVue {
  const o = objet(valeur, "tour");
  return {
    message: texte(o, "message", "tour"),
    horsPerimetre: booleen(o, "horsPerimetre", "tour"),
    ecartees: tableau(o, "ecartees", "tour", lireEcart),
    fiche: lireFiche(o["fiche"], "tour.fiche"),
    dureeMs: dureeOuNul(o, "dureeMs", "tour"),
  };
}

/** Agents du sélecteur (GET api/agents). Pure. */
export function lireAgents(valeur: unknown): AgentVue[] {
  if (!Array.isArray(valeur)) throw new ContratInvalide("agents", "un tableau");
  return valeur.map((v, i) => {
    const c = `agents[${i}]`;
    const o = objet(v, c);
    return { identifiant: texte(o, "identifiant", c), nom: texte(o, "nom", c), bureau: texte(o, "bureau", c), valideur: texte(o, "valideur", c) };
  });
}

/** Élément d'un tableau de noms (lot HY13) : texte non vide, jamais deviné. */
function lireNom(v: unknown, c: string): string {
  if (typeof v !== "string" || v === "") throw new ContratInvalide(c, "un texte non vide");
  return v;
}

/** Résumés de la liste (GET api/fiches), dans l'ordre du serveur. Pure. */
export function lireResumes(valeur: unknown): ResumeVue[] {
  if (!Array.isArray(valeur)) throw new ContratInvalide("resumes", "un tableau");
  return valeur.map((v, i) => {
    const c = `resumes[${i}]`;
    const o = objet(v, c);
    return {
      id: texte(o, "id", c),
      numero: texteOuNul(o, "numero", c),
      intitule: texteOuNul(o, "intitule", c),
      demandeur: texte(o, "demandeur", c),
      statut: parmi<Statut>(o, "statut", c, STATUTS),
      creeeLe: texte(o, "creeeLe", c),
      confirmeeLe: texteOuNul(o, "confirmeeLe", c),
      classement: lireClassement(o["classement"], `${c}.classement`),
      creePar: texteOuNul(o, "creePar", c),
      tempsCumuleMs: dureeOuNul(o, "tempsCumuleMs", c),
      modeles: tableau(o, "modeles", c, lireNom),
    };
  });
}

/** Texte d'une dictée (POST api/dictee, lot S1). Pure. */
export function lireDictee(valeur: unknown): DicteeVue {
  return { texte: texte(objet(valeur, "dictee"), "texte", "dictee") };
}

/** Issue du ménage (lot E3) : un entier positif ou nul, jamais deviné. Pure. */
export function lireMenage(valeur: unknown): MenageVue {
  const supprimees = entier(objet(valeur, "menage"), "supprimees", "menage");
  if (supprimees < 0) throw new ContratInvalide("menage.supprimees", "un entier positif ou nul");
  return { supprimees };
}

/** Limites des documents joints (GET api/documents/limites, lot PJ2) : entiers strictement positifs, jamais devinés. Pure. */
export function lireLimitesDocuments(valeur: unknown): LimitesDocumentsVue {
  const c = "limitesDocuments";
  const o = objet(valeur, c);
  const cf = `${c}.octetsMaxParFormat`;
  const f = objet(o["octetsMaxParFormat"], cf);
  return {
    octetsMaxEnvoi: positif(o, "octetsMaxEnvoi", c),
    caracteresMax: positif(o, "caracteresMax", c),
    fichiersMax: positif(o, "fichiersMax", c),
    octetsMaxParFormat: { txt: positif(f, "txt", cf), md: positif(f, "md", cf), docx: positif(f, "docx", cf) },
  };
}

/** Issue du dépôt des cas de sonde (lot E8) : entier positif ou nul, nom de fichier non vide, jamais devinés. Pure. */
export function lireDepotCas(valeur: unknown): DepotCasVue {
  const o = objet(valeur, "depotCas");
  const cas = entier(o, "cas", "depotCas");
  if (cas < 0) throw new ContratInvalide("depotCas.cas", "un entier positif ou nul");
  const fichier = texte(o, "fichier", "depotCas");
  if (fichier === "") throw new ContratInvalide("depotCas.fichier", "un nom de fichier");
  return { cas, fichier };
}

/** État du quota du jour d'Albert (lot K5, DEB-Q335) : lu, illisible ou en panne, ou sans objet (profil scénarisé). */
export type EtatQuota = "ok" | "indisponible" | "sansQuota";

/** Un axe du quota du jour : `limite` nulle = illimitée ou inconnue ; `reste` nul = inconnu (DEB-Q335). */
export interface AxeQuotaVue { readonly limite: number | null; readonly reste: number | null }

/**
 * `GET api/quota` (lot K5, DEB-Q329, DEB-Q335) : `requetes` et `tokens` présents pour `ok` seulement ; `alerte` décidée
 * par le serveur (DEB-Q330, sous 10 % de la limite), jamais recalculée ici (DEB-Q50) ; `modele` : nom exact du modèle
 * utilisé, connu même quota illisible, nul en IA scénarisée (lot HY12, DEB-Q452). Mêmes octets que `PointsQuotaTests`
 * (`tests/contrats/quota-reference.json`).
 */
export interface QuotaVue { readonly etat: EtatQuota; readonly requetes: AxeQuotaVue | null; readonly tokens: AxeQuotaVue | null; readonly alerte: boolean; readonly modele: string | null }

const ETATS_QUOTA: readonly string[] = ["ok", "indisponible", "sansQuota"];

/** Entier positif ou nul, ou `null` ; champ absent → `ContratInvalide`. */
function compteOuNul(o: Objet, cle: string, chemin: string): number | null {
  if (o[cle] === null) return null;
  const v = entier(o, cle, chemin);
  if (v < 0) throw new ContratInvalide(`${chemin}.${cle}`, "un entier positif ou nul");
  return v;
}

function lireAxeQuota(o: Objet, cle: string): AxeQuotaVue | null {
  if (o[cle] === null) return null;
  const axe = objet(o[cle], `quota.${cle}`);
  return { limite: compteOuNul(axe, "limite", `quota.${cle}`), reste: compteOuNul(axe, "reste", `quota.${cle}`) };
}

/**
 * Quota du jour (lot K6) : `ok` exige les deux axes ; hors `ok`, axes nuls et alerte fausse. Tout écart lève, jamais
 * deviné. Pure.
 */
export function lireQuota(valeur: unknown): QuotaVue {
  const o = objet(valeur, "quota");
  const etat = parmi<EtatQuota>(o, "etat", "quota", ETATS_QUOTA);
  const requetes = lireAxeQuota(o, "requetes");
  const tokens = lireAxeQuota(o, "tokens");
  const alerte = booleen(o, "alerte", "quota");
  const modele = texteOuNul(o, "modele", "quota");
  if (etat === "ok" && (requetes === null || tokens === null)) throw new ContratInvalide("quota", "complet (requetes et tokens) à l'état ok");
  if (etat !== "ok" && (requetes !== null || tokens !== null || alerte)) throw new ContratInvalide("quota", `sans axes ni alerte à l'état ${etat}`);
  return { etat, requetes, tokens, alerte, modele };
}

/** Nombre de fiches d'un statut (`GET api/fiches/statistiques`, lot GR1, DEB-Q361). */
export interface CompteStatutVue { readonly statut: Statut; readonly nombre: number }

/**
 * Nombre de fiches d'une catégorie, libellé rendu par le SERVEUR (DEB-Q361) ; `categorie` et `libelle` nuls pour la
 * dernière entrée seule : les fiches sans classement.
 */
export interface CompteCategorieVue { readonly categorie: string | null; readonly libelle: string | null; readonly nombre: number }

/**
 * `GET api/fiches/statistiques` (lot GR1, DEB-Q360 à DEB-Q362) : comptes de TOUTES les fiches, calculés par le serveur
 * (DEB-Q50, DEB-Q365), jamais recalculés ici. Mêmes octets que `FicheVueTests` (`tests/contrats/statistiques-reference.json`).
 */
export interface StatistiquesVue {
  readonly total: number;
  readonly brouillons: number;
  readonly terminees: number;
  /** Cinq entrées, dans l'ordre du cycle. */
  readonly parStatut: readonly CompteStatutVue[];
  /** Sept entrées dans l'ordre du catalogue, puis les fiches sans classement. */
  readonly parCategorie: readonly CompteCategorieVue[];
  /** Temps moyen de l'assistant des validées mesurées, en ms ; `null` si aucune n'est mesurée (DEB-Q362). */
  readonly tempsMoyenValideesMs: number | null;
  readonly valideesMesurees: number;
}

const CHAMPS_STATISTIQUES: readonly string[] = ["total", "brouillons", "terminees", "parStatut", "parCategorie", "tempsMoyenValideesMs", "valideesMesurees"];
const CHAMPS_COMPTE_STATUT: readonly string[] = ["statut", "nombre"];
const CHAMPS_COMPTE_CATEGORIE: readonly string[] = ["categorie", "libelle", "nombre"];

/** Catégories du catalogue (7, DEB-Q361) suivies des fiches sans classement. */
export const ENTREES_CATEGORIE = 8;

/** Champs EXACTEMENT ceux attendus, dans cet ordre : le contrat est figé à l'octet (DEB-Q361). */
function champsExacts(o: Objet, chemin: string, attendus: readonly string[]): void {
  const cles = Object.keys(o);
  if (cles.length !== attendus.length || cles.some((cle, i) => cle !== attendus[i])) throw new ContratInvalide(chemin, `de champs ${attendus.join(", ")}, dans cet ordre`);
}

/** Entier positif ou nul, jamais nul ni absent. */
function naturel(o: Objet, cle: string, chemin: string): number {
  const v = entier(o, cle, chemin);
  if (v < 0) throw new ContratInvalide(`${chemin}.${cle}`, "un entier positif ou nul");
  return v;
}

/** Tableau d'exactement `longueur` éléments, chacun lu avec son rang. */
function serie<T>(o: Objet, cle: string, chemin: string, longueur: number, lire: (v: unknown, c: string, rang: number) => T): T[] {
  const v = o[cle];
  if (!Array.isArray(v) || v.length !== longueur) throw new ContratInvalide(`${chemin}.${cle}`, `un tableau de ${longueur} entrées`);
  return v.map((element, rang) => lire(element, `${chemin}.${cle}[${rang}]`, rang));
}

function lireCompteStatut(v: unknown, c: string, rang: number): CompteStatutVue {
  const o = objet(v, c);
  champsExacts(o, c, CHAMPS_COMPTE_STATUT);
  const attendu = STATUTS[rang];
  if (o["statut"] !== attendu) throw new ContratInvalide(`${c}.statut`, String(attendu));
  return { statut: o["statut"] as Statut, nombre: naturel(o, "nombre", c) };
}

/** Texte non vide. */
function nomme(o: Objet, cle: string, chemin: string): string {
  const v = texte(o, cle, chemin);
  if (v === "") throw new ContratInvalide(`${chemin}.${cle}`, "un texte non vide");
  return v;
}

function lireCompteCategorie(v: unknown, c: string, rang: number): CompteCategorieVue {
  const o = objet(v, c);
  champsExacts(o, c, CHAMPS_COMPTE_CATEGORIE);
  const nombre = naturel(o, "nombre", c);
  if (rang < ENTREES_CATEGORIE - 1) return { categorie: nomme(o, "categorie", c), libelle: nomme(o, "libelle", c), nombre };
  if (o["categorie"] !== null || o["libelle"] !== null) throw new ContratInvalide(c, "sans catégorie ni libellé (fiches sans classement)");
  return { categorie: null, libelle: null, nombre };
}

/**
 * Statistiques de la liste (lot GR2, DEB-Q361, DEB-Q362) : champs exacts et dans l'ordre, cinq statuts dans l'ordre du
 * cycle, huit entrées de catégorie (la dernière sans classement), entiers positifs ou nuls ; temps moyen nul si et
 * seulement si aucune validée n'est mesurée, validées mesurées jamais plus nombreuses que les validées. Tout écart lève,
 * jamais deviné (comme `lireQuota`). Pure.
 */
export function lireStatistiques(valeur: unknown): StatistiquesVue {
  const c = "statistiques";
  const o = objet(valeur, c);
  champsExacts(o, c, CHAMPS_STATISTIQUES);
  const total = naturel(o, "total", c);
  const brouillons = naturel(o, "brouillons", c);
  const terminees = naturel(o, "terminees", c);
  const parStatut = serie(o, "parStatut", c, STATUTS.length, lireCompteStatut);
  const parCategorie = serie(o, "parCategorie", c, ENTREES_CATEGORIE, lireCompteCategorie);
  const tempsMoyenValideesMs = dureeOuNul(o, "tempsMoyenValideesMs", c);
  const valideesMesurees = naturel(o, "valideesMesurees", c);
  if ((tempsMoyenValideesMs === null) !== (valideesMesurees === 0)) throw new ContratInvalide(`${c}.tempsMoyenValideesMs`, "nul si et seulement si aucune validée n'est mesurée");
  const validees = parStatut.reduce((nombre, compte) => (compte.statut === "Validee" ? compte.nombre : nombre), 0);
  if (valideesMesurees > validees) throw new ContratInvalide(`${c}.valideesMesurees`, "au plus le nombre de validées");
  return { total, brouillons, terminees, parStatut, parCategorie, tempsMoyenValideesMs, valideesMesurees };
}

/** Corps d'un refus ou d'une panne (`{ code, message }`) ; `null` si le corps n'a pas cette forme. Pure. */
export function lireErreur(valeur: unknown): ErreurVue | null {
  if (typeof valeur !== "object" || valeur === null) return null;
  const o = valeur as Objet;
  return typeof o["code"] === "string" && typeof o["message"] === "string" ? { code: o["code"], message: o["message"] } : null;
}
