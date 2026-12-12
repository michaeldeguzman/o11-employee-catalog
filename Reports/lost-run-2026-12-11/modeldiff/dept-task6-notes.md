# Model diff notes: task 6, Employee_List department column and filter (E7 to E12)
States only what the diff report shows. Anything else is marked "inference". The lambdas' intent comes from the spec and from Lambdas/, not from the module.
- Spec: `.kiro/specs/employee-catalog-department/`, task 6
- Lambdas in this chain: `Lambdas/037-d6-probe-widgets.cs` to `Lambdas/045-d6-probe-readback-ui-fix.cs`. Probes (saved nothing): 037, 039, 044 (compile error in my lambda, `Name` is not on IMobileWidget or on a destination, fixed by 045), 045. Writes: 038, 040, 041, 042, 043. No fix lambdas for the module.
- Merge: `merged: true`, "All of the agent's changes were merged.", between the before-snapshot (15:21:22Z) and the after-snapshot (15:28:53Z). Whether it was accepted in full is the user's call in Compare and Merge, and is not recorded here.
- Report: `Reports/modeldiff/dept-task6-diff.md`
- Snapshot script: o11snap.py 0.1.3, run in the background with a per-call limit of 120 s. Before: 105 s. After: 106 s. Both manifests: 29 files, 0 read errors. Referenced elements skipped: 25 before and 25 after. The 30-minute limit and the skip rule were not needed.
- First edit session on EmployeeCatalog in this spec, started after M-11 (Manage Dependencies) was confirmed.
## Scope check (before the merge)
Matches the element plan: E7 and E8 (038), E9 (038), E10 (040), E11 (041), E12 (042), layout (043). No extra element and no planned row missing. Not in the plan, added: the read-back probe 039 and the re-run probe 045, which saved nothing. Validation: one Warning "Unused Aggregate GetDepartments" after 038 and one "Unused Action OnDepartmentChange" after 040, both cleared by 041. Empty before the merge.
## In scope
- `ui/screens/Employee_List`: changed, 189 lines added and 33 removed. E7 to E12. Counted from the patch without printing it: no added line mentions Employee_Detail. Inference for the 33 removed lines: 16 mention `textWidget` and 4 mention `headerCell`, which are the variable names that the snapshot text gives to widgets, and they shift when widgets are added before them. 17 removed lines match none of the words I counted and are not explained here.
## Out of scope
- `ui/themes/EmployeeCatalog`: changed, 2 lines added and 2 removed. **No lambda in this chain touched a theme.** Counted from the patch: all 4 changed lines mention PrimaryColor or SecondaryColor, and the removed and added lines have the same two lengths swapped (52 and 51 characters). Inference: this is the known reordering of the two theme properties that every merge into EmployeeCatalog causes (task 6 and I-1 of the main build). The main build's notes recorded 1 line added and 1 removed, and this run shows 2 and 2. I did not read the hunk. Not a finding: known and accepted, no effect.
## Plan vs diff
- In the plan, not in the diff: none.
- In the diff, not in the plan: the theme change above.
## Content check (script, pass or fail per assertion, no model code)
`Reports/build/dept_check_list.py` reads the after-snapshot of Employee_List and checks E7 to E12 and the unchanged parts: 21 of 21 pass. The same script on the before-snapshot passes 5 of 21, the unchanged ones. One assertion is loose: "GetDepartments sorted by Department.Order" also passes if the text `Department.Order` appears anywhere. The throw-probe `Lambdas/039` showed `gdSorts=1` for GetDepartments, which covers it.
## Validation
0 new, 0 resolved, 0 Errors after.
## Decision
The only out-of-scope change is the known theme reordering. Decision: carry on, as in the main build (no fix, no reset).
