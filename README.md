# Employee Catalog (O11)

EmployeeCatalogO11 is a read-only staff directory. Staff find a colleague's name, job title and email in one place. It is a demo with 20 fictional employees, and it also tests the servicestudio-ui-macos server (called ss-vision-mcp until 0.2.0) for the Service Studio steps the Service Studio MCP can't do.

- O11 modules: EmployeeCatalog_CS (Service module: Employee entity, Staff role, sample data) and EmployeeCatalog (Reactive Web: Employee_List and Employee_Detail)
- Environment: personal O11 development environment (<env>)
- Built with Kiro through the Service Studio MCP, using O11 SDD Base.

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
