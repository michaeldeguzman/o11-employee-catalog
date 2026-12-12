# Data check after publish 1 of EmployeeCatalog_CS (Add Department), 2026-12-10
Publish 1: `omlPublish` through the Service Studio MCP on the user's yes. `published: true`, `status: success`, `reason` empty. Messages: Uploading, Compiling, Deploying, Potential Incompatible Consumer (P-6), Done.
M2, by the user, by hand: the Employee data view of EmployeeCatalog_CS. Result, as reported by the user at 2026-12-10T15:14:12Z (logged as M-10). Expected: 20 rows (not 40), 17 active and 3 inactive, and the department of each employee as in the Department_Assignment table of requirements.md.
| Check | Expected | Reported |
|---|---|---|
| Row count | 20 | 20 |
| IsActive false | 3 (Maya Petrov, Hugo Brandt, Quinn Abara) | 3: Maya Petrov, Hugo Brandt, Quinn Abara |
| Departments | Engineering 8, Finance 4, Human Resources 3, Sales 5 | Engineering 8, Finance 4, HR 3, Sales 5, none empty |

Reading: the load (Employee_CreateOrUpdate, run by Timer_LoadSampleData after the publish) took the exists path for all 20 rows and set DepartmentId on each, and it created no second record (20 rows, not 40). This is the repeat-load check for AC-06, and the department data for AC-07. Not read back by me: the Users app and the data view are outside the MCP. The per-employee departments were reported as totals, not row by row.
