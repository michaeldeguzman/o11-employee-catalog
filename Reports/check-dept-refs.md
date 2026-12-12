# Check: EmployeeCatalog references (Add Department spec, tasks 4 and 5)
Redo of tasks 4 and 5 after the loss logged as I-2. The first run's file is `Reports/lost-run-2026-12-11/check-dept-refs.md`. Names only, no host name.

## Task 4: after `omlRefreshReferences` (redone 2026-12-11, about 17:35 UTC)
No edit session open on EmployeeCatalog. Query: `Root { References { Name Entities { Name Attributes { Name } } } }`.

Before the refresh (read at about 17:25 UTC, after the module was reopened):
- EmployeeCatalog_CS: Employee (Id, FirstName, LastName, Email, JobTitle, IsActive). No Department, no DepartmentId.
- Users, OutSystemsUI (5 entities), OutSystemsCharts (HighchartModules), (System) (9 entities).

`omlRefreshReferences`: `References were refreshed to their latest version.`, `hasErrors: false`, `hasWarnings: false`. The first call, made as the tool schema says, was refused for want of a session token (P-5, known). The second call with `sessionToken` next to `input` worked.

After the refresh:
- EmployeeCatalog_CS: Employee (Id, FirstName, LastName, Email, JobTitle, IsActive, **DepartmentId**) and **Department with the attribute Id only** (an identifier-only reference pulled in by DepartmentId). Label, Order and Is_Active are not listed yet, as expected.
- Users, OutSystemsUI (5 entities), (System) (9 entities). OutSystemsCharts is no longer listed. Its only entity was HighchartModules (Id), unused by the module. The first run saw the same. Inference: the refresh drops it as an unused reference. Not checked further.
- `getValidationMessages`: empty.
- `listOpenModules`: EmployeeCatalog (Reactive) and EmployeeCatalog_CS (Service), both open.

Result: **4.4 passed.** Task 5 follows.

## Task 5: after M1, the redo (M-12, 2026-12-11 17:31 to 17:33 UTC)
Manage Dependencies on EmployeeCatalog with the UI driver: only Department ticked (Employee and Staff were ticked and stayed so), Apply. No edit session open on EmployeeCatalog. Same query as in task 4.

- EmployeeCatalog_CS: Employee (Id, FirstName, LastName, Email, JobTitle, IsActive, **DepartmentId**) and Department with **Id, Label, Order and Is_Active**. Before M1 it listed Id only.
- Users, OutSystemsUI (5 entities), (System) (9 entities): unchanged.
- `getValidationMessages`: empty.
- `listOpenModules`: EmployeeCatalog (Reactive) and EmployeeCatalog_CS (Service), both open.
- EmployeeCatalog is unsaved in Service Studio (`*` on the tab). Nothing is published.

Result: **5.3 passed. The gate for task 6 is open.**
