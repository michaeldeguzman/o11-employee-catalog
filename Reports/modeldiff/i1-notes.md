# Model diff notes: I-1, refresh of Employee_List on search (fix for D-1)
States only what the diff report shows. Anything else is marked "inference". The lambdas' intent comes from the spec and from Lambdas/, not from the module.
- Spec: `.kiro/specs/employee-catalog/`, a fix chain after task 7.4. Defect D-1, fix I-1, both in `Reports/interventions.md`.
- Lambdas in this chain: `Lambdas/024-i1-screen-action-onsearchchange.cs` (write), `Lambdas/025-i1-probe-readback.cs` (a read-only probe that did not compile: `IObject` has no `Name`, nothing ran, nothing changed; the read-back was done with `getScreen` instead), `Lambdas/026-i1-layout.cs` (layout pass).
- Merge: `merged: true`, "All of the agent's changes were merged.", between the before-snapshot (08:11:03Z) and the after-snapshot (08:16:01Z). Whether it was accepted in full is the user's call in Compare and Merge, and is not recorded here.
- Report: `Reports/modeldiff/i1-diff.md`
- Snapshot script: o11snap.py 0.1.3, both manifests 0 errors. Referenced elements skipped: 25 before and 25 after, down from 312 in task 6 because M6 removed unused dependencies.

## Scope check (before the merge)
Matches the fix: the scope is `ui/screens/Employee_List` only. The existing element that changes is the screen, and `getReferrers` for it found only the module itself. One new screen action, with a Refresh Data node on `GetEmployees`, and the OnChange of the search Input pointing to it. Nothing else added, nothing missing. Validation before the merge: none.

## In scope
- `ui/screens/Employee_List`: changed, 18 lines added and 1 removed. The 18 added lines fit the new screen action with its three nodes and the OnChange wiring. The 1 removed line is the Input's `Destination = null` (inference from the read-back, which showed it null before and set after).

## Out of scope
- `ui/themes/EmployeeCatalog`: changed, 1 line added and 1 removed. No lambda in this chain touched a theme. Sizing by counts only: 2753 characters and 38 lines before and after, and one 51-character block moved from offset 285 to offset 315 (an insert and a delete of the same length). Inference, not read: a reorder, the same kind of change as in task 6, where the user read the hunk and found two theme properties (PrimaryColor and SecondaryColor, both #1f4788) in a different order with no value changed. The user's earlier decision covers that case. For this one I did not read the hunk and have not asked. The user decides whether to accept it on the same basis or to have the hunk read.

### Decision on the theme change
Out of scope, no effect. The user read the hunk of `Reports/modeldiff/i1.patch` and reported: the theme properties CreatedWithoutCustomCSS and SecondaryColor swapped places, values unchanged. Same kind as task 6: theme property order changes on merge. Decided by the user. I did not read the hunk myself. The pair of properties differs from task 6 (there it was PrimaryColor and SecondaryColor), which fits a platform reorder and not a change by any lambda. It appears on every EmployeeCatalog merge so far: the task 6 merge and the I-1 merge. EmployeeCatalog_CS has no such change (its tasks 2 and 3 diffs had none). Expect it on later merges too.

## Plan vs diff
- In the plan, not in the diff: None.
- In the diff, not in the plan: the theme reorder above.

## Validation
0 new, 0 resolved. Errors after: 0. Live `getValidationMessages` after the session ended: empty.

## Decision
Theme reorder accepted by the user as out of scope, no effect. Publish of EmployeeCatalog approved by the user (see interventions.md). The fix is proven only by the Browser re-run.
