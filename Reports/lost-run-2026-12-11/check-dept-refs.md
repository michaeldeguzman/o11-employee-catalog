# Reference checks for EmployeeCatalog (Add Department), 2026-12-10
Read with `runQuery` `Root { References { Name Entities { Name Attributes { Name } } } }` on EmployeeCatalog. This needs no edit session, and none was opened on EmployeeCatalog in this spec.
## Before the refresh (task 4.2), read 2026-12-10T15:14:46Z, after publish 1 of EmployeeCatalog_CS
- References: OutSystemsCharts, OutSystemsUI, (System), Users, EmployeeCatalog_CS.
- EmployeeCatalog_CS: entity Employee with six attributes (Id, FirstName, LastName, Email, JobTitle, IsActive). **No DepartmentId. No Department.**
- Other references unchanged: OutSystemsCharts 1 entity, OutSystemsUI 5, (System) 9, Users 0.
- `getValidationMessages` on EmployeeCatalog: empty. The publish message "Potential Incompatible Consumer" (P-6) does not show as a validation message in the module.
- `listOpenModules`: both modules open (EmployeeCatalog Reactive, EmployeeCatalog_CS Service).
## Gate before the refresh (task 4.1)
`ss_state` showed the tab list with EmployeeCatalog as a background tab named `EmployeeCatalog (EmployeeCatalogO11)`, with no `*` mark (the skill marks an unsaved tab with a leading `*`). The user said to go ahead if the tab was not unsaved and he had made no hand edits. I took "no hand edits" as the user's statement. No edit session was open on EmployeeCatalog.
## Refresh (task 4.3), 2026-12-10T15:17:31Z
`omlRefreshReferences` for EmployeeCatalog, with the session token next to `input` (P-5). Answer: "References were refreshed to their latest version.", `hasErrors: false`, `hasWarnings: false`.
## After the refresh (task 4.4)
- EmployeeCatalog_CS: entity Employee now has **seven** attributes, the six old ones and **DepartmentId**. As expected.
- **Not as expected:** the same reference also lists an entity **Department with the attribute Id only**. The design said Department would not be referenced until Manage Dependencies. Inference: the refreshed Employee.DepartmentId has the type "Department Identifier", so Service Studio pulls in the Department identifier as a dependency. It lists only Id, as it does for the System entities (Activity, Role and others show only Id). Department's Label, Order and Is_Active are not in the reference, so `GetEmployees.List.Current.Department.Label` can't be used yet. M1 is still needed, and its success test is now: Department lists Id, Label, Order and Is_Active.
- Other references unchanged: OutSystemsUI 5 entities, (System) 9, Users 0. OutSystemsCharts is no longer in the list. Its only entity was HighchartModules (Id), unused by the module. Inference: the refresh dropped it as an unused reference. Not checked further, out of scope.
- `getValidationMessages` on EmployeeCatalog: empty. So the "Potential Incompatible Consumer" message of publish 1 (P-6) did not turn into any validation message in EmployeeCatalog.
- `ss_state` after the refresh: the tab is now `* EmployeeCatalog (EmployeeCatalogO11)`, unsaved. Expected: the refresh changes the module in memory. Nothing is published.

## After M1, Manage Dependencies (task 5.3), read 2026-12-10 after the Apply
- EmployeeCatalog_CS reference: **Department with Id, Label, Order and Is_Active** (before M1: Id only). Employee with seven attributes including DepartmentId.
- `getValidationMessages` on EmployeeCatalog: empty. `listOpenModules`: both modules open.
- `ss_state`: EmployeeCatalog tab unsaved (`*`), as expected after Manage Dependencies. Nothing published.
- No edit session has been opened on EmployeeCatalog in this spec. Task 6's session is the first.
- Gate for task 6: passed. Logged as M-11 in `interventions.md`, with every ss-vision tool result.
