# Browser checks: Department change spec (task 8.4)

Run by Claude in Chrome, outside Kiro, on 2026-12-12 at about 05:07 Melbourne time, against publish U-2 of EmployeeCatalog. Paths `/EmployeeCatalog/Employee_List` and `/EmployeeCatalog/Employee_Detail` (opened from Alice's row, `EmployeeId=1`). No host name or user name is recorded here. Each read was taken after a 2 to 3 second wait for loading to settle; search terms were followed by Tab. Rows were read from the table in the page, not from the screenshot.

Screenshots in `screenshots/2026-12-12-department/`, numbered, with the top bar (signed-in user name) cropped off. No screenshot was saved for AC-02 and AC-05; their results come from the table reads.

**Signed-in user: the environment owner's account, not the Staff test user.** Chrome was already signed in. These checks prove what the screens show, not access for a user with only the Staff role. AC-01 as the Staff test user stays open, as noted in 9.4.

| AC | Result | What was seen | Screenshot |
|---|---|---|---|
| AC-01 (amended) | Pass for content (owner account); Staff-only access not run | Five columns: First name, Last name, Job title, Email, Department. 17 rows. Row: Alice, Anderson, Software Engineer, alice.anderson@example.com, Engineering | 01 |
| AC-02 | Pass | "Alice" then Tab: one row, Alice Anderson. "alice" then Tab: the same one row | none |
| AC-03 | Pass | No row for Maya Petrov, Hugo Brandt or Quinn Abara. 17 rows | 01 |
| AC-04 (amended) | Pass | Employee_Detail for Alice: First name Alice, Last name Anderson, Email alice.anderson@example.com, Job title Software Engineer, Department Engineering, Is active True. Department sits after Job title and before Is active | 05 |
| AC-05 | Pass | "Zzyzx" then Tab: header only, no rows | none |
| AC-06 (browser part) | Pass | 17 rows, including Alice Anderson | 01 |
| AC-07 | Pass | Department column: Engineering for Alice Anderson, Finance for Elena Novak, Human Resources for Grace Lindholm, Sales for Irene Takeda. Every one of the 17 rows has a department | 01 |
| AC-08 | Pass | Options in order: All departments, Engineering, Finance, Human Resources, Sales. Engineering 7 rows, Finance 2, Human Resources 3, Sales 5, All departments 17. Engineering with "Alice": one row, Alice Anderson. Finance with "Alice" still in the box: no rows. Search cleared and All departments chosen afterwards: 17 rows | 02, 03, 04 |

## Counts per department (All departments, 17 active rows)

- Engineering 7: Alice, Bruno, Carla, Devon, Felix, Nolan, Pavel
- Finance 2: Elena, Kara
- Human Resources 3: Grace, Olivia, Rosa
- Sales 5: Irene, Jonas, Liam, Samir, Tessa

## Notes

- The dropdown's All departments option reported the value -1 to the browser before Engineering was chosen. With it selected, the list shows all 17 rows, which proves the "All departments" leaves `SelectedDepartmentId` at the null identifier point from design.md's risks.
- No console errors or failed loads were looked for; none were visible on screen.
- Still open: AC-01 as the Staff test user. Close it with a clean Chrome profile signed in only as that user, then rerun AC-01.
