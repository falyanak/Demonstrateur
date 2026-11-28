import "./styles/main.scss";
import { creerClient } from "./core/api.ts";
import { choisirAgent, lireMemorise, memoriser } from "./core/agentCourant.ts";
import { choisirPage, type ChargeurPage, type ContextePage } from "./core/aiguillage.ts";
import { attributBootstrap, bascule, basculer, choisirTheme, lireTheme, memoriserTheme, REQUETE_SOMBRE, type Theme } from "./core/theme.ts";
import { Url } from "./core/Url.ts";
import { choisirMaquette, lireMaquette, MAQUETTES, memoriserMaquette } from "./features/dialogue/maquettes.ts";

// Point d'entrée UNIQUE : coquille sans décision (sélecteurs d'agent et de maquette, aiguillage). Tout le reste est testé ailleurs.

const pages: Readonly<Record<string, ChargeurPage>> = {
  liste: () => import("./features/liste/PageListe.ts").then((module) => module.page),
  dialogue: () => import("./features/dialogue/PageDialogue.ts").then((module) => module.page),
};

const client = creerClient((url, init) => fetch(url, init), (chemin) => Url.resolve(chemin));

function stockage(): Storage | undefined {
  try {
    return globalThis.localStorage;
  } catch {
    return undefined;
  }
}

async function monterSelecteurAgent(): Promise<void> {
  const selecteur = document.getElementById("agent-courant");
  if (!(selecteur instanceof HTMLSelectElement)) return;
  const issue = await client.agents();
  if (!issue.ok) {
    selecteur.title = issue.erreur.message;
    return;
  }
  const retenu = choisirAgent(issue.valeur, lireMemorise(stockage()));
  selecteur.replaceChildren(...issue.valeur.map((agent) => new Option(`${agent.nom} — ${agent.bureau}`, agent.identifiant, false, agent.identifiant === retenu)));
  selecteur.disabled = issue.valeur.length === 0;
  selecteur.addEventListener("change", () => memoriser(stockage(), selecteur.value));
  if (retenu !== null) memoriser(stockage(), retenu);
}

// Sélecteur « Maquette » de l'en-tête (E2, DEB-Q143) : rempli depuis le registre, choix mémorisé par navigateur,
// changement signalé à la page montée (appliqué à chaud). Effet seul : le choix est fait par choisirMaquette (pur).
const rappelsMaquette: ((code: string) => void)[] = [];

function monterSelecteurMaquette(): void {
  const selecteur = document.getElementById("maquette-courante");
  if (!(selecteur instanceof HTMLSelectElement)) return;
  const retenue = choisirMaquette(MAQUETTES.map((maquette) => maquette.code), lireMaquette(stockage()));
  selecteur.replaceChildren(...MAQUETTES.map((maquette) => new Option(maquette.libelle, maquette.code, false, maquette.code === retenue)));
  selecteur.disabled = MAQUETTES.length < 2;
  selecteur.addEventListener("change", () => {
    memoriserMaquette(stockage(), selecteur.value);
    for (const rappel of rappelsMaquette) rappel(selecteur.value);
  });
}

// Barre d'application hors de la zone qui défile (E1b, DEB-Q150 ; E1c, DEB-Q151) : sa hauteur réelle (deux lignes en
// petit écran) est exposée en variable CSS, lue par la colonne Dialogue (main.scss). Effet seul, aucune décision.
function suivreHauteurBarre(): void {
  const barre = document.querySelector<HTMLElement>(".barre-app");
  if (barre === null || typeof ResizeObserver === "undefined") return;
  const poser = () => document.documentElement.style.setProperty("--hauteur-barre", `${barre.offsetHeight}px`);
  new ResizeObserver(poser).observe(barre);
  poser();
}

// Thème clair / sombre (E6, DEB-Q157, DEB-Q170) : le script du <head> a déjà posé le thème avant le premier affichage ;
// la bascule de la barre le change et le mémorise ; tant que rien n'est mémorisé, la préférence du système est suivie
// en direct. Effet seul : le choix est fait par choisirTheme (pur).
function monterTheme(): void {
  const bouton = document.getElementById("theme-bascule");
  if (!(bouton instanceof HTMLButtonElement)) return;
  const systeme = typeof globalThis.matchMedia === "function" ? globalThis.matchMedia(REQUETE_SOMBRE) : null;
  let theme: Theme = choisirTheme(lireTheme(stockage()), systeme?.matches === true);
  const appliquer = () => {
    document.documentElement.setAttribute("data-bs-theme", attributBootstrap(theme));
    bouton.setAttribute("aria-pressed", bascule(theme));
  };
  appliquer();
  bouton.disabled = false;
  bouton.addEventListener("click", () => {
    theme = basculer(theme);
    memoriserTheme(stockage(), theme);
    appliquer();
  });
  systeme?.addEventListener("change", (evenement) => {
    theme = choisirTheme(lireTheme(stockage()), evenement.matches);
    appliquer();
  });
}

const contexte: ContextePage = {
  client,
  agent: () => {
    const selecteur = document.getElementById("agent-courant");
    return selecteur instanceof HTMLSelectElement && selecteur.value !== "" ? selecteur.value : null;
  },
  aller: (chemin) => globalThis.location.assign(Url.resolve(chemin)),
  adresse: (chemin) => Url.resolve(chemin),
  maquette: () => {
    const selecteur = document.getElementById("maquette-courante");
    return selecteur instanceof HTMLSelectElement && selecteur.value !== "" ? selecteur.value : null;
  },
  surMaquette: (rappel) => void rappelsMaquette.push(rappel),
};

async function monterPage(): Promise<void> {
  const racine = document.getElementById("app");
  if (racine === null) return;
  const charger = choisirPage(pages, racine.dataset["page"]);
  if (charger !== null) await (await charger()).monter(racine, contexte);
}

monterTheme();
suivreHauteurBarre();
monterSelecteurMaquette();
void Promise.all([monterSelecteurAgent(), monterPage()]);
