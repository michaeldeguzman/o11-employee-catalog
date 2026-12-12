# Read-back checks: task 6 (E7 to E12), 2026-12-10
| Check | Result |
|---|---|
| Names kept (the skill's auto-rename trap) | Probe `Lambdas/039`: screen aggregates are `GetEmployees` and `GetDepartments`, local variables `SearchText` and `SelectedDepartmentId` (Department Identifier). No rename |
| GetEmployees sources and join | Sources Employee and Department. One join, type **Left** ("with or without"), condition `Employee.DepartmentId = Department.Id` |
| GetEmployees filter | One filter: `Employee.IsActive and (SearchText = "" or ToUpper(Employee.FirstName) like "%" + ToUpper(SearchText) + "%" or ToUpper(Employee.LastName) like "%" + ToUpper(SearchText) + "%") and (SelectedDepartmentId = NullIdentifier() or Employee.DepartmentId = SelectedDepartmentId)` |
| GetDepartments | Source Department, one sort (Department.Order) |
| OnDepartmentChange | Start, Refresh Data on GetEmployees, End. Layout gate (lambda 043) passed with no exception |
| MainContent order | Label, Input, Label, Dropdown, TableRecords (probe 045) |
| Dropdown_Department | Variable SelectedDepartmentId, List GetDepartments.List, Values Department.Id, Labels Department.Label, EmptyValue "All departments", mode Text (Text Only), OnChange is OnDepartmentChange (probe 045) |
| Search input | OnChange is still OnSearchChange (probe 045) |
| Table | 5 header cells and 5 row cells. Texts in order: First name, Last name, Job title, Email, Department. The new cell shows `GetEmployees.List.Current.Department.Label` (script) |
| Role gate | Staff only (probe 045). Screen actions: OnDepartmentChange, OnSearchChange |
| Post-merge content | `Reports/build/dept_check_list.py` on `dept-task6-after`: 21 of 21 pass |
| Validation | Empty before and after the merge. `Reports/check-dept-refs.md` has the references |
Not read back here: that the dropdown fills `SelectedDepartmentId` with the null identifier for "All departments". The Browser checks of task 8 prove it (All departments gives 17 rows).
