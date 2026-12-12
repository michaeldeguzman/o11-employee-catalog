# Requirements Document

## Introduction

Employee Catalog is a read-only staff directory. Staff use it to find a colleague's name, job title and email in one place. It is a demo with 20 fictional employees. This spec builds it on OutSystems 11 in the application EmployeeCatalogO11, on my personal development environment (<env>), and changes two modules: EmployeeCatalog_CS (Service module) and EmployeeCatalog (Reactive Web). Kiro builds it through the Service Studio MCP. It is also a test of ss-vision-mcp, which does the Service Studio steps the MCP can't do.

It ports the requirements of the ODC build EmployeeCatalogMCP. AC-01 to AC-06 keep their numbers and meaning, apart from AC-01 and AC-04, which the Add Department change spec amended (`.kiro/specs/employee-catalog-department/`). Requirements 6 and 7 (AC-07, AC-08) came with that change.

## Baseline

New modules. Neither EmployeeCatalog_CS nor EmployeeCatalog exists yet. See Reports/baseline.md.

## Glossary

- **Employee_Catalog**: The EmployeeCatalogO11 application, made of the two modules below.
- **EmployeeCatalog_CS**: A Service module in the Core layer. It holds the Employee entity, the Staff role and the sample data load.
- **EmployeeCatalog**: A Reactive Web module in the End-user layer. It holds Employee_List and Employee_Detail and reads Employee from EmployeeCatalog_CS.
- **Employee**: An entity in EmployeeCatalog_CS, public and exposed read-only, with these attributes:
  - FirstName: Text, length 50
  - LastName: Text, length 50
  - Email: Email, length 250
  - JobTitle: Text, length 100
  - IsActive: Boolean
  - DepartmentId: Department Identifier (a foreign key to Department), not mandatory
- **Staff**: The only role. It is defined in EmployeeCatalog_CS and is public, so EmployeeCatalog can use it. A user with the Staff role can open both screens and read Employee. No role can create, edit or delete Employee from EmployeeCatalog.
- **Employee_List**: The screen in EmployeeCatalog showing a table of employees, with a Department column and Department_Filter.
- **Employee_Detail**: The screen in EmployeeCatalog showing all Employee attributes for one employee, including the Department.
- **Active_Employee**: An Employee whose IsActive is true.
- **Sample_Data_Load**: The logic in EmployeeCatalog_CS that creates the 20 employees of the Sample data table, and runs when EmployeeCatalog_CS is published. It creates an employee only if that employee does not exist yet, so a repeat publish does not change the record count. It also sets the Department of each employee, as in Department_Assignment. For an employee that already exists (found by Email), it sets DepartmentId on the existing record when it differs. The action that does this is Employee_CreateOrUpdate (named Employee_CreateIfMissing before the Add Department change).
- **Department**: A static entity in EmployeeCatalog_CS, public, with the default static entity attributes only (Id, Label, Order, Is_Active). Its records, in this order: Engineering, Finance, Human Resources, Sales.
- **DepartmentId**: An attribute of Employee. Type: Department Identifier, a foreign key to Department. Not mandatory.
- **Department_Assignment**: The department of each of the 20 sample employees, in the Department_Assignment table below.
- **Department_Filter**: A dropdown on Employee_List. Its first option is "All departments" (no department chosen, no restriction), followed by the four departments in Department order.

## Requirements

### Requirement 1: Browse the employee list

**User Story:** As a Staff member, I want to see a list of employees, so that I can find a colleague's name, job title and email.

#### Acceptance Criteria

1. AC-01 (list loads): Given a Staff user is signed in and Active_Employee records exist, When the user opens Employee_List, Then a table shows the columns FirstName, LastName, JobTitle, Email and Department, with one row per Active_Employee.
   - Check: Browser. Sign in as a Staff user and open Employee_List. Wait until loading has settled. The table has the five columns and 17 rows, and one of them is Alice, Anderson, Software Engineer, alice.anderson@example.com, Engineering.

### Requirement 2: Search the employee list

**User Story:** As a Staff member, I want to search by first or last name, so that I can find a colleague quickly.

#### Acceptance Criteria

1. AC-02 (search): Given a Staff user is on Employee_List and an Active_Employee has the FirstName "Alice" or the LastName "Alice", When the user enters "Alice" in the search input, Then the table shows only Active_Employee rows whose FirstName or LastName matches "Alice".
   - Matching rule: "matches" means the search text is contained in FirstName or LastName, ignoring case.
   - Check: Browser. On Employee_List enter "Alice" in the search input. After loading settles, the table shows exactly one row, Alice Anderson. Then enter "alice" in lowercase: the same one row.
2. AC-05 (empty search result): Given a Staff user is on Employee_List, When the user enters a search text that matches no Active_Employee FirstName or LastName, Then the table shows no rows.
   - Check: Browser. On Employee_List enter "Zzyzx". After loading settles, the table shows no rows.

### Requirement 3: Hide inactive employees

**User Story:** As a Staff member, I want to see only active employees, so that I do not contact people who have left.

#### Acceptance Criteria

1. AC-03 (inactive employees hidden): Given at least one Employee has IsActive set to false, When a Staff user opens Employee_List, Then no row is shown for any Employee with IsActive set to false.
   - Check: Browser. Open Employee_List. No row shows Maya Petrov, Hugo Brandt or Quinn Abara, and the table still has 17 rows. That these three exist with IsActive set to false is checked under AC-06.

### Requirement 4: View employee details

**User Story:** As a Staff member, I want to open an employee's details, so that I can see all of the employee's information.

#### Acceptance Criteria

1. AC-04 (detail screen): Given a Staff user is on Employee_List, When the user opens an employee row, Then Employee_Detail shows FirstName, LastName, Email, JobTitle, IsActive and Department of that employee.
   - Check: Browser. On Employee_List open the row of Alice Anderson. Employee_Detail shows FirstName Alice, LastName Anderson, Email alice.anderson@example.com, JobTitle Software Engineer, IsActive true and Department Engineering.

### Requirement 5: Provide sample data

**User Story:** As a demo presenter, I want fictional employees preloaded, so that the app can be shown without entering data.

#### Acceptance Criteria

1. AC-06 (sample data present): Given Employee_Catalog is deployed, When the Employee data is inspected in Service Studio or the browser, Then it contains 20 fictional Employee records, at least 2 of them with IsActive set to false, and none of them is a real person, and one of them is an active employee with first name Alice.
   - Check: Read-back, then Browser. Read-back, before the publish: the read tool for the Sample_Data_Load action shows 20 employees from the Sample data table, 3 with IsActive false, and the Alice Anderson record with IsActive true. Browser, after the publish: Employee_List shows 17 rows including Alice Anderson. The data view of Employee in Service Studio ("Edit data while developing") shows 20 rows, with Maya Petrov, Hugo Brandt and Quinn Abara at IsActive false. After a second publish, which I ask for before it runs, the data view still shows 20 rows.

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

## Sample data

All made up. The email of each employee is `<firstname>.<lastname>@example.com` in lowercase.

| FirstName LastName | JobTitle | IsActive |
|---|---|---|
| Alice Anderson | Software Engineer | true |
| Bruno Castillo | Product Manager | true |
| Carla Dubois | UX Designer | true |
| Devon Marsh | QA Analyst | true |
| Elena Novak | Data Analyst | true |
| Felix Okafor | DevOps Engineer | true |
| Grace Lindholm | HR Specialist | true |
| Hugo Brandt | Finance Analyst | false |
| Irene Takeda | Marketing Manager | true |
| Jonas Ferreira | Support Agent | true |
| Kara Whitfield | Project Manager | true |
| Liam Oduya | Sales Representative | true |
| Maya Petrov | Technical Writer | false |
| Nolan Reyes | Software Engineer | true |
| Olivia Sandoval | Office Manager | true |
| Pavel Hartmann | Security Analyst | true |
| Quinn Abara | Business Analyst | false |
| Rosa Lindqvist | Recruiter | true |
| Samir Haddad | Solutions Architect | true |
| Tessa Moreau | Customer Success Manager | true |

Totals: 20 employees, 17 active, 3 inactive (Maya Petrov, Hugo Brandt, Quinn Abara).
## Department_Assignment
All made up. Same 20 employees as the Sample data table above.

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

- Creating, editing or deleting employees.
- Photos.
- Integrations.
- Dashboards.
- Any screen other than Employee_List and Employee_Detail.
- Any module other than EmployeeCatalog_CS and EmployeeCatalog. This includes a _Tests module.
- Extensions, Integration Studio and custom code.

## Verification

Model diff: yes
Usage: no

## Research notes

Docs: outsystems-docs MCP, source "o11". last_updated / synced_at: 2026-10-28T09:05:12Z, so the docs are about six weeks older than today (2026-12-10).

- Timer schedule: the Timer's Schedule runtime property accepts "When Published", which awakes the Timer after each 1-Click Publish (class Timer reference; the Case Management Framework setup guide recommends it for a bootstrap). Sample_Data_Load can run this way, and it runs on every publish, which is why it must not create duplicates.
- Service module and timers: the docs I found don't say whether a Service module can hold a Timer. You say it can (Service modules hold timers, entities and server actions, but no screens). design.md verifies it with a probe lambda before relying on it. See the decisions.
- Exposing: an element is exposed by setting Public to Yes. Code patterns guidance says to enable Expose Read-Only on public entities and write through public actions in the same module. A Reactive module can reference existing roles only if they are public.
- Viewing data: Service Studio can show and edit the data of a server entity that has an Identifier attribute ("Edit data while developing").
- Not verified against the docs: the exact name and menu path of the data view command in Service Studio 11.55.100.

## Notes

- Sample data is made up. No real people, phone numbers or addresses. The example.com domain is reserved for documentation.
- The browser-checks file covers exactly the ACs marked "Browser": AC-01 to AC-06 for the first build, and AC-01 to AC-08 for the Add Department change (its own file, `Reports/check-browser-department.md`). No AC uses BDD, because BDDFramework tests need a _Tests module, which would be a third module.
- Changes from the ODC requirements, as first written: the Department column was removed from AC-01 and AC-04, the glossary had no Department, DepartmentId or Department_Assignment, and Requirements 6 and 7 (AC-07, AC-08) and the department table were left out. The Add Department change spec put them back (see the introduction). AC-06 says "Service Studio" instead of "ODC Studio". The ODC research notes about Mentor are replaced by the O11 notes above. Everything else is unchanged.
- The action Employee_CreateIfMissing is now Employee_CreateOrUpdate (Add Department change). The first build's design.md, tasks.md and Reports keep the old name as history.
- Staff in the ODC build had "View access to Employee". O11 has no entity-level role access, so Staff is written as a role that opens both screens, and Employee is exposed read-only.
- Extensions, Integration Studio and custom code are out of scope unless the project steering says otherwise.

### Decisions

- Search (AC-02): contains, ignoring case.
- Timer: Sample_Data_Load and its Timer stay in EmployeeCatalog_CS. design.md confirms that a Service module can hold a Timer with a probe lambda (a throw-probe that saves nothing) before relying on it. If the probe says no, stop and ask the user. Do not move the load to another module without asking.
- Staff test user: a manual step done by the user in the Users app, not by the UI driver. design.md lists it under manual steps as "Done by: me", before the first Browser check. No real names or emails in reports.
- No BDD ACs. The app stays at two modules, and the checks are Read-back and Browser only.
- Publishing: AC-06 needs a first publish and a second one for the duplicate check. Each publish needs the user's yes at that point.
- The idempotent Sample_Data_Load (skip employees that already exist) is accepted.
