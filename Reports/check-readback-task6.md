# Read-back, task 6: Employee_List and Employee_Detail (6.12)
Read on the live EmployeeCatalog after the merge, with no edit session open. Sources: `getScreen` (working copy, before the merge), `getScreenNames` and `getValidationMessages` (live), and the counts in `Reports/build/task6_readback.py` over the task 6 after-snapshot. Counts and names only. These are read-backs, not Browser checks: nothing here proves a screen renders or that the data shows. Task 7 does that.

| Check | Expected | Found | Result |
|---|---|---|---|
| Screens in MainFlow | Employee_List, Employee_Detail | both, in MainFlow. Login and InvalidPermissions unchanged in Common | Pass |
| Role gate, both screens | Staff only, Registered removed | `Roles.Add(staff)` only, Registered not kept, on both | Pass |
| Employee_List aggregate | GetEmployees over Employee, filter as designed | name kept as GetEmployees, source Employee, filter `Employee.IsActive and (SearchText = "" or ToUpper(FirstName) like ... or ToUpper(LastName) like ...)` | Pass (AC-01, AC-02, AC-03, AC-05 depend on it) |
| MaxRecords of GetEmployees | enough for 17 active rows | the server's default 50, 17 active rows fit | Pass, noted |
| Search Input | bound to SearchText, local variable SearchText | both present | Pass |
| Table on Employee_List | four columns FirstName, LastName, JobTitle, Email | 4 header cells (First name, Last name, Job title, Email), 4 row cells bound to FirstName, LastName, JobTitle, Email, source `GetEmployees.List` | Pass (AC-01) |
| Link on the FirstName cell | to Employee_Detail with EmployeeId = row's Employee.Id | destination Employee_Detail, argument `GetEmployees.List.Current.Employee.Id` | Pass (AC-04) |
| Employee_Detail input | EmployeeId, Employee Identifier | present, type from `IdentifierType` | Pass |
| Employee_Detail aggregate | GetEmployeeById, MaxRecords 1, filter `Employee.Id = EmployeeId` | as designed | Pass |
| Employee_Detail fields | FirstName, LastName, Email, JobTitle, IsActive | all five bound to `GetEmployeeById.List.Current.Employee.*` | Pass (AC-04) |
| Validation messages on the live module | none | none | Pass |

Not proven here, and left to the Browser checks: that the aggregate re-runs when the user types and presses Tab (design.md "Search refresh" risk), the case-insensitive result for "alice", and the empty result for "Zzyzx".
