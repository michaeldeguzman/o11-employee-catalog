# Read-back, I-1: refresh of Employee_List on search (fix for D-1)
Read on the live EmployeeCatalog after the merge, with no edit session open. Sources: `getScreen` (working copy, before the merge), `getValidationMessages` (live), and the counts in `Reports/build/i1_readback.py` over the `i1-before` and `i1-after` snapshots. Counts and names only. This is a read-back, not a Browser check: nothing here proves that the table now refreshes. The re-run of AC-02 and AC-05 does, after the publish.

| Check | Expected | Found | Result |
|---|---|---|---|
| Screen action on Employee_List | OnSearchChange, new | `OnSearchChange` created, none before | Pass |
| Its flow | Start, Refresh Data, End | 1 Start, 1 Refresh Data, 1 End | Pass |
| Refresh Data target | GetEmployees | `DataSource = getEmployees` | Pass |
| Search Input OnChange | goes to OnSearchChange | `Destination = onSearchChange` (it was null before) | Pass |
| Aggregate GetEmployees | name and filter unchanged | name kept, filter text identical to before | Pass |
| Roles of Employee_List | unchanged | same roles added as before | Pass |
| Table, headers, row cells, link | unchanged | same counts | Pass |
| Employee_Detail | unchanged | identical in both snapshots | Pass |
| Layout pass | no shared cells, no upward edge | LAYOUT-CHECK did not fail | Pass |
| Validation messages, live | none | none | Pass |
