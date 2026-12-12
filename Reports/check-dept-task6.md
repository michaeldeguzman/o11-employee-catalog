# Check: Employee_List with the department column and filter (Add Department spec, task 6, redo)
Read-back with `getScreen` on the live module after the merge and `endOmlEditSession` (`discardedChanges: false`), 2026-12-11 about 17:52 UTC. The text is identical to the read inside the session after lambda 055. EmployeeCatalog is unsaved and not published.

| Check | Result |
|---|---|
| Staff-only role gate | `Roles.Add(Staff)`, `AnonymousAccess = false`. Unchanged |
| Variable | `SelectedDepartmentId`, type Department Identifier, no default. `SearchText` unchanged |
| GetDepartments (E8) | Source Department, sort `Department.Order`, fetch at start |
| GetEmployees join (E9) | Sources Employee and Department. Join type **Left** (with or without), condition `Employee.DepartmentId = Department.Id` |
| GetEmployees filter (E9) | `Employee.IsActive and (SearchText = "" or ToUpper(Employee.FirstName) like ... or ToUpper(Employee.LastName) like ...) and (SelectedDepartmentId = NullIdentifier() or Employee.DepartmentId = SelectedDepartmentId)`, one filter |
| OnDepartmentChange (E10) | Start, Refresh Data on GetEmployees, End. Laid out with the 026 grid (no shared cell, no upward edge, checked by lambda 055) |
| OnSearchChange | Start, Refresh Data on GetEmployees, End. Unchanged, still the OnChange of Input_SearchText |
| MainContent order | Label, Input_SearchText, Label "Department", Dropdown_Department, Table |
| Dropdown_Department (E11) | Variable `SelectedDepartmentId`, List `GetDepartments.List`, Values `Department.Id`, Labels `Department.Label`, EmptyValue `"All departments"`, DropdownMode Text (Text Only), OnChange `OnDepartmentChange`. The label's target widget is the dropdown |
| Table (E12) | Five header cells (First name, Last name, Job title, Email, Department), five row cells, each header cell with source `GetEmployees.List`. The fifth cell shows `GetEmployees.List.Current.Department.Label`. The first cell still links to Employee_Detail with `EmployeeId` |
| Validation | `getValidationMessages` empty. The two Warnings seen mid-chain (unused GetDepartments, unused OnDepartmentChange) cleared once the dropdown used them |
| Names | No name was suffixed: GetDepartments, SelectedDepartmentId, OnDepartmentChange, Dropdown_Department |

Result: **6.12 passed.** Open since the design: that the Dropdown leaves the variable at the null identifier for the empty option. The Browser check of AC-08 (All departments, 17 rows) proves it.
Lambdas: 049 (probe), 050, 051 (probe), 052, 053, 054, 055 (layout). No fix lambda was needed. The read-back used `getScreen` instead of a separate probe (the old 044 did not compile and 045 fixed it), so there is no 056.
