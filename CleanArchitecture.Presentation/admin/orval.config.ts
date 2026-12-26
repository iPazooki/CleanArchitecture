import { readFileSync } from "node:fs";
import { defineConfig } from "orval";

// The AppHost's settings own the local ports, so a changed API port needs no edit here.
const appHostSettings = JSON.parse(
  readFileSync("../../CleanArchitecture.Aspire/CleanArchitecture.AppHost/appsettings.json", "utf-8"),
) as { Project: { Ports: { ApiHttp: number } } };

export default defineConfig({
  cleanArchitecture: {
    input: {
      target: `http://localhost:${appHostSettings.Project.Ports.ApiHttp}/openapi/v1.json`,
    },
    output: {
      mode: "tags-split",
      target: "./src/lib/api",
      schemas: "./src/lib/api/model",
      client: "react-query",
      httpClient: "fetch",
      indexFiles: true,
      clean: true,
      formatter: "prettier",
      override: {
        mutator: {
          path: "./src/lib/orval-fetch.ts",
          name: "orvalFetch",
        },
      },
    },
  }
});
