# Model diff notes: Add Department, task 7 (redo after I-2)
Scope file: `Reports/modeldiff/scope-dept-task7.txt` (`ui/screens/Employee_Detail`). Snapshots `dept-task7-before` (2026-12-11 17:52 UTC, with task 6 already merged) and `dept-task7-after` (17:56 UTC), each 29 files, 0 read errors, about 2 minutes. The first run's files are in `Reports/lost-run-2026-12-11/`.

## Scope check
- Diff report: 2 elements changed, 0 added, 0 removed, 0 new validation messages, errors after: 0.
- `ui/screens/Employee_Detail`: changed, 50 lines added, 2 removed. In scope.
- `ui/themes/EmployeeCatalog`: changed, 2 lines added, 2 removed. Out of scope in the file's terms, and the known theme reorder: the lines added and the lines removed are the same set, so lines only moved and no text changed. One of the four lines is SecondaryColor. I did not print the patch. Accepted before, not a finding.
- No other element changed. Employee_List is not in the diff, so task 6's merge was already in the before-snapshot and nothing touched it.

## Plan against the diff
| Row | In the lambdas | Seen in the diff |
|---|---|---|
| E13 | 057: left join of GetEmployeeById to Department | inside Employee_Detail |
| E14 | 058: label "Department: " and the expression, after Job title | inside Employee_Detail |

Nothing out of scope, nothing missing. I did not read the patch, so I can't say which two old lines the 2 removals are. The read-back after the merge (`Reports/check-dept-task7.md`) shows the old parts of the screen unchanged: the five old fields in their order, the filter, max records 1, the EmployeeId input and the Staff gate.
