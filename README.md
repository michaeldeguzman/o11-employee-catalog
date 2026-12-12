# Employee Catalog (O11)

This build exists to test [servicestudio-ui-macos](https://github.com/michaeldeguzman/servicestudio-ui-macos) (called ss-vision-mcp until 0.2.0), the macOS UI driver for the Service Studio steps the Service Studio MCP can't do, such as Manage Dependencies and creating apps and modules. Kiro did the model work through the Service Studio MCP and handed every UI step it could to the driver. `Reports/ss-vision-log.md` records each of those steps.

The app itself, EmployeeCatalogO11, is a read-only staff directory with 20 fictional employees. Staff find a colleague's name, job title and email in one place.

- O11 modules: EmployeeCatalog_CS (Service module: Employee entity, Staff role, sample data) and EmployeeCatalog (Reactive Web: Employee_List and Employee_Detail)
- Environment: personal O11 development environment (<env>)
- Built with Kiro through the Service Studio MCP, using [O11 SDD Base](https://github.com/michaeldeguzman/o11-mcp-base).

## Status
- First build (spec `employee-catalog`): done and published. Five of six acceptance criteria were proven by the agent. AC-01 (Staff-only access) was closed by hand with a Staff test user.
- Department change (spec `employee-catalog-department`): done and published. Browser checks AC-01 to AC-08 passed (`Reports/check-browser-department.md`).
- `Reports/lost-run-2026-12-11/` is the first department run, kept as history. Its changes were lost when the module was closed without saving (see I-2 in `Reports/interventions.md`).

## Where things are

- `.kiro/specs/`: requirements, design and tasks for each spec. Each change gets its own spec.
- `Lambdas/`: every Model API lambda sent to Service Studio, numbered in the order sent.
- `Reports/`: baseline.md, checks against the acceptance criteria, and `interventions.md`.
  - `Reports/ss-vision-log.md`: one row per servicestudio-ui-macos flow (the file keeps its old name): result, duration, Allow dialogs shown, anything that needed the user.
  - `Reports/build/`: scripts and working files.
  - `Reports/screenshots/`: browser-check screenshots, in `<date>-<check>/` folders.
  - `Reports/modeldiff/`: the diff report and notes for each task. The snapshots themselves are ignored by `.gitignore`.

## Licence
MIT, see LICENSE.
