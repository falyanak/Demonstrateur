// Sonde RF0 (plan-v6 §6.2), partie PURE : lignes de la base → rapport. Ni disque, ni horloge, ni console.
// Le rapport ne porte que des comptes, des longueurs, des dates agrégées, des GUID et des numéros de fiche :
// jamais un contenu, un nom, un login ni le message d'une erreur de lecture (il citerait le contenu).

export const SCHEMAS = [1, 2, 3, 4, 5, 6];
export const STATUTS = ["Brouillon", "Soumise", "Validee", "ACompleter", "Refusee"];
const RUBRIQUES = [
  "application", "intitule", "resume", "situationActuelle", "difficultes", "exempleRepresentatif", "resultatRecherche",
  "criteresReussite", "solutionEnvisagee", "utilisateursConcernes", "processusMetier", "liens", "beneficesAttendus",
  "echeance", "contraintes", "documentsReferences", "pointsAClarifier",
];
const TICKS_1970 = 621355968000000000n;

/** Longueurs en unités UTF-16, comme `string.Length` en C# ; médiane et 95e centile au rang le plus proche. */
export function repartition(valeurs) {
  if (valeurs.length === 0) return { nombre: 0, mediane: null, centile95: null, maximum: null };
  const tri = [...valeurs].sort((a, b) => a - b);
  const rang = (p) => tri[Math.max(0, Math.ceil(p * tri.length) - 1)];
  return { nombre: tri.length, mediane: rang(0.5), centile95: rang(0.95), maximum: tri[tri.length - 1] };
}

/** GUID .NET stocké en BLOB (`Guid.ToByteArray` : trois premiers groupes petit-boutistes) → texte. */
export function guid(octets) {
  if (octets.length !== 16) return "identifiant-invalide";
  const h = (...rangs) => rangs.map((r) => octets[r].toString(16).padStart(2, "0")).join("");
  return [h(3, 2, 1, 0), h(5, 4), h(7, 6), h(8, 9), h(10, 11, 12, 13, 14, 15)].join("-");
}

/** Ticks UTC de .NET → jour AAAA-MM-JJ ; hors plage → null. */
export function jour(ticks) {
  const date = new Date(Number((BigInt(ticks) - TICKS_1970) / 10000n));
  return Number.isNaN(date.getTime()) ? null : date.toISOString().slice(0, 10);
}

/** Numéros `EB-AAAA-NNNN` : rangs manquants par année, nombre de numéros d'une autre forme (jamais cités). */
export function numeros(liste) {
  const parAnnee = new Map();
  let illisibles = 0;
  for (const numero of liste) {
    const lu = /^EB-(\d{4})-(\d{4})$/.exec(numero);
    if (lu === null) { illisibles++; continue; }
    if (!parAnnee.has(lu[1])) parAnnee.set(lu[1], new Set());
    parAnnee.get(lu[1]).add(Number(lu[2]));
  }
  const annees = [...parAnnee].sort(([a], [b]) => (a < b ? -1 : 1)).map(([annee, rangs]) => {
    const dernier = Math.max(...rangs);
    const manquants = [];
    for (let rang = 1; rang < dernier; rang++) if (!rangs.has(rang)) manquants.push(rang);
    return { annee: Number(annee), attribues: rangs.size, dernierRang: dernier, rangsManquants: manquants };
  });
  return { annees, illisibles };
}

function lireContenu(contenu) {
  try {
    const lu = JSON.parse(contenu);
    const objet = (v) => typeof v === "object" && v !== null && !Array.isArray(v);
    return objet(lu) && lu.v === 1 && objet(lu.enTete) && objet(lu.champs) && Array.isArray(lu.decisions) ? lu : null;
  } catch {
    return null;
  }
}

/** Écarts d'invariants d'une fiche : codes seuls. `transitions` et `echanges` dans l'ordre des rangs. */
export function ecartsDe(fiche, contenu, echanges, transitions) {
  const ecarts = [];
  const si = (condition, code) => { if (condition) ecarts.push(code); };
  si(echanges.some((e, i) => e.rang !== i + 1), "echanges.rangs");
  si(transitions.some((t, i) => t.rang !== i + 1), "transitions.rangs");
  si(transitions.some((t, i) => i > 0 && t.avant !== transitions[i - 1].apres), "cycle.rompu");
  if (transitions.length > 0) si(transitions[transitions.length - 1].apres !== fiche.statut, "statut.differentDeLaDerniereTransition");
  // Un numéro est attribué à la première soumission et n'est jamais retiré.
  si(fiche.numero === null && (fiche.statut !== 0 || transitions.some((t) => t.apres === 1)), "numero.efface");
  si([1, 2, 3, 4].includes(fiche.statut) && fiche.confirmeeLe === null, "confirmation.absente");
  if (contenu === null) return [...ecarts, "contenu.illisible"];
  si(contenu.id !== guid(fiche.id), "contenu.autreIdentifiant");
  si(contenu.statut !== STATUTS[fiche.statut], "contenu.autreStatut");
  si((contenu.numero ?? null) !== fiche.numero, "contenu.autreNumero");
  si(Object.keys(contenu.champs).some((code) => !RUBRIQUES.includes(code)), "contenu.rubriqueInconnue");
  const decisions = transitions.filter((t) => t.avant === 1).length;
  si(contenu.decisions.length < decisions, "decision.perdue");
  // Base née au schéma 1 : les transitions d'avant la migration n'existent pas ; l'excédent n'y prouve rien.
  si(transitions.length > 0 && transitions[0].avant === null && contenu.decisions.length > decisions, "decision.sansTransition");
  return ecarts;
}

const texte = (v) => (typeof v === "string" ? [v.length] : []);
const grouper = (lignes) => {
  const groupes = new Map();
  for (const ligne of lignes) {
    const cle = guid(ligne.ficheId);
    if (!groupes.has(cle)) groupes.set(cle, []);
    groupes.get(cle).push(ligne);
  }
  return groupes;
};

/** Rapport complet. `lu` : schema, integrite (booléen), clesEtrangeres (compte), fiches, echanges, transitions. Pure. */
export function rapport(lu) {
  const echanges = grouper(lu.echanges);
  const transitions = grouper(lu.transitions);
  const fiches = lu.fiches.map((fiche) => {
    const id = guid(fiche.id);
    const contenu = lireContenu(fiche.contenu);
    const siens = echanges.get(id) ?? [];
    const cycle = transitions.get(id) ?? [];
    return { id, fiche, contenu, siens, cycle, ecarts: ecartsDe(fiche, contenu, siens, lu.schema === 1 ? [] : cycle) };
  });
  const lisibles = fiches.filter((f) => f.contenu !== null);
  const compter = (condition) => fiches.filter(condition).length;
  const compterLisibles = (condition) => lisibles.filter(condition).length;
  const champs = lisibles.flatMap((f) => RUBRIQUES.map((code) => [code, f.contenu.champs[code]])).filter(([, c]) => typeof c === "object" && c !== null);
  const decisions = lisibles.flatMap((f) => f.contenu.decisions).filter((d) => typeof d === "object" && d !== null);
  const documents = lisibles.flatMap((f) => (Array.isArray(f.contenu.documents) ? f.contenu.documents : [])).filter((d) => typeof d === "object" && d !== null);
  const parJour = {};
  for (const f of fiches) { const j = jour(f.fiche.creeeLe) ?? "date-invalide"; parJour[j] = (parJour[j] ?? 0) + 1; }
  const enEcart = fiches.filter((f) => f.ecarts.length > 0);
  const parCode = {};
  for (const code of enEcart.flatMap((f) => f.ecarts)) parCode[code] = (parCode[code] ?? 0) + 1;
  return {
    schema: lu.schema,
    integrite: lu.integrite,
    clesEtrangeresViolees: lu.clesEtrangeres,
    comptes: {
      fiches: lu.fiches.length, echanges: lu.echanges.length, transitions: lu.transitions.length,
      parStatut: Object.fromEntries(STATUTS.map((nom, rang) => [nom, compter((f) => f.fiche.statut === rang)])),
      brouillonsDialogues: compter((f) => f.fiche.statut === 0 && f.siens.length > 0),
      sansLogin: compterLisibles((f) => typeof f.contenu.enTete.creePar !== "string"),
      sansClassement: compterLisibles((f) => f.contenu.classement === undefined),
      avecDocuments: compterLisibles((f) => Array.isArray(f.contenu.documents)),
      sansTransition: compter((f) => f.cycle.length === 0),
      contenuIllisible: fiches.length - lisibles.length,
    },
    creeesParJourUtc: Object.fromEntries(Object.entries(parJour).sort(([a], [b]) => (a < b ? -1 : 1))),
    longueurs: {
      unite: "unités UTF-16 (string.Length)",
      messageAgent: repartition(lu.echanges.filter((e) => e.auteur === 0).map((e) => e.longueur)),
      messageIA: repartition(lu.echanges.filter((e) => e.auteur === 1).map((e) => e.longueur)),
      rubrique: repartition(champs.flatMap(([, c]) => texte(c.valeur))),
      rubriqueMaximumParCode: Object.fromEntries(RUBRIQUES.map((code) => [code, repartition(champs.filter(([c]) => c === code).flatMap(([, c]) => texte(c.valeur))).maximum])),
      proposition: repartition(champs.flatMap(([, c]) => texte(c.proposition?.valeur))),
      justification: repartition(champs.flatMap(([, c]) => texte(c.proposition?.justification))),
      commentaire: repartition(decisions.flatMap((d) => texte(d.commentaire))),
      documentCaracteres: repartition(documents.flatMap((d) => (Number.isInteger(d.caracteres) ? [d.caracteres] : []))),
      contenuJson: repartition(lu.fiches.map((f) => f.contenu.length)),
      echangesParFiche: repartition(fiches.map((f) => f.siens.length)),
    },
    numeros: numeros(lu.fiches.flatMap((f) => (f.numero === null ? [] : [f.numero]))),
    ecarts: {
      fichesEnEcart: enEcart.length,
      parCode,
      fiches: enEcart.map((f) => ({ id: f.id, numero: /^EB-\d{4}-\d{4}$/.test(f.fiche.numero ?? "") ? f.fiche.numero : null, statut: STATUTS[f.fiche.statut], ecarts: f.ecarts })),
    },
  };
}
