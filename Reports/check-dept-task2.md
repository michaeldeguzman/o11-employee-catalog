# Read-back checks: task 2 (E3, E4), 2026-12-10
Read on the live module after the merge and `endOmlEditSession` (`discardedChanges: false`), unless marked.
| Check | Result |
|---|---|
| Rename | `runQuery` in the working copy listed the server actions Employee_LoadSampleData and Employee_CreateOrUpdate. Live: `getReferrers` for `Employee_CreateIfMissing` answers "No serverAction named ... exists" |
| Calls follow the rename | `getReferrers` for `Employee_CreateOrUpdate` on the live module lists 20 referrers, the Load_<First><Last> nodes of Employee_LoadSampleData. Same 20 as before the rename |
| Employee_CreateOrUpdate, inputs | FirstName, LastName, Email, JobTitle, IsActive and the new DepartmentId (Department Identifier, mandatory). Not Public. Read from the working copy before the merge |
| Create path | The Assign node has NewEmployee.DepartmentId = DepartmentId as its sixth assignment, then CreateEmployee, then End. Read from the working copy |
| Exists path | "Missing?" False goes to If "Department differs?" (`FindEmployeeByEmail.List.Current.Employee.DepartmentId <> DepartmentId`). True: Assign (`ExistingEmployee = FindEmployeeByEmail.List.Current.Employee`, `ExistingEmployee.DepartmentId = DepartmentId`), then UpdateEmployee (Source ExistingEmployee), then End. False: End. Read from the working copy |
| Layout | Lambda 036 ran its completion gate (no shared cell, no upward forward edge) without an exception |
| Employee_LoadSampleData | 20 calls, each with a DepartmentId argument. `Reports/build/dept_check_load.py` on the after-snapshot: 20 of 20 match the tables (names, emails, IsActive, department), 3 with IsActive false (Maya Petrov, Hugo Brandt, Quinn Abara), Alice Anderson true. Departments Engineering 8, Finance 4, Human Resources 3, Sales 5 |
| Timer | `getTimers`: Timer_LoadSampleData, action Employee_LoadSampleData, schedule WhenPublished, timeout 20 minutes. Unchanged |
| Validation | Empty before and after the merge |
Probes: `Lambdas/029` answered `create=CreateEmployee;update=UpdateEmployee;createOrUpdate=CreateOrUpdateEmployee;updateParams=Source` and listed DepartmentId on Employee. `Lambdas/032` showed that `Entities.Department.Engineering` is accepted as an argument (the Load_AliceAnderson error cleared in the validation of the same call).
