# Model diff notes: Add Department, task 6 (redo after I-2)
Scope file: `Reports/modeldiff/scope-dept-task6.txt` (`ui/screens/Employee_List`). Snapshots `dept-task6-before` (2026-12-11 17:40 UTC) and `dept-task6-after` (17:48 UTC), each 29 files, 0 read errors, about 106 s. Both ran in the background with the 30-minute watchdog. The first run's files are in `Reports/lost-run-2026-12-11/`.

## Scope check
- Diff report: 2 elements changed, 0 added, 0 removed, 0 new validation messages, errors after: 0.
- `ui/screens/Employee_List`: changed, 189 lines added, 33 removed. In scope.
- `ui/themes/EmployeeCatalog`: changed, 1 line added, 1 removed. Out of scope in the file's terms, and the known theme reorder: the patch's changed lines are one line each way, both about SecondaryColor, and the added and removed text is identical, so the line only moved. Values are unchanged. Accepted before, not a finding. I did not print the patch.
- No other element changed. Employee_Detail, the other screens, the actions, the roles and the theme settings are untouched.

## Plan against the diff
| Row | In the lambdas | Seen in the diff |
|---|---|---|
| E7 | 050: variable SelectedDepartmentId | inside Employee_List |
| E8 | 050: aggregate GetDepartments, sorted by Department.Order | inside Employee_List |
| E9 | 050: left join and longer filter on GetEmployees | inside Employee_List |
| E10 | 052, 055: OnDepartmentChange and its layout | inside Employee_List |
| E11 | 053: Label and Dropdown_Department | inside Employee_List |
| E12 | 054: fifth column | inside Employee_List |

Nothing out of scope, nothing missing. The line counts (189 added, 33 removed) are for the screen's whole text, which the snapshot writes out again. I did not read the patch, so I can't say which old lines the 33 removals are. The read-back after the merge (`Reports/check-dept-task6.md`) shows the old parts of the screen unchanged: the Staff gate, SearchText, OnSearchChange, the four old columns and the link to Employee_Detail.
