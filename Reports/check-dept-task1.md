# Read-back checks: task 1 (E1, E2), 2026-12-10
Read with no edit session open (after `endOmlEditSession`, `discardedChanges: false`), except where marked.
| Check | Result |
|---|---|
| Department is a static entity of EmployeeCatalog_CS | Yes (`getDataModel`, `IStaticEntity`) |
| Department Public = Yes | **Yes.** `getDataModel` showed `department.Public = true` in the working copy, and `runQuery Root { Entities { Name Public } }` on the live module after the merge shows Department `Public: true` and Employee `Public: true` |
| Department attributes | Id (Integer, identifier), Label (Text 50, mandatory), Order (Integer, mandatory), Is_Active (Boolean, mandatory) |
| Department records, in order | Engineering (Id 1, Order 1), Finance (2, 2), HumanResources (3, 3, label "Human Resources"), Sales (4, 4). All Is_Active True. Read from the working copy before the merge |
| Employee.DepartmentId | Present, type Department Identifier, IsMandatory false (`runQuery`, working copy). Delete rule Protect was set in lambda 028 and is not shown by that query |
| Other Employee attributes | Unchanged: Id, FirstName, LastName, Email (mandatory), JobTitle, IsActive |
| Validation | Empty before and after the merge |
Gate for task 3 (Department Public = Yes): passed here, and checked again in step 3.1 before publish 1.
