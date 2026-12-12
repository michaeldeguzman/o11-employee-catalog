# Requirements Document
## Introduction
This spec is a change to the modules EmployeeCatalog_CS and EmployeeCatalog. It adds a Department to each employee: a Department column on Employee_List, a Department field on Employee_Detail, and a department filter on Employee_List that works together with the search.
`.kiro/specs/employee-catalog/requirements.md` stays the source of truth. This spec describes only what changes. Requirement and AC numbering continues from that document (it ends at Requirement 5 and AC-06). AC-02, AC-03, AC-05 and AC-06 must still pass after this change. AC-01 and AC-04 list the columns and fields of the screens, so they change. See "Changes to existing acceptance criteria".
It ports Requirements 6 and 7 (AC-07, AC-08) and the Department terms of the ODC build EmployeeCatalogMCP, which the main spec left out on purpose (its "Out of scope").
## Baseline
Both modules exist, are published and have no validation messages. See Reports/baseline.md (rewritten 2026-12-10). EmployeeCatalog_CS has one entity, Employee, with 20 rows already loaded. EmployeeCatalog has Employee_List (aggregate GetEmployees, search input, screen action OnSearchChange) and Employee_Detail (aggregate GetEmployeeById).
## Glossary
Terms not listed here keep their meaning from the main requirements.
- **Department**: A static entity in EmployeeCatalog_CS, public, with the default static entity attributes only and no others. Its records, in this order: Engineering, Finance, Human Resources, Sales.
- **DepartmentId**: A new attribute of Employee. Type: Department Identifier, a foreign key to Department. Not mandatory.
- **Department_Assignment**: The department of each of the 20 sample employees, in the Department_Assignment table below.
- **Department_Filter**: A dropdown on Employee_List. Its first option is "All departments" (no department chosen, no restriction), followed by the four departments in Department order.
- **Employee** (changed): Gains the attribute DepartmentId. All other attributes are unchanged.
- **Employee_List** (changed): Gains a Department column and Department_Filter.
- **Employee_Detail** (changed): Gains the field Department.
- **Sample_Data_Load** (changed): Also sets the Department of each employee, as in Department_Assignment. For an employee that already exists (found by Email), it sets DepartmentId on the existing record when it differs. It still creates no second record, so a repeat publish keeps the count at 20.
## Requirements
### Requirement 6: Show the department of an employee
**User Story:** As a Staff member, I want to see which department a colleague works in, so that I know who to contact for what.
#### Acceptance Criteria
1. AC-07 (department shown): Given a Staff user is signed in and the 20 Employee records have the departments in Department_Assignment, When the user opens Employee_List and then opens Employee_Detail for an employee, Then every Active_Employee row on Employee_List shows a Department column with the department from Department_Assignment, and Employee_Detail shows the same department for that employee.
   - Check: Read-back, then Browser. Read-back, before the publish: `getDataModel` shows Department with the four records in order and DepartmentId on Employee, the read tool for the load shows the department of each of the 20 employees as in Department_Assignment, and the Employee_List table and Employee_Detail show the Department. Browser, after the publish: open Employee_List. Alice Anderson's row shows Engineering, Elena Novak's Finance, Grace Lindholm's Human Resources and Irene Takeda's Sales. Open Alice Anderson: Employee_Detail shows Department Engineering. The data view of Employee in Service Studio shows the department of Maya Petrov, Hugo Brandt and Quinn Abara, who are not on the list (checked by me by hand, as in the main spec).
### Requirement 7: Filter the employee list by department
**User Story:** As a Staff member, I want to filter the list by department, so that I can see the people of one department.
#### Acceptance Criteria
1. AC-08 (department filter): Given a Staff user is on Employee_List, When the user chooses a department in Department_Filter, Then the table shows only Active_Employee rows of that department; and when the user also enters a search text, the table shows only the Active_Employee rows of that department that match the search text by FirstName or LastName.
   - Matching rule: the search keeps the rule of AC-02 (contains, ignoring case).
   - With "All departments" chosen (the first option, and the value when the screen opens), Department_Filter applies no department restriction, so the table is as in AC-01.
   - An Employee with no Department is shown when no department is chosen and is not shown when a department is chosen.
   - Check: Read-back, then Browser. Read-back: the GetEmployees aggregate filter has the department condition next to the search condition, and the dropdown's change refreshes the table. Browser, after the publish and after loading settles each time: choose Engineering, 7 rows. Finance, 2 rows. Human Resources, 3 rows. Sales, 5 rows. "All departments" again, 17 rows. Choose Engineering and enter "Alice": one row, Alice Anderson. Choose Finance with "Alice" still in the search input: no rows. The employee with no department is not tested in the browser, because all 20 sample employees have one.
## Changes to existing acceptance criteria
Amended in place: the numbers stay. The last task writes the new text into the main requirements.md.
### AC-01 (list loads): changed
- Old: Given a Staff user is signed in and Active_Employee records exist, When the user opens Employee_List, Then a table shows the columns FirstName, LastName, JobTitle and Email, with one row per Active_Employee.
  - Old check: Browser. Sign in as a Staff user and open Employee_List. Wait until loading has settled. The table has the four columns and 17 rows, and one of them is Alice, Anderson, Software Engineer, alice.anderson@example.com.
- New: Given a Staff user is signed in and Active_Employee records exist, When the user opens Employee_List, Then a table shows the columns FirstName, LastName, JobTitle, Email and Department, with one row per Active_Employee.
  - New check: Browser. Sign in as a Staff user and open Employee_List. Wait until loading has settled. The table has the five columns and 17 rows, and one of them is Alice, Anderson, Software Engineer, alice.anderson@example.com, Engineering.
### AC-04 (detail screen): changed
- Old: Given a Staff user is on Employee_List, When the user opens an employee row, Then Employee_Detail shows FirstName, LastName, Email, JobTitle and IsActive of that employee.
  - Old check: Browser. On Employee_List open the row of Alice Anderson. Employee_Detail shows FirstName Alice, LastName Anderson, Email alice.anderson@example.com, JobTitle Software Engineer and IsActive true.
- New: Given a Staff user is on Employee_List, When the user opens an employee row, Then Employee_Detail shows FirstName, LastName, Email, JobTitle, IsActive and Department of that employee.
  - New check: Browser. On Employee_List open the row of Alice Anderson. Employee_Detail shows FirstName Alice, LastName Anderson, Email alice.anderson@example.com, JobTitle Software Engineer, IsActive true and Department Engineering.
### Unchanged
AC-02, AC-03, AC-05 and AC-06 keep their text. Their Browser checks run again with no department chosen. AC-06 still means 20 employees, 17 active, 3 inactive.
## Department_Assignment
All made up. Same 20 employees as the main spec's Sample data.

| FirstName LastName | Department | IsActive |
|---|---|---|
| Alice Anderson | Engineering | true |
| Bruno Castillo | Engineering | true |
| Carla Dubois | Engineering | true |
| Devon Marsh | Engineering | true |
| Elena Novak | Finance | true |
| Felix Okafor | Engineering | true |
| Grace Lindholm | Human Resources | true |
| Hugo Brandt | Finance | false |
| Irene Takeda | Sales | true |
| Jonas Ferreira | Sales | true |
| Kara Whitfield | Finance | true |
| Liam Oduya | Sales | true |
| Maya Petrov | Engineering | false |
| Nolan Reyes | Engineering | true |
| Olivia Sandoval | Human Resources | true |
| Pavel Hartmann | Engineering | true |
| Quinn Abara | Finance | false |
| Rosa Lindqvist | Human Resources | true |
| Samir Haddad | Sales | true |
| Tessa Moreau | Sales | true |

Totals, all employees: Engineering 8, Finance 4, Human Resources 3, Sales 5 (20). Active only: Engineering 7, Finance 2, Human Resources 3, Sales 5 (17).
## Out of scope
- Creating, editing or deleting departments or employees, and any screen to assign a department.
- Choosing more than one department at once.
- Any new role, screen or module. The app stays at two modules, and no _Tests module.
- Changing the existing Employee attributes, the unique index UQ_Employee_Email, the Staff role, the role gates on Employee_List and Employee_Detail, the theme, the layout blocks, the Login and InvalidPermissions screens, and the Timer schedule. The action Employee_CreateOrUpdate (renamed) and Employee_LoadSampleData are in scope only as the Decisions say. The Timer Timer_LoadSampleData is not changed.
- The other sample data: names, job titles, emails and IsActive stay as they are.
- Extensions, Integration Studio and custom code.
- Closing the open check of the main spec: AC-01 as a user with only the Staff role. It stays open (see Reports/final-report.md). This spec's Browser checks say which user they ran as.
  - Update 2026-12-12: closed by hand by the user, see Reports/final-report-department.md.
## Verification
Model diff: yes
Usage: no
## Research notes
Docs: outsystems-docs MCP, source "o11". last_updated / synced_at: 2026-10-28T09:05:12Z, so the docs are about six weeks older than today (2026-12-10).
- Static entity as the Department list: this is what the ODC build used (a static enum). I did not find a docs page for O11 that settles it, so the choice is mine: records of a static entity are fixed at publish and give a typed foreign key, which Employee.DepartmentId needs.
- Exposing: the code patterns guidance says to enable Expose Read-Only on public entities. A static entity's records are read-only, so the new Department is made Public and EmployeeCatalog reads it.
- Dropdown: in Reactive Web the Dropdown widget takes a List (the data source), Options Text (the displayed attribute) and a Variable (the chosen value). Options Content stays Text Only, which renders a native select and needs no ARIA fix.
- Not verified against the docs: how a Dropdown shows an option for no choice and how an aggregate filter treats a Null identifier. design.md checks both with a probe or read-back before relying on them. **Closed 2026-12-12:** the Browser check of AC-08 showed that the first option, All departments, applies no restriction (17 rows, on open and after choosing a department and then All departments).
## Notes
- Sample data is made up. No real people, phone numbers or addresses.
- The browser-checks file covers exactly the ACs marked "Browser": AC-01 to AC-08. No AC uses BDD, as in the main spec.
- Lesson from D-1 (the search did not refresh the table): the dropdown's change must refresh GetEmployees in the same way, and Browser checks wait for loading to settle after each choice.
- The Department column and field show the Label of the Department record.
### Decisions
- Model diff: yes, for every task (my answer).
  - EmployeeCatalog snapshots cover only the elements the task touches: Employee_List, Employee_Detail and their actions. The scope file of each task says so. If that is still too slow, I raise the timeout.
  - If a snapshot still times out, skip it for that task, log it in Reports/interventions.md as a platform problem (P-n), say in the task's notes that the model diff was not run, and carry on. A timeout does not block the task.
- Usage: no (project steering).
- Changes to AC-01 and AC-04: amended in place under the same numbers, with the old and new text listed above. Decided by you.
- Department_Filter is a dropdown. Its first option is "All departments", and it is the chosen value when the screen opens. Decided by you. The position of the dropdown on the screen is left to design.md.
- Rename: the action Employee_CreateIfMissing is renamed Employee_CreateOrUpdate, decided by you, because it now also updates. It is not Public and only Employee_LoadSampleData calls it. The aggregate FindEmployeeByEmail and the If "Missing?" keep their names.
- Department is Public = Yes in EmployeeCatalog_CS, and I check it before publish 1 (your instruction).
- The 20 existing rows: option (a), decided by you. The load (Employee_CreateOrUpdate) also sets DepartmentId on an employee that already exists. It stays the one place that writes employees and stays idempotent. There is no backfill.
- Publishing: the department data reaches the rows when EmployeeCatalog_CS is published (the Timer runs "When Published"). Each publish needs your yes at that point. EmployeeCatalog_CS is published through the Service Studio MCP (omlPublish), not the UI driver. EmployeeCatalog must be published after EmployeeCatalog_CS, and after the new dependency is added.
- Staff test user: unchanged from the main spec (M-7). Browser checks say which user they ran as.
## Last task
Update `.kiro/specs/employee-catalog/requirements.md` (AC-01 and AC-04 as amended, Requirements 6 and 7, the Department terms, and the Department_Assignment table, and take Departments out of its "Out of scope") and Reports/baseline.md with this change. Keep this change spec as the record of what changed and why.
