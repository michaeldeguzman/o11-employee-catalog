# Baseline: EmployeeCatalogO11
Rewritten on 2026-12-12 at the end of the Add Department spec (task 9.1, `.kiro/specs/employee-catalog-department/`), from read tools only, with no edit session open: `listOpenModules`, `getDataModel`, `getActionNames`, `getScreenNames`, `getRoleNames`, `getTimers`, `getValidationMessages` and `runQuery` for the references. Names and counts, never model code. Updated by the last task of each spec. The first spec is `.kiro/specs/employee-catalog/`. The Add Department change spec is `.kiro/specs/employee-catalog-department/`.

Both modules are published (EmployeeCatalog_CS four times, EmployeeCatalog four times, the last on 2026-12-12 as U-2) and open in Service Studio, neither with unsaved changes. Environment: <env>, personal development.

## EmployeeCatalog_CS
- Module type: Service (Core layer)
- References loaded: (System) only
- Site properties listed by `runQuery`: TenantId, TenantName (values never read). The first baseline said 0.
- Validation now: none (no errors, no warnings)
### Data
| Entity | Attributes | Notes |
|---|---|---|
| Employee | Id (Long Integer, auto number, identifier), FirstName (Text 50), LastName (Text 50), Email (Email, mandatory), JobTitle (Text 100), IsActive (Boolean), DepartmentId (Department Identifier, not mandatory, delete rule Protect, label "Department") | Public, Expose Read-Only. Unique index UQ_Employee_Email on Email. 20 rows after the load, 17 active and 3 inactive, each with a department |
| Department | Id (Integer, identifier), Label (Text 50), Order (Integer), Is_Active (Boolean). Static entity | Public, Expose Read-Only. Four records with Id and Order 1 to 4: Engineering, Finance, HumanResources (label "Human Resources"), Sales. Departments of the 20 employees: Engineering 8, Finance 4, Human Resources 3, Sales 5 (active only: 7, 2, 3, 5) |
- Entities: 2 (Employee, and the static entity Department). Structures: 0. ### Logic
- Server actions of its own (2): Employee_CreateOrUpdate (renamed from Employee_CreateIfMissing; inputs FirstName, LastName, Email, JobTitle, IsActive, DepartmentId; looks up by Email, creates the record if missing, and otherwise sets DepartmentId on the existing record when it differs), Employee_LoadSampleData (20 calls of it, in table order, each with a DepartmentId argument, then End). Not Public. Referenced System actions: 15. Client actions: 0. Service actions: 0.
- Timers (1): Timer_LoadSampleData, runs Employee_LoadSampleData, schedule "When Published", timeout 20 minutes. It has run after publish 1 and after publish 3 of the first spec, and after publish 1 of the Add Department spec, which set the department on the 20 existing rows and created no duplicates (M-10).
- Integrations: none
### UI
- Screens (0), blocks (0), themes (0)
### Security
- Roles of its own (1): Staff, Public. System roles: Anonymous, Registered.
### Patterns to follow
- Module suffix `_CS` (core services), as in o11-architecture.
- Entities exposed read-only. Writes go through server actions in this module. The only writer today is the sample-data load.
- Names: `<Entity>_<Verb>` for server actions (Employee_CreateIfMissing), `Timer_<Name>` for Timers, `UQ_<Entity>_<Attribute>` for unique indexes.
- Sample data is made up, loaded by a Timer on "When Published", and written idempotently (create only if no record has that Email), so a repeat publish adds nothing. Proven by publish 3.
- A Public element is not usable by other modules until the producer is published. Publish EmployeeCatalog_CS before adding the dependency.
- Republishing this module with no change makes its consumers report "Outdated Consumer" (P-4). Expected. EmployeeCatalog is left as it is until the next change to this module.

## EmployeeCatalog
- Module type: Reactive Web (End-user layer)
- References, from `runQuery` on 2026-12-12: EmployeeCatalog_CS (entities Employee with DepartmentId, and Department with Id, Label, Order and Is_Active; role Staff), (System) (9 entities), Users (no entities), OutSystemsUI (5 entities: BreakColumns, Color, GutterSize, SideMenuBehavior, Space). OutSystemsCharts and OutSystemsMaps are no longer listed (unused, dropped by M-6 and by the reference refresh). M-6 (Remove Unused Dependencies) removed 436 unused elements. Referenced elements skipped in the last snapshot: 25.
- Validation now: none
### Data
- Entities of its own: 0. It reads Employee from EmployeeCatalog_CS.
### Logic
- Server actions of its own (2): DoLogin, DoLogout, from the template. Referenced server actions: 5. Client actions of its own: 0, referenced: 12.
- Screen actions of the MainFlow screens (2), both on Employee_List: OnSearchChange and OnDepartmentChange, each Start, Refresh Data on GetEmployees, End. (Login has its own template actions: ForgotPassword, Login, OnInitialize.)
- Timers, integrations: none
### UI
- Screens (4): Employee_List and Employee_Detail in MainFlow, Login and InvalidPermissions in Common. Own blocks (9): ApplicationTitle, LayoutBase, LayoutBaseSection, LayoutBlank, LayoutSideMenu, LayoutTopMenu, Menu, MenuIcon, UserInfo. Theme: EmployeeCatalog (1).
- Employee_List: local variables SearchText and SelectedDepartmentId (Department Identifier, no default); aggregates GetEmployees (Employee left-joined to Department with or without, active employees whose first or last name contains the search text, ignoring case, and that match SelectedDepartmentId unless it is the null identifier; MaxRecords 50) and GetDepartments (Department sorted by Order, fetch at start); a search Input bound to SearchText with OnChange to OnSearchChange; a label and Dropdown_Department (Variable SelectedDepartmentId, List GetDepartments.List, Values Department.Id, Labels Department.Label, EmptyValue "All departments", Text Only, OnChange OnDepartmentChange); a table of First name, Last name, Job title, Email, Department with a link on the first name to Employee_Detail.
- Employee_Detail: input EmployeeId (Employee Identifier), aggregate GetEmployeeById (Employee left-joined to Department with or without, MaxRecords 1), six fields: First name, Last name, Email, Job title, Department, Is active.
### Security
- Roles: Staff (referenced from EmployeeCatalog_CS). Employee_List and Employee_Detail are open to Staff only, with Registered removed. Login and InvalidPermissions also list Staff, which Service Studio added when the dependency was applied.
### Patterns to follow
- End-user module: no suffix, no reusable services. Reads data from EmployeeCatalog_CS.
- Lists are a TableRecords bound to a screen aggregate, with a link to a detail screen that passes the record's Identifier.
- Search: a local variable in the aggregate filter, plus an OnChange screen action that refreshes the aggregate. Without the action the table does not refresh (D-1, fixed by I-1). The refresh happens when the input loses focus, so a Browser check presses Tab after typing.
- Screens are gated with a role removed from Registered and a referenced role added, in that order.
- A new screen already has the LayoutTopMenu layout and Menu block. Keep them, and fill the MainContent and Title placeholders.
- Every merge into this module reorders two theme properties (task 6 and I-1 diffs). Out of scope, no effect, accepted by the user. Do not treat it as a defect in later diffs.
- Remove Unused Dependencies applies at once with no preview, so ask before running it.
- Refresh pattern for a producer change: publish the producer, run `omlRefreshReferences` on the consumer (outside an edit session), then Manage Dependencies for a new Public element (the refresh brings in only an identifier-only reference, here Department with Id). Both steps leave the consumer unsaved, so publish it soon: unsaved work was lost once (I-2).
- A joined static entity in a screen aggregate: create the source, then a Left join on `Employee.DepartmentId = Department.Id`, so an employee with no department still shows. The joined record's label is read as `GetX.List.Current.Department.Label`.
- A Dropdown over a static entity: List `GetDepartments.List`, Values and Labels by entity name (`Department.Id`, `Department.Label`), EmptyValue as the first option, and an OnChange screen action that refreshes the aggregate. Choosing the empty option leaves the variable at the null identifier, so a filter `Var = NullIdentifier() or Attr = Var` applies no restriction (proven in the browser).

## Not covered by this baseline
- Site property values (never read).
- The Staff test user and any account, which live in the Users app.
- AC-01 as the Staff test user: closed by hand by the user on 2026-12-12 (refused without the Staff role, let in with it). Not run or read back by me. See `Reports/final-report.md` and `Reports/final-report-department.md`.
