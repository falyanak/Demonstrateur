import { defineConfig } from "vitest/config";

// Prime sur vite.config.ts pour les tests (gabarit F7) : environnement Node, globales du navigateur simulées.
export default defineConfig({
  test: {
    environment: "node",
    globals: true,
    include: ["tests/**/*.{test,spec}.ts"],
    coverage: {
      provider: "v8",
      include: ["src/**/*.ts"],
      // Coquilles DOM des pages, du micro (S1) et du panneau « Graphiques » (GR2, nommée en entier) seules exclues (DEB-Q49) :
      // leurs décisions vivent dans des modules purs, mesurés.
      exclude: ["src/main.ts", "src/**/*.d.ts", "src/features/**/Page*.ts", "src/core/micro.ts", "src/features/liste/PanneauGraphiques.ts"],
      reporter: ["text", "html"],
    },
  },
});
