# Final report: EmployeeCatalogO11, first spec
Updated 2026-12-12: AC-01 as the Staff test user was closed by hand by the user (see the section below). The rest of this report is as written on 2026-12-10.
Written on 2026-12-10 at task 9.4. Environment: <env>, personal development. Spec: `.kiro/specs/employee-catalog/`. Sources: the files in `Reports/`, `Lambdas/` and the specs. No model code, host name, account or personal detail is in this report.

## Result
EmployeeCatalogO11 exists with two published modules: EmployeeCatalog_CS (Service) holds the Employee entity, the Staff role and a sample-data load that runs on publish, and EmployeeCatalog (Reactive Web) has Employee_List and Employee_Detail, open to Staff only. Five of six acceptance criteria were proven by the agent. **The sixth, AC-01 as the Staff test user, was closed by hand by the user on 2026-12-12.**

## AC-01 as the Staff test user: closed by hand
**Pass, closed by hand by the user.** On 2026-12-12 the user signed in as the Staff test user without the Staff role and was refused: the app sent the user to InvalidPermissions. After the Staff role was assigned, the user was let in and saw the table. Closed by hand by the user. I did not run it and did not read it back, and no screenshot or report file records it, so it rests on the user's word.
What the agent's Browser runs showed before that: both runs stayed signed in as the environment owner's account, even after a logout and login in the second run, so they proved what the screen shows (four columns, 17 rows, Alice Anderson's row) and not access by a user who has only the Staff role. The Staff test user exists (M-7, reported by the user, not read back by me). The role gate itself is read back (both screens list Staff only, Registered removed).
## Acceptance criteria
| AC | What it says | Result | How it was checked | Done by |
|---|---|---|---|---|
| AC-01 | Staff user sees a table of four columns, one row per active employee | **Pass, closed by hand by the user** (content proven by the agent, Staff-only access closed by hand on 2026-12-12: refused with InvalidPermissions without the Staff role, let in after it was assigned, table seen) | Browser, twice (17 rows, four columns, Alice's row). Screenshot 01 in the second run. The first run saved none. Read-back: the screen, the table, the Staff-only role gate (`check-readback-task6.md`) | Claude in Chrome, owner's account. Read-back by Kiro |
| AC-02 | Search by first or last name, ignoring case | Pass, after I-1 | First run failed (D-1). After the fix, "Alice" and "alice" each gave one row, Alice Anderson. Screenshots 02 and 03 | Claude in Chrome. I looked at 02 |
| AC-03 | Inactive employees are not shown | Pass | Browser: no row for Maya Petrov, Hugo Brandt or Quinn Abara, 17 rows. No screenshot (first run). Read-back: filter `Employee.IsActive` | Claude in Chrome. Read-back by Kiro |
| AC-04 | Detail screen shows the five fields | Pass | Browser: Alice's link opens Employee_Detail with her five values. No screenshot (first run). Read-back: five fields bound | Claude in Chrome. Read-back by Kiro |
| AC-05 | Search with no match shows no rows | Pass, after I-1 | "Zzyzx": header only. Screenshot 04. I looked at it | Claude in Chrome |
| AC-06 | 20 fictional employees, at least 2 inactive, one active Alice | Pass | Read-back of the load (20 calls, 20 unique `@example.com` Emails, 3 inactive, Alice true, `check-ac06-readback.md`). Data after publish 1: 20 rows, the three inactive names (M-3). Browser: 17 rows. Data after publish 3: still 20 rows, same three names, Timer last ran 08:29:57 UTC, after the 7:29 PM local upload (M-8) | Kiro (read-back), **the user by hand (M-3 and M-8)**, Claude in Chrome |

Not proven, and not in this spec: that the database rejects a duplicate Email (the unique index is read back, not tested).

AC-03 and AC-04 passed only in the first run, which saved no screenshots. They were not re-run after I-1, and neither depends on the search refresh.

## Publishes
Four, each on your explicit yes, and all planned. design.md planned three.
1. EmployeeCatalog_CS, task 4 (publish 1). The Timer loaded 20 rows.
2. EmployeeCatalog, task 7 (publish 2).
3. EmployeeCatalog again, for the fix I-1. Not one of the three in design.md.
4. EmployeeCatalog_CS again, task 8 (publish 3), with no change, for the duplicate check. It added nothing. Its publish messages included "Outdated Consumer" (P-4).

## What was built
- **Lambdas:** 26 files, 17 writes and 9 read-only probes that saved nothing. Two probes (016 and 025) did not compile because of my code, and no effect on the module.
- **EmployeeCatalog_CS:** Employee (six attributes, Public, read-only, unique index on Email), role Staff (Public), actions Employee_CreateIfMissing and Employee_LoadSampleData, Timer_LoadSampleData on "When Published".
- **EmployeeCatalog:** the dependency on Employee and Staff, Employee_List (search, table, link, OnSearchChange), Employee_Detail.
- **Model diffs** for tasks 2, 3, 6 and I-1, with scope files and notes in `Reports/modeldiff/`.
- **Baseline** rewritten at 9.1 (`Reports/baseline.md`).

## Interventions and platform problems
| ID | What | State |
|---|---|---|
| D-1, I-1 | The search did not refresh the table. Fixed by an OnChange screen action that refreshes the aggregate. This was the "Search refresh" risk in design.md | Closed |
| P-1 | Snapshot script found no roles (name lists arrive as JSON text in a `result` string) | Fixed upstream in o11snap.py 0.1.1 |
| P-2 | The Timers snapshot was one line, so a Timers change always showed as 1 and 1 | Fixed upstream in 0.1.2 |
| P-3 | The EmployeeCatalog snapshot did not finish in 10 minutes because of hundreds of referenced library elements | Fixed upstream in 0.1.3, which skips referenced rows. Snapshots then took about 2 minutes |
| P-4 | "Outdated Consumer" after republishing EmployeeCatalog_CS with no change | Closed by the user: expected, EmployeeCatalog left as is, the refresh is planned for the Add Department change spec |
| M-1 to M-9 | UI-driver steps and the hand steps (M-7 test user, M-3 and M-8 data checks by the user) | All logged, see `Reports/interventions.md` and `Reports/ss-vision-log.md` |

**The theme reorder.** Every merge into EmployeeCatalog (task 6 and I-1) showed one out-of-scope change: two theme properties swapped places, with no value changed. You read both hunks. It is out of scope, no effect, and will probably appear on later EmployeeCatalog merges. It is written into the baseline as a known pattern.

**Mistakes of mine, all caught:**
- I sent a probe through `applyModelApiCode` with no edit session open, before a UI step. It failed and changed nothing.
- On M4, my first click in Manage Dependencies hit the Forge link and covered the dialog. Nothing was applied.
- Before publish 3, my tab click picked the wrong tab. I checked the state and corrected it before publishing, so the wrong module was not republished.
- I recorded a result and closed AC-06 from a message that was an unfilled template. I had flagged the placeholders and still recorded it. You corrected me and I reverted it. The result was recorded again only after you sent real values.
- Lambda 022 was saved in the same step as it was sent, not before. The text is the same.

## UI flows that were not verified before
| Flow | Result |
|---|---|
| I, Employee data view (new) | **Cannot be done by the driver.** There is no menu route to an entity's data and ss-vision-mcp cannot right-click. Stopped at step 2 twice (M-3 and M-8), and you checked by hand both times. |
| H, Cmd+F in the editor | Works on macOS. Needs a label only the result row has: the search box text matches first. |
| C, Remove Unused Dependencies | Works, but applies at once with no preview and reports afterwards ("436 dependencies were removed"). Consent can only be given before the command. Nothing needed was lost (read back). |
| C, Manage Dependencies | Works. Clicking the producer name matches the search box text first. |
| F, E | Worked as described. Flow E: Save prompt, then a macOS save panel that writes a local .oml copy. |

## Left over
- A local copy `EmployeeCatalog_CS.oml` was saved by M-9 in the default Downloads folder. It is outside the project. EmployeeCatalog closed with no prompt, so no copy was written.
- `Reports/modeldiff/snapshots/` holds the snapshots, including the incomplete `task6-before-timedout-0.1.2` (P-3 evidence). They are gitignored, as are the patches.
- Nothing is unsaved or open in Service Studio. No edit session is open.
- The Staff test user remains in the environment.

## Next
- The Add Department change spec: it changes EmployeeCatalog_CS, so it will refresh EmployeeCatalog as well, and the "Outdated Consumer" message goes away with it.
