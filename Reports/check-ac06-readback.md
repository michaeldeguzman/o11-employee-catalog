# AC-06 read-back, before the first publish (task 3.11)
Read on the live module after the merge, with no edit session open. Source: `getServerAction`, `getTimers` and `getValidationMessages` through the Service Studio MCP, and the counts in `Reports/build/ac06_readback.py` over the task 3 after-snapshot. Counts and names only.

| Check | Expected | Found | Result |
|---|---|---|---|
| Calls to Employee_CreateIfMissing in Employee_LoadSampleData | 20 | 20 | Pass |
| Distinct Emails, all `<firstname>.<lastname>@example.com` | 20 | 20, all end `@example.com` | Pass |
| IsActive False | 3: Maya Petrov, Hugo Brandt, Quinn Abara | 3: Load_MayaPetrov, Load_HugoBrandt, Load_QuinnAbara | Pass |
| IsActive missing on a call | 0 | 0 | Pass |
| Alice Anderson | IsActive true | alice.anderson@example.com, True | Pass |
| End nodes in Employee_LoadSampleData | 1 | 1 | Pass |
| Employee_CreateIfMissing: aggregate FindEmployeeByEmail, MaxRecords 1, filter `Employee.Email = Email`, If `FindEmployeeByEmail.List.Empty`, one CreateEmployee call | all | all present | Pass |
| Timer_LoadSampleData | one Timer, schedule "WhenPublished", action Employee_LoadSampleData, timeout 20 minutes | as expected | Pass |
| Unique index UQ_Employee_Email, Email mandatory (task 2) | present | proven in task 2 by read-back | Pass |
| Validation messages on the live module | none | none | Pass |

What this does not prove: that the Timer runs after a publish and that 20 rows land in the database. Task 4 (M3, the data view) and task 8 prove that.
