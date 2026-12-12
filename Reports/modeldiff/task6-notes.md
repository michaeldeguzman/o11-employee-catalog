# Model diff notes: task 6, Employee_List and Employee_Detail
States only what the diff report shows. Anything else is marked "inference". The lambdas' intent comes from the spec and from Lambdas/, not from the module.
- Spec: `.kiro/specs/employee-catalog/`, task 6
- Lambdas in this chain: `Lambdas/014-t6-probe-facts.cs` to `Lambdas/023-t6-detail-widgets.cs`. Probes (saved nothing): 014, 015, 016 (compile error in my lambda, fixed by 017), 017, 018. Writes: 019 to 023.
- Merge: `merged: true`, "All of the agent's changes were merged.", between the before-snapshot (07:25:50Z) and the after-snapshot (07:34:05Z). Whether it was accepted in full is the user's call in Compare and Merge, and is not recorded here.
- Report: `Reports/modeldiff/task6-diff.md`
- Snapshot script: o11snap.py 0.1.3. Both manifests: 0 errors. `skippedReferenced` 312 before and 312 after, same per list. The before-snapshot took 114 s and the after 124 s. The first before-snapshot, with 0.1.2, timed out: P-3.

## Scope check (before the merge)
Matches the element plan: E7 (019, 021, 022) and E8 (020, 023). Additions that the plan did not list: a page title text in the Title placeholder of each screen, and a "Search by first or last name" label for the search Input. Nothing else added, no planned row missing. Differences from the order in tasks.md: Employee_Detail was built before the list widgets, because the row link needs its target, and the lambda numbers shifted with the extra probes. Validation before the merge: none. Along the way only the expected "Unused Aggregate" Warnings.
Process note: lambda 022's file was written in the same step as the call that sent it, not before it. The file holds the same text as the call. All the others were saved before they were sent.

## In scope
- `ui/screens/Employee_List`: added, 413 lines (E7).
- `ui/screens/Employee_Detail`: added, 288 lines (E8).

## Out of scope
- `ui/themes/EmployeeCatalog`: changed, 1 line added and 1 removed. **No lambda in this chain touched a theme.** Sizing by counts only: the theme snapshot is one 2753-character block of 38 lines before and after, and exactly two short segments differ: one value of 4 characters became 6, another of 6 became 4 (at offsets 394 and 443). Inference, not read: two values swapped, which fits something the platform or Service Studio rewrote on merge or save, for example a generated key, ordering or timestamp, and not content I wrote. Likely cause: a side effect of the merge or of the new references (inference). I did not read the hunk. To say what the two values are I need to read that one hunk of `Reports/modeldiff/task6.patch`, which needs the user's yes.

### Decision on the theme change
Out of scope, but no effect. The user read the hunk of `Reports/modeldiff/task6.patch` and reported: it is the order of two theme properties, PrimaryColor and SecondaryColor, which both hold #1f4788. Their order changed on the merge. No value changed (property order only, values identical). Decided by the user. I did not read the hunk myself, so this is the user's reading. It matches my size-only finding: same length, two short segments swapped.

## Plan vs diff
- In the plan, not in the diff: None.
- In the diff, not in the plan: the theme change above.
- Not in the diff: the dependency (E9, M4) and Remove Unused Dependencies (M6). M4 was made before the before-snapshot, so it is in the baseline. M6 has not been run.

## Not in the diff: M6, Remove Unused Dependencies
M6 ran after the after-snapshot, so the diff does not cover it. Its dialog said 436 dependencies were removed, the visible part being OutSystemsMaps elements. Read back in the model afterwards (read tools only, no edit session): `getValidationMessages` empty; `getRoleNames` lists Staff with `IsReferenced: true`; `getDataModel` still references `EmployeeCatalog_CS/Employee` and the System entities, and the referenced static entities from OutSystemsUI, OutSystemsCharts and OutSystemsMaps it lists went from 48 (35, 7 and 6) to 6 (OutSystemsUI: BreakColumns, Color, GutterSize, SideMenuBehavior, Space; OutSystemsCharts: HighchartModules); `getScreenNames` lists Employee_List, Employee_Detail, InvalidPermissions and Login. This is a read-back, not a snapshot comparison: the module has not been re-snapshotted.

## Validation
0 new, 0 resolved. Errors after: 0. Live `getValidationMessages` after the session ended: empty.

## Decision
Task 6 approved by the user, including M5 and M6 (M6 read-back: nothing needed was lost). Its build, merge and read-backs approved by the user, with the theme change accepted as out of scope but no effect. M5 and M6 follow (logged separately). No publish in this task.
