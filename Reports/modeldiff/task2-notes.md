# Model diff notes: task 2, Employee entity, unique index, Staff role
States only what the diff report shows. Anything else is marked "inference". The lambdas' intent comes from the spec and from Lambdas/, not from the module.
- Spec: `.kiro/specs/employee-catalog/`, task 2
- Lambdas in this chain: `Lambdas/003-t2-entity-employee.cs` to `Lambdas/006-t2-probe-index.cs` (006 is a read-only probe and saved nothing)
- Merge: `merged: true`, "All of the agent's changes were merged.", between the before-snapshot (04:53:07Z) and the after-snapshot (04:56:28Z). Whether it was accepted in full is the user's call in Compare and Merge, and is not recorded here.
- Report: `Reports/modeldiff/task2-diff.md`

## Scope check (before the merge)
Matches the element plan. Lambdas 003, 004 and 005 are E1, E2 and E3. Nothing extra, nothing missing. `getValidationMessages` returned no messages before the merge.

## In scope
- `data/DataModel`: changed, 84 lines added, 0 removed. The count fits the Employee entity block with its six attributes (E1). It cannot show the index (E2): `getDataModel` does not print indexes (inference from the read-back, which showed the entity without the index while a probe found it).

## Out of scope
None.

## Plan vs diff
- In the plan, not in the diff: E3 (`security/roles/Staff`) and E2 (the index, inside `data/DataModel`).
  - E3: the snapshot has no `security/` folder in either snapshot. Cause (inference from reading the script, not run against a fix): `o11snap.py` expects a list from `getRoleNames`, and the server returns `{"result": "<JSON text>"}` with the list inside a string, so the script finds no names. See P-1 in `Reports/interventions.md`. Staff does exist: after the merge, live `getRoleNames` lists it and `getRole` shows `Public = true`.
  - E2: after the merge, with no edit session open, `getSerializedObjectByNameAndType` (type `OutSystems.Model.Data.IEntityIndex`) shows UQ_Employee_Email, Unique True, on Email.
- In the diff, not in the plan: None.

## Proven by read-back
E2 (the unique index) and E3 (the Staff role, Public) were proven by live read-back after the merge, because the snapshots taken with o11snap.py 0.1.0 had no role files and `getDataModel` doesn't print indexes. The reads: `getRoleNames` and `getRole` for Staff (Public true), and `getSerializedObjectByNameAndType` for UQ_Employee_Email (Unique True, on Email). The user approved task 2 on that basis.

## Validation
0 new, 0 resolved. Errors after: 0. Live `getValidationMessages` after the session ended: empty.

## Decision
Approved by the user. No publish in task 2.
