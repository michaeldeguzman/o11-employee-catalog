---
inclusion: always
---

- This project changes the O11 modules: EmployeeCatalog_CS (Service module) and EmployeeCatalog (Reactive Web), both in the application EmployeeCatalogO11. Environment: <env>, personal development only.
- Only change these modules. Read other modules only if they are loaded as references.
- Save every lambda sent to applyModelApiCode as a numbered file in `Lambdas/` (001-<task>-<step>.cs, ...), with the exact text sent, before reading the result.
- Write checks and reports in `Reports/`. Log every fix after the first build, any manual work in Service Studio, and any platform problem in `Reports/interventions.md`.
- The Service Studio MCP server speaks contract 2 (Service Studio 11.55.100). Follow the servicestudio-mcp-oml skill's `reference/contracts.md` for contract 2 on every write.
- UI steps (create the application and modules, add or remove dependencies, show an element in the editor, close tabs) are done by the servicestudio-ui-macos UI driver (called ss-vision-mcp until 0.2.0), following `#service-studio-ui`. Each is a manual step in the spec marked "Done by: UI driver", logged as M-n in `Reports/interventions.md`, and as a row in `Reports/ss-vision-log.md`. Never write the environment host name in either file.
- The usage record is off for this project.

## Browser checks

- Read a result only after loading has settled. An empty table and a table still loading can look the same.
- To test a user without a role, use a separate test user without the role.
- Do not write test users' emails or other personal details in reports.
- Save screenshots in `Reports/screenshots/<date>-<check>/`, numbered in the order taken.
