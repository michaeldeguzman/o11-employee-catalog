# Final report: Add Department change, EmployeeCatalogO11
Written on 2026-12-12 at task 9.4. Environment: <env>, personal development. Spec: `.kiro/specs/employee-catalog-department/`, a change to the first spec `.kiro/specs/employee-catalog/`. Sources: the files in `Reports/`, `Lambdas/` and the specs. No model code, host name, account or personal detail is in this report.

## Result
Employees now have a department. EmployeeCatalog_CS has the public static entity Department (Engineering, Finance, Human Resources, Sales) and Employee.DepartmentId. The load action was renamed Employee_CreateOrUpdate and sets the department on new and existing employees, so the 20 existing rows were updated and no duplicate was created. EmployeeCatalog has a Department column and a department filter (Dropdown_Department, "All departments" first) on Employee_List, working together with the search, and a Department field on Employee_Detail. Both modules are published, saved in Service Studio (neither tab is unsaved), with no validation messages and no open edit session.

## AC-01 as a user with only the Staff role: closed by hand
**Pass, closed by hand by the user.** On 2026-12-12 the user signed in as the Staff test user without the Staff role and was refused: the app sent the user to InvalidPermissions. After the Staff role was assigned, the user was let in and saw the table. Closed by hand by the user. I did not run it and did not read it back, and no screenshot or report file records it, so it rests on the user's word. The role gate on Employee_List and Employee_Detail is unchanged by this spec (read back in `check-dept-task6.md` and `check-dept-task7.md`). The Browser checks of this spec ran on the environment owner's account (their report says so), and prove what the screens show.
## Acceptance criteria
| AC | What it says | Result | How it was checked | Done by |
|---|---|---|---|---|
| AC-01 (amended) | Table with FirstName, LastName, JobTitle, Email, Department, one row per active employee | **Pass, closed by hand by the user** (content proven by the agent on the owner's account, Staff-only access closed by hand on 2026-12-12: refused with InvalidPermissions without the Staff role, let in after it was assigned, table seen) | Browser: five columns, 17 rows, Alice, Anderson, Software Engineer, alice.anderson@example.com, Engineering (screenshot 01). Read-back: five header cells and five row cells, the fifth on `Department.Label` (`check-dept-task6.md`) | Claude in Chrome. Read-back by Kiro |
| AC-02 | Search contains, ignoring case | Pass | "Alice" and "alice", each then Tab: the same one row, Alice Anderson. No screenshot | Claude in Chrome |
| AC-03 | Inactive employees hidden | Pass | No row for Maya Petrov, Hugo Brandt or Quinn Abara, 17 rows (screenshot 01). Read-back: the filter still has `Employee.IsActive` | Claude in Chrome. Read-back by Kiro |
| AC-04 (amended) | Detail shows the five fields and Department | Pass | Browser: Alice's detail shows Alice, Anderson, alice.anderson@example.com, Software Engineer, Engineering, Is active True, Department after Job title (screenshot 05). Read-back: six fields in that order (`check-dept-task7.md`) | Claude in Chrome. Read-back by Kiro |
| AC-05 | No match shows no rows | Pass | "Zzyzx" then Tab: header only. No screenshot | Claude in Chrome |
| AC-06 | 20 sample employees, 3 inactive, Alice active | Pass | Browser: 17 rows including Alice. Read-back of the load: 20 calls, same Emails and IsActive as before (`check-dept-task2.md`). Data check after publish 1: 20 rows, not 40, 3 inactive (M-10, `check-dept-data.md`) | Claude in Chrome. Read-back by Kiro. Data check by the user, by hand |
| AC-07 | Department shown on the list and the detail | Pass | Browser: Engineering for Alice, Finance for Elena Novak, Human Resources for Grace Lindholm, Sales for Irene Takeda, and every one of the 17 rows has a department. Data check M-10: 20 rows with a department, Engineering 8, Finance 4, Human Resources 3, Sales 5 | Claude in Chrome. Data check by the user, by hand |
| AC-08 | Department filter, combined with the search | Pass | Browser: options All departments, Engineering, Finance, Human Resources, Sales. Engineering 7 rows, Finance 2, Human Resources 3, Sales 5, All departments 17 (every count matches the active employees of `Department_Assignment`). Engineering with "Alice": one row. Finance with "Alice" still in the box: no rows (screenshots 02 to 04). Read-back: join type Left, the filter with the department condition, the dropdown's five properties and OnChange | Claude in Chrome. Read-back by Kiro |
The AC-08 case of an employee with no department is not tested in the browser, because all 20 sample employees have one. The read-back shows the join is Left, which keeps that employee on the list when All departments is chosen.
The design risk "Dropdown empty value" is closed: All departments gave 17 rows on open and again after another department had been chosen (design.md and requirements.md say so). The report notes the option's value read as -1 in the browser. The filter still behaved as designed.

## Publishes
Three, each on your explicit yes. design.md planned two.
1. EmployeeCatalog_CS (task 3, publish 1). Messages: Uploading, Compiling, Deploying, Potential Incompatible Consumer (P-6, closed), Done. The Timer set the department on the 20 existing rows.
2. EmployeeCatalog after tasks 4 and 5 (U-1), an extra checkpoint, because the unsaved changes had been lost once (I-2).
3. EmployeeCatalog after tasks 6 and 7 (U-2), which counts as the planned publish 2 of task 8, because nothing changed after it. Task 8 did not publish again.
No second publish of EmployeeCatalog_CS was needed.

## What was built
- **Lambdas:** 32 files (`027` to `058`). 22 writes: 8 in tasks 1 and 2, 7 in the lost run (`038` to `047`, never published) and 7 in the redo (`050` to `058`). 10 read-only probes that saved nothing, one of which (`044`) did not compile because of my code and had no effect.
- **EmployeeCatalog_CS:** Department (static, Public, four records with Id and Order 1 to 4), Employee.DepartmentId, Employee_CreateOrUpdate (renamed from Employee_CreateIfMissing, with the DepartmentId input and an update path), Employee_LoadSampleData with a DepartmentId argument on each of its 20 calls. Timer_LoadSampleData unchanged.
- **EmployeeCatalog:** references refreshed (Department with Id only), then Department added in Manage Dependencies (Id, Label, Order, Is_Active). Employee_List: SelectedDepartmentId, GetDepartments, a left join and a longer filter on GetEmployees, OnDepartmentChange, the label and dropdown, the fifth column. Employee_Detail: a left join on GetEmployeeById and the Department field.
- **Model diffs:** tasks 1, 2, 6 and 7 all ran, none skipped. Only the planned elements changed, plus the known theme reorder (lines moved, no text changed) in tasks 6 and 7. Notes in `Reports/modeldiff/dept-task<n>-notes.md`. The lost run's task 6 and 7 diffs are in `Reports/lost-run-2026-12-11/`.
- **Baseline** rewritten at 9.1 (`Reports/baseline.md`). The main requirements.md now holds AC-01 and AC-04 as amended, Requirements 6 and 7, the Department terms and table, with Departments out of its "Out of scope" and a Notes line about the rename. Its design.md and tasks.md have a pointer to this spec at the top.

## Interventions and platform problems
| ID | What | State |
|---|---|---|
| **I-2** | **Loss of unsaved work on EmployeeCatalog.** Before the 0.2.1 test (outside this spec), the user closed EmployeeCatalog without saving, then reopened it from the environment, so its unsaved changes were gone. Work lost from task 4 on: the reference refresh, M-11, and tasks 6 and 7 in full. Nothing was published from it. Tasks 1 to 3 were unaffected because they were published | Redone. Tasks 4 to 7 re-run with new lambdas from `049`, tasks 4 and 5 published as U-1 and tasks 6 and 7 as U-2, so the work is on the server. The lost run's files are in `Reports/lost-run-2026-12-11/` |
| M-10 | The data view of Employee in EmployeeCatalog_CS after publish 1, done by hand because the UI driver cannot reach it (M-3, M-8) | Done. **The data check was by hand**, as the user reported it. I did not read it back |
| M-11 | Manage Dependencies, add Department (first run) | Lost with the unsaved module (I-2). Kept as history |
| M-12 | The same step, redone with UI driver 0.2.1 | Done in 1m57s, no Allow dialog, no refused click |
| U-1, U-2 | The two checkpoint publishes of EmployeeCatalog | Done on your yes. U-2 counts as the planned publish 2 |
| P-5 | `omlPublish` and `omlRefreshReferences` list no `sessionToken` in their schema but reject a call without it | Worked around by sending the token with every call. Hit again by `omlRefreshReferences` in the redo, one refused call, nothing changed. Not fixed upstream |
| P-6 | "Potential Incompatible Consumer" in the message list of publish 1 | Closed. Validation was empty after the refresh, and the Browser checks passed on the republished EmployeeCatalog |
Not logged as a platform problem: `timeout` does not exist on this Mac, so the first before-snapshot of the redo never started. I used a background run with a watchdog instead. Each snapshot then took about two minutes.
**The theme reorder** appeared in the diffs of tasks 6 and 7 as before: lines of the theme moved, no text changed. Out of scope, no effect, accepted.

**Mistakes of mine, all caught:**
- I wrote an explanation of the 33 removed lines in the task 6 diff notes without having read the patch. I replaced it with what I knew.
- The first note in `check-dept-refs.md` blamed M-6 for OutSystemsCharts dropping out of the references. The first run's file showed the refresh does it, so I corrected the note.
- The first snapshot command used `timeout`, which doesn't exist here. It exited at once, and I restarted it.

## Left over
- `Reports/modeldiff/snapshots/` and `Reports/lost-run-2026-12-11/` hold snapshots and patches. Snapshots and patches are gitignored.
- Lambdas `037` to `048` are the lost run's. They stay as history and were never applied to a published module.
- The Staff test user remains in the environment (M-7).
- Nothing is unsaved in Service Studio and no edit session is open. Both module tabs are left open, as planned (9.5).

## Next
- Nothing is open from this spec.
