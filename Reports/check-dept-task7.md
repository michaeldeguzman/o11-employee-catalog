# Check: Employee_Detail with the department field (Add Department spec, task 7, redo)
Read-back with `getScreen` on the live module after the merge and `endOmlEditSession` (`discardedChanges: false`), 2026-12-11 about 17:59 UTC. The text is identical to the read inside the session after lambda 058. EmployeeCatalog is unsaved and not published.

| Check | Result |
|---|---|
| Staff-only role gate | `Roles.Add(Staff)`, `AnonymousAccess = false`. Unchanged |
| Input | `EmployeeId`, Employee Identifier, mandatory. Unchanged |
| GetEmployeeById sources and join (E13) | Sources Employee and Department. Join type **Left** (with or without), condition `Employee.DepartmentId = Department.Id` |
| GetEmployeeById filter and size | Filter `Employee.Id = EmployeeId`, max records 1, fetch at start. Unchanged |
| Fields (E14) | Six containers, each a text and an expression, in this order: First name, Last name, Email, Job title, **Department**, Is active |
| Department field | Text `Department: `, expression `GetEmployeeById.List.Current.Department.Label`. Same container type and defaults as the other five |
| The five old fields | Text and expression unchanged |
| Validation | `getValidationMessages` empty, before and after the merge |
| Names | `GetEmployeeById` not renamed |

Result: **7.11 passed.**
Lambdas: 056 (probe), 057, 058. No fix lambda. No layout pass: no screen action was added.
