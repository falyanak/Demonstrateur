// Sonde RF0 (plan-v6 §6.2), COQUILLE : lit une COPIE de la base en lecture seule, écrit un rapport JSON à côté du script.
// Usage : node Sonder-Base.mjs C:\chemin\de\la\copie\fiches.db
// Codes de sortie : 0 rapport écrit (écarts éventuels compris) ; 1 usage ou base refusée ; 2 base illisible.
import { createHash } from "node:crypto";
import { closeSync, existsSync, openSync, readFileSync, readSync, statSync, writeFileSync } from "node:fs";
import { dirname, join } from "node:path";
import { fileURLToPath } from "node:url";
import { DatabaseSync } from "node:sqlite";
import { rapport, SCHEMAS } from "./Sonde-Base.mjs";

const finir = (code, message) => { console.error(message); process.exit(code); };
// SQLite crée un -wal VIDE à la lecture d'une base en mode WAL : il ne porte rien, il vaut « absent ».
const present = (chemin) => existsSync(chemin) && statSync(chemin).size > 0;
const empreinte = (chemin) => (present(chemin) ? createHash("sha256").update(readFileSync(chemin)).digest("hex").toUpperCase() : null);

function entete(chemin) {
  const octets = Buffer.alloc(20);
  const fichier = openSync(chemin, "r");
  try { readSync(fichier, octets, 0, 20, 0); } finally { closeSync(fichier); }
  return octets;
}

function lire(chemin) {
  const base = new DatabaseSync(chemin, { readOnly: true });
  try {
    base.exec("PRAGMA query_only = ON; BEGIN;"); // un seul instantané pour toutes les lectures
    const tout = (sql) => { const r = base.prepare(sql); r.setReadBigInts(true); return r.all(); };
    const nombre = (v) => (v === null ? null : Number(v));
    const schema = Number(tout("PRAGMA user_version;")[0].user_version);
    if (!SCHEMAS.includes(schema)) return { schema };
    const integrite = tout("PRAGMA integrity_check;");
    return {
      schema,
      integrite: integrite.length === 1 && integrite[0].integrity_check === "ok",
      clesEtrangeres: tout("PRAGMA foreign_key_check;").length,
      fiches: tout("SELECT Id, Numero, Statut, CreeeLe, ConfirmeeLe, Contenu FROM Fiches ORDER BY CreeeLe, rowid;")
        .map((l) => ({ id: l.Id, numero: l.Numero, statut: Number(l.Statut), creeeLe: l.CreeeLe, confirmeeLe: l.ConfirmeeLe, contenu: l.Contenu })),
      echanges: tout("SELECT FicheId, Rang, Auteur, Texte FROM Echanges ORDER BY FicheId, Rang;")
        .map((l) => ({ ficheId: l.FicheId, rang: Number(l.Rang), auteur: Number(l.Auteur), longueur: l.Texte.length })),
      transitions: schema === 1 ? [] : tout("SELECT FicheId, Rang, Avant, Apres FROM Transitions ORDER BY FicheId, Rang;")
        .map((l) => ({ ficheId: l.FicheId, rang: Number(l.Rang), avant: nombre(l.Avant), apres: Number(l.Apres) })),
    };
  } finally {
    base.close();
  }
}

const chemin = process.argv[2];
if (process.argv.length !== 3) finir(1, "Usage : node Sonder-Base.mjs <copie de fiches.db>");
if (!existsSync(chemin) || !statSync(chemin).isFile()) finir(1, "REFUS : fichier introuvable.");
const tete = entete(chemin);
if (tete.toString("latin1", 0, 15) !== "SQLite format 3") finir(1, "REFUS : ce fichier n'est pas une base SQLite.");

const modeWal = tete[18] === 2;
const wal = `${chemin}-wal`;
const avant = [empreinte(chemin), empreinte(wal)];
const octetsWal = present(wal) ? statSync(wal).size : null;
let lu;
try {
  lu = lire(chemin);
} catch (erreur) {
  // Le message n'est jamais affiché : seul le code l'est.
  finir(2, `BASE ILLISIBLE (code ${Number(erreur?.errcode) || "inconnu"}) : aucun rapport écrit.`);
}
if (lu.fiches === undefined) {
  const indice = modeWal && octetsWal === null ? " Le fichier -wal n'est pas à côté de la copie : recopier fiches.db ET fiches.db-wal." : "";
  finir(1, `REFUS : schéma ${lu.schema} inconnu (attendus : ${SCHEMAS.join(", ")}).${indice}`);
}

const maintenant = new Date();
const resultat = {
  sonde: "RF0c (25/12/2026)",
  releveLe: maintenant.toISOString(),
  fichier: {
    octets: statSync(chemin).size, sha256: avant[0], modeWal, octetsWal,
    inchange: avant[0] === empreinte(chemin) && avant[1] === empreinte(wal),
  },
  ...rapport(lu),
};
const sortie = join(dirname(fileURLToPath(import.meta.url)), `rapport-RF0-${maintenant.toISOString().slice(0, 19).replace(/[-:]/g, "").replace("T", "-")}Z.json`);
writeFileSync(sortie, JSON.stringify(resultat, null, 2) + "\n", { flag: "wx" });

const c = resultat.comptes;
console.log(`Schéma ${resultat.schema} ; intégrité ${resultat.integrite ? "ok" : "EN DÉFAUT"} ; clés étrangères violées : ${resultat.clesEtrangeresViolees}`);
console.log(`Fiches ${c.fiches}, échanges ${c.echanges}, transitions ${c.transitions}`);
console.log(`Maximums : message ${resultat.longueurs.messageAgent.maximum ?? "-"}, rubrique ${resultat.longueurs.rubrique.maximum ?? "-"}, commentaire ${resultat.longueurs.commentaire.maximum ?? "-"}`);
console.log(`Fiches en écart : ${resultat.ecarts.fichesEnEcart} ; copie inchangée : ${resultat.fichier.inchange ? "oui" : "NON"}`);
if (modeWal && octetsWal === null) console.log("ATTENTION : aucun fichier -wal (ou vide) à côté de la copie. Normal s'il n'existait pas sur le serveur ; sinon les dernières écritures manquent.");
console.log(`RAPPORT ÉCRIT : ${sortie}`);
