# Browser checks: Employee Catalog O11 (task 7.4)

Run by Claude in Chrome, outside Kiro, on 2026-12-10 at about 19:05 Melbourne time, against publish 2 of EmployeeCatalog. Path `/EmployeeCatalog/Employee_List` (confirmed). No host name or user name is recorded here. Each read was taken after loading had settled. No screenshots were saved to this folder.

**Signed-in user: not the Staff test user.** Chrome was already signed in as the environment owner's account, which can open the screens. The checks below prove what the screens show; they do not prove access for a user who has only the Staff role. Re-run AC-01 signed in as the M7 test user.

| AC | Result | What was seen |
|---|---|---|
| AC-01 | Pass (owner account) | Four columns: First name, Last name, Job title, Email. 17 rows. Row: Alice, Anderson, Software Engineer, alice.anderson@example.com. |
| AC-02 | **Fail** | Typed "Alice" in the search box (the box shows "Alice"), pressed Tab, waited 3 s: still 17 rows. Pressed Enter in the box, waited 3 s: still 17 rows. The table does not refresh when SearchText changes. "alice" in lowercase not run, same cause. |
| AC-03 | Pass | No row for Maya Petrov, Hugo Brandt or Quinn Abara. 17 rows. |
| AC-04 | Pass | Alice's row link opens Employee_Detail?EmployeeId=1, showing First name Alice, Last name Anderson, Email alice.anderson@example.com, Job title Software Engineer, Is active True. |
| AC-05 | **Not run: blocked by the AC-02 defect** | Depends on the same refresh. Re-run after the fix. |
| AC-06 (browser part) | Pass | 17 rows, including Alice Anderson. |

## Defect found

D-1: Employee_List's GetEmployees aggregate does not re-run when SearchText changes. This is the "Search refresh" risk in design.md. Likely fix: an OnChange handler on the search Input that refreshes GetEmployees (a screen action, which then needs a layout pass). To re-run after the fix: AC-02 (both cases), AC-05, and AC-01 as the Staff test user.

## Re-check after fix I-1 (second publish of EmployeeCatalog)

Run by Claude in Chrome on 2026-12-10 at about 19:28 Melbourne time. Screenshots in `screenshots/2026-12-10-browser-recheck/`, numbered, with the top bar (signed-in user name) cropped off.

**Signed-in user: still the environment owner's account, not the Staff test user.** The session in Chrome did not change after the logout and login. AC-01 as the Staff test user is therefore still open.

| AC | Result | What was seen | Screenshot |
|---|---|---|---|
| AC-01 | Pass for content (owner account); **Staff-only access still not run** | 4 columns, 17 rows, Alice Anderson's row correct | 01 |
| AC-02 | **Pass** | "Alice" then Tab: one row, Alice, Anderson, Software Engineer, alice.anderson@example.com. "alice" then Tab: the same one row | 02, 03 |
| AC-05 | **Pass** | "Zzyzx" then Tab: header only, no rows | 04 |

D-1 is fixed: the table refreshes when the search text changes and focus leaves the box.
