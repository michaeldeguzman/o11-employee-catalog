# Read-back checks: task 7 (E13, E14), 2026-12-10
| Check | Result |
|---|---|
| Names kept | Probe `Lambdas/048`: the only screen aggregate is `GetEmployeeById`. No rename |
| GetEmployeeById sources, join, filter | Sources Employee and Department. One join, type **Left**, condition `Employee.DepartmentId = Department.Id`. One filter: `Employee.Id = EmployeeId` (MaxRecords 1 kept, by the script) |
| Fields, in order | First name: (FirstName), Last name: (LastName), Email: (Email), Job title: (JobTitle), **Department: (`GetEmployeeById.List.Current.Department.Label`)**, Is active: (IsActive). Six fields: the five old ones and Department, each as a container with a text and an expression |
| Input and role gate | Input EmployeeId. Role: Staff only |
| Post-merge content | `Reports/build/dept_check_detail.py` on `dept-task7-after`: 8 of 8 pass |
| Validation | Empty before and after the merge |
