# Implementation Plan
> Changed later by the Add Department spec, `.kiro/specs/employee-catalog-department/`: the action Employee_CreateIfMissing is now Employee_CreateOrUpdate, and Employee_List and Employee_Detail gained the Department. This file keeps the first build as written.

## Conventions for every task

- Modules: EmployeeCatalog_CS and EmployeeCatalog, in the application EmployeeCatalogO11. Pass the module's `tabId` from `listOpenModules` as `eSpaceName`. Check its `moduleType` first (Service, and Reactive).
- Session: the MCP server speaks contract 2, so I follow `reference/contracts.md` of the servicestudio-mcp-oml skill at `~/.kiro/skills/servicestudio-mcp-oml`. The copy in `~/.agents/skills/servicestudio-mcp-oml` was replaced and is identical (174 files, same checksum), so the path does not matter. Before the first write tool in the conversation I tell you it is a Beta Feature and share https://www.outsystems.com/legal/beta-features-agreement. Every call carries the session token.
- Lambdas: each one is saved as `Lambdas/<NNN>-<task>-<step>.cs`, with the exact text sent, before I read the result, numbered in the order sent. The numbers in this plan are the planned order, and a fix lambda shifts the ones after it. After each lambda: `exceptionMessage` empty, `mutatedOmlPath` not empty, no `validationMessages` entry of type Error, then I read the element back including its `.Name`. All three empty means a sidecar crash: bisect with `PROBE:ok`, and never retry the same lambda.
- Flows with new nodes get a layout pass before the merge (`examples/LayoutActionFlow.cs`).
- Merge: `omlMerge` with the latest `mutatedOmlPath`. `merged: false`: I ask you what the dialog says. `endOmlEditSession` only after the last `merged: true`. `discardedChanges: true` means I stop and tell you.
- UI driver steps: each one is a manual step "Done by: UI driver". Before the first one I read `~/.kiro/skills/servicestudio-ui-macos/SKILL.md` and tell you in one line why the UI is needed. Each is logged as M-n in `Reports/interventions.md` and as a row in `Reports/ss-vision-log.md` (flow, result, duration, Allow dialogs shown, anything that needed you). Times come from `date`, never from memory. No UI step runs while an edit session is open on that module. The driver never publishes, never accepts a Compare and Merge, never answers the MCP prompt, and never chooses Don't Save. If `ss_state` says `actions_blocked`, I stop. No host name goes in any file.
- Model diff is on. Each module-changing chain has a before snapshot and an after snapshot with a diff, taken with no edit session open. Snapshot command: `/opt/homebrew/bin/python3.12 ~/.kiro/skills/o11-model-diff/scripts/o11snap.py --module <tabId> --out Reports/modeldiff/snapshots/task<n>-before` (or `-after`). Diff command: `/opt/homebrew/bin/python3.12 ~/.kiro/skills/o11-model-diff/scripts/o11diff.py <before> <after> --scope Reports/modeldiff/scope-task<n>.txt --report Reports/modeldiff/task<n>-diff.md --patch Reports/modeldiff/task<n>.patch`. Before each snapshot I tell you to approve the prompt in Service Studio. I read only the diff report, then write `Reports/modeldiff/task<n>-notes.md` from the skill's `templates/notes.md`.
- Usage record: off.
- Publish only on your yes in that conversation. One yes covers one publish. `omlPublish` `blocked` means you publish from Service Studio.
- I stop for your review whenever a step finds something outside scope, a new validation Error appears, or the diff shows an out-of-scope change.

## Tasks

- [x] 1. Create the application and modules, and run the probes
  - [x] 1.1 Readiness. Skill copy confirmed (see the conventions): `~/.agents/skills` and `~/.kiro/skills` hold the same copy, written for contract 3. Read `ss_state` (connected, actions allowed, no unexpected dialog), `listOpenModules`, and the token. Nothing is open yet. No module changes here.
  - [x] 1.2 M1, UI driver, Flow F, consent. I show you: "Create application **EmployeeCatalogO11** (Reactive Web App) with module **EmployeeCatalog** (Reactive Web) on <env>?" and wait for your yes. I check both names are free first. You press Allow on the Mac for Create App. Log M-1 and the ss-vision row. The module is unsaved and unpublished, and I don't publish it.
  - [x] 1.3 M2, UI driver, Flow F, consent. I show you: "Add module **EmployeeCatalog_CS** (Service) to **EmployeeCatalogO11** on <env>?" and wait for your yes. You press Allow for Create Module. Log M-2 and the row. Then `listOpenModules` must show both modules, EmployeeCatalog_CS with `moduleType` Service, and both tabIds recorded.
  - [x] 1.4 Timer probe, as `Lambdas/001-t1-probe-timer.cs`, on EmployeeCatalog_CS: Beta notice, `startOmlEditSession`, the lambda from design.md "Service-module Timer probe". If the session already exists and I didn't start it, I ask you and don't apply on top of it.
  - [x] 1.5 Role probe, as `Lambdas/002-t1-probe-role.cs`, then `endOmlEditSession`, which must answer `discardedChanges: false`. Write both results into design.md under "Service-module Timer probe", "Result": the exact `PROBE:` text, the validation messages by type and count, and the decision. **If the Timer probe says no, stop and ask you.** If the role probe says `Public` can't be set, tell you and ask how to proceed.
  - Stop for your review of the probe result. The probe is the gate for tasks 3 and 6.
  - _Requirements: AC-06 (Timer), AC-01 to AC-05 (Staff role)_

- [x] 2. EmployeeCatalog_CS: Employee entity, unique index, Staff role (E1 to E3)
  - [x] 2.1 Manual steps: none. Refresh references: none, there is no producer.
  - [x] 2.2 Write `Reports/modeldiff/scope-task2.txt` with `data/DataModel` and `security/roles/Staff`. Model snapshot, before, with no edit session open, and tell you to approve the prompt.
  - [x] 2.3 Read `getDataModel`, `getRoleNames` and `getValidationMessages` for EmployeeCatalog_CS. `getReferrers` is not needed, because nothing exists yet. Read `reference/patterns-by-element.md` § "Creating an entity from scratch" and `examples/AddServerEntity.cs`.
  - [x] 2.4 `startOmlEditSession`.
  - [x] 2.5 Apply, one lambda each, and read each back:
    - `Lambdas/003-t2-entity-employee.cs`: E1. The entity, all six attributes and the identifier in one lambda, because an entity with no identifier does not survive the save. Id Long Integer auto number. FirstName Text 50, LastName Text 50, Email Email 250 mandatory, JobTitle Text 100, IsActive Boolean. `Public = true`, `ExposeReadOnly = true`. Read back with `getDataModel`, including the names, since attribute names are cut at 28 characters and taken names are suffixed.
    - `Lambdas/004-t2-index-email.cs`: E2. `CreateIndex("UQ_Employee_Email")`, `Unique = true`, `AddAttribute(Email)`. Read back that the index exists and is unique.
    - `Lambdas/005-t2-role-staff.cs`: E3. `CreateRole("Staff")` and `Public = true`. Read back with `getRole`.
  - [x] 2.6 Layout pass: none, no flows gained nodes.
  - [x] 2.7 `getValidationMessages`. No Errors before the merge.
  - [x] 2.8 Scope check against rows E1 to E3. Anything extra or missing is reported before the merge.
  - [x] 2.9 `omlMerge`. In Compare and Merge look for: Employee with six attributes, Public and read-only; the unique index; the Staff role, Public.
  - [x] 2.10 `endOmlEditSession`. Model snapshot, after, and the diff. Write `Reports/modeldiff/task2-notes.md`.
  - [x] 2.11 Read-back checks: `getDataModel` shows Employee with the six attributes and types of the Glossary, Email mandatory, the unique index; `getRole` shows Staff Public.
  - [x] 2.12 No publish in this task.
  - _Requirements: AC-06, and the data for AC-01 to AC-05_

- [x] 3. EmployeeCatalog_CS: Sample_Data_Load and its Timer (E4 to E6)
  - [x] 3.1 Manual steps: none. Refresh references: none.
  - [x] 3.2 Write `Reports/modeldiff/scope-task3.txt` with `actions/server/Employee_CreateIfMissing`, `actions/server/Employee_LoadSampleData`, `logic/Timers`. Model snapshot, before.
  - [x] 3.3 Read `getActionNames` (server), `getTimers`, `getDataModel` (for the generated entity actions on Employee). Read `examples/AddServerActionWithAggregate.cs`, `AddServerActionCreateOrUpdate.cs`, `AddTimer.cs` and `AddParameter.cs`. `getReferrers`: not needed, since E4 to E6 are new.
  - [x] 3.4 `startOmlEditSession`.
  - [x] 3.5 Apply, small lambdas, each read back with `getServerAction` or `getTimers`:
    - `Lambdas/006-t3-action-createifmissing.cs`: E4. Inputs FirstName, LastName, Email, JobTitle, IsActive. Aggregate `FindEmployeeByEmail` with filter `Employee.Email = Email`, MaxRecords 1. If `FindEmployeeByEmail.List.Empty`, run `CreateEmployee` with the five inputs, then End. The action is not Public. Read back the aggregate name, since it may be renamed.
    - `Lambdas/007-t3-action-loadsample-1.cs`: E5, part 1. The action, its Start node, and the calls for rows 1 to 5 of the Sample data table in requirements.md, each with Email `<firstname>.<lastname>@example.com`.
    - `Lambdas/008-t3-action-loadsample-2.cs`: rows 6 to 10.
    - `Lambdas/009-t3-action-loadsample-3.cs`: rows 11 to 15.
    - `Lambdas/010-t3-action-loadsample-4.cs`: rows 16 to 20 and the End node.
    - `Lambdas/011-t3-timer.cs`: E6. `Timer_LoadSampleData`, action `Employee_LoadSampleData`, schedule "WhenPublished", timeout 20 minutes.
  - [x] 3.6 Layout pass on both new flows, as `Lambdas/012-t3-layout.cs`, using `examples/LayoutActionFlow.cs`: the branch-aware walk, no two nodes in one cell, no forward edge pointing up.
  - [x] 3.7 `getValidationMessages`. No Errors before the merge.
  - [x] 3.8 Scope check against rows E4 to E6.
  - [x] 3.9 `omlMerge`. Look for: two server actions, one Timer, nothing else.
  - [x] 3.10 `endOmlEditSession`. Model snapshot, after, and the diff. Write `Reports/modeldiff/task3-notes.md`.
  - [x] 3.11 Read-back checks for AC-06: `getServerAction` for E5 shows exactly 20 calls with the 20 Emails and IsActive values of the Sample data table, 3 of them false (Maya Petrov, Hugo Brandt, Quinn Abara), Alice Anderson true. `getServerAction` for E4 shows the aggregate and the If. `getTimers` shows schedule "WhenPublished". I write the counts in `Reports/check-ac06-readback.md`.
  - [x] 3.12 No publish in this task.
  - _Requirements: AC-06_

- [x] 4. Publish 1 of EmployeeCatalog_CS, and the first data check
  - [x] 4.1 `getValidationMessages` on the live module: no Errors, no open edit session.
  - [x] 4.2 **Ask you.** On your yes, `omlPublish` for EmployeeCatalog_CS. If it answers `blocked`, you publish from Service Studio. Report `published`, `status` and `reason`.
  - [x] 4.3 M3, UI driver, Flow I (**new, not verified on macOS**): the Employee data view. Read the row count and the names with IsActive false. ss-vision-mcp can't right-click, so step 2 is `ss_menu list: true` and a look for a menu route to the entity's data (for example "View or Edit Data"). If there is none, I stop at once, with no second attempt, and you check by hand. Write the result to `Reports/check-ac06-data.md` and an ss-vision row. If the flow fails at a later step twice or a label is missing, I stop and you check by hand: the file says what to look for (20 rows, three inactive names). The Timer may need a minute to run, so I wait for idle before reading.
  - [x] 4.4 If the data view shows fewer than 20 rows, or none: **do not change any logic.** Ask you for M10 (check the Timer's status in Service Center) and wait for what you see. The personal environment may limit Timers.
  - _Requirements: AC-06_

- [x] 5. Add the dependency to EmployeeCatalog
  - [x] 5.1 M4, UI driver, Flow C. Layer check: an end-user module using a core module, the normal direction. No edit session may be open on EmployeeCatalog. Tick the Employee entity and the Staff role from EmployeeCatalog_CS. Apply. The tab becomes unsaved. Log M-4 and the row.
  - [x] 5.2 Confirm in the model before any edit session: `getDataModel` for EmployeeCatalog shows Employee as a referenced entity, `getRoleNames` lists Staff, `listOpenModules` still shows both modules. `omlRefreshReferences` is not needed, because EmployeeCatalog_CS was not changed since publish 1.
  - [x] 5.3 If Employee or Staff is not found, the driver reports "not found in EmployeeCatalog_CS, or not public", and I don't tick anything else. Check task 2 and publish 1 first.
  - _Requirements: AC-01 to AC-05_

- [x] 6. EmployeeCatalog: Employee_List and Employee_Detail (E7, E8)
  - [x] 6.1 Manual steps: M4 is done in task 5. Refresh references: none.
  - [x] 6.2 Write `Reports/modeldiff/scope-task6.txt` with `ui/screens/Employee_List` and `ui/screens/Employee_Detail`. Model snapshot, before.
  - [x] 6.3 Read `getScreenNames`, `getRoleNames`, `getDataModel`, `getValidationMessages` for EmployeeCatalog. Read `reference/reactive-ui-creation.md`, `reference/reactive-widget-api.md`, `reference/osui-verified-blocks.md`, `examples/AddListScreen.cs`, `examples/AddEditScreen.cs`, `examples/SetScreenAccess.cs`.
  - [x] 6.4 `startOmlEditSession`.
  - [x] 6.5 Two throw-probes, saved in `Lambdas/` like any lambda, before building. They save nothing:
    - `Lambdas/013-t6-probe-refs.cs`: how the referenced Employee entity and Staff role are reached (`eSpace.References.Named("EmployeeCatalog_CS")`), and whether a referenced role can be added to a new screen's `Roles`.
    - `Lambdas/014-t6-probe-table.cs`: whether a `TableRecords` widget can be created and bound to an aggregate. If either probe says no, I stop and report, with the alternative I'd propose. I don't swap in a list on my own.
  - [x] 6.6 Apply, small lambdas, read back each with `getScreen`:
    - `Lambdas/015-t6-screen-employee-list.cs`: E7, the screen, the SearchText variable, the aggregate GetEmployees with the filter from design.md "How the elements work", and the screen role (Registered removed, Staff added). Read back the aggregate name.
    - `Lambdas/016-t6-list-widgets.cs`: the search Input bound to SearchText, the table with FirstName, LastName, JobTitle and Email, and the link in the FirstName cell to Employee_Detail with EmployeeId set to the row's Employee.Id.
    - `Lambdas/017-t6-screen-employee-detail.cs`: E8, the screen, input EmployeeId, aggregate GetEmployeeById with filter `Employee.Id = EmployeeId`, MaxRecords 1, the five fields, and the screen role.
  - [x] 6.7 Layout pass: none expected, because a screen with no screen action has no new action flow. If a screen action was needed (see Risks, "Search refresh"), it gets a layout pass first.
  - [x] 6.8 `getValidationMessages`. No Errors before the merge. Warnings are listed in the notes.
  - [x] 6.9 Scope check against rows E7 and E8.
  - [x] 6.10 `omlMerge`. Look for: two screens with Staff as the only role, and nothing else.
  - [x] 6.11 `endOmlEditSession`. Model snapshot, after, and the diff. Write `Reports/modeldiff/task6-notes.md`.
  - [x] 6.12 Read-back checks: `getScreen` for both screens shows the four columns and the link, the aggregate filters, the role gate, and the Employee_Detail input. I write them in `Reports/check-readback-task6.md`.
  - [x] 6.13 M5, UI driver, Flow H: show Employee_List in the editor. **Cmd+F search not verified on macOS.** If nothing opens, report it and stay with the model answer. Log M-5 and the row.
  - [x] 6.14 M6, UI driver, Flow C, Remove Unused Dependencies, consent twice: I ask you before the driver starts, and you say yes again after the driver lists what would be removed. **Not verified on macOS.** If the dialog does not match, the driver describes it and stops. After it, `getValidationMessages` and `getDataModel` confirm that Employee, Staff and the two screens still resolve. Log M-6 and the row. This change is not in the after-snapshot, so I write it in the notes. The driver does not publish.
  - _Requirements: AC-01 to AC-05_

- [x] 7. Publish 2 of EmployeeCatalog, the Staff test user, and the Browser checks
  - [x] 7.1 `getValidationMessages` on the live module: no Errors, no open edit session.
  - [x] 7.2 **Ask you.** On your yes, `omlPublish` for EmployeeCatalog (`blocked` means you publish from Service Studio).
  - [x] 7.3 M7, me: create a Staff test user in the Users app and give it the Staff role. I wait for you to say it is done, before any Browser check. I write no real name or email. Log M-7.
  - [x] 7.4 Browser checks, done by Claude in Chrome, outside Kiro. Claude in Chrome writes `Reports/check-browser.md`. **When task 7 reaches this step I stop and tell you the checks are ready to run, with the app's URL path (no host name): `/EmployeeCatalog/Employee_List`.** I don't run them and I don't write the file. When you say it exists, I read it and compare it with the ACs. The checks tell Claude in Chrome to wait until loading has settled before reading a result, because an empty table and a loading table look the same, and to save screenshots in `Reports/screenshots/<date>-<check>/`, numbered:
    - AC-01: open Employee_List signed in as the Staff user. Four columns, 17 rows, Alice Anderson with her title and email.
    - AC-02: enter "Alice" and press Tab: one row, Alice Anderson. Enter "alice": the same one row.
    - AC-03: no row for Maya Petrov, Hugo Brandt or Quinn Abara, and 17 rows.
    - AC-04: open Alice Anderson: Alice, Anderson, alice.anderson@example.com, Software Engineer, True.
    - AC-05: enter "Zzyzx" and press Tab: no rows.
    - AC-06, browser part: 17 rows including Alice Anderson.
  - [x] 7.5 If `Reports/check-browser.md` (written by Claude in Chrome) says Employee_List is empty, I do not assume the logic is wrong. First check the data view (M3 again, which may be a hand check, see 4.3) and ask you for M10, the Timer's status in Service Center.
  - _Requirements: AC-01 to AC-06_

- [x] 8. Publish 3 of EmployeeCatalog_CS: the AC-06 duplicate check
  - [x] 8.1 **Ask you.** On your yes, `omlPublish` for EmployeeCatalog_CS a second time, with no change to the module. If it answers `blocked`, you publish from Service Studio. If the publish does nothing, or the Timer does not run, I stop and ask you. I don't add a change to the module to force it.
  - [x] 8.2 M8, UI driver, Flow I again: the Employee data view shows 20 rows, with Maya Petrov, Hugo Brandt and Quinn Abara at IsActive false, and no extra rows. Write `Reports/check-ac06-data.md` and a row. If step 2 finds no menu route (no right-click in ss-vision-mcp), or the flow fails, you check by hand.
  - [x] 8.3 AC-06 is closed when: the read-back (task 3), the first data check (task 4), the browser part (task 7) and this check all pass. I report which of them ran by the UI driver and which you did by hand.
  - _Requirements: AC-06_

- [ ] 9. Wrap-up
  - [x] 9.1 Update `Reports/baseline.md` from read tools only, with no edit session open: `listOpenModules`, `getDataModel`, `getActionNames`, `getScreenNames`, `getRoleNames`, `getTimers`, `getValidationMessages` for both modules. Names and counts, no model code.
  - [x] 9.2 Fill the `Reports/ss-vision-log.md` summary: flows run, flows that needed you, total Allow dialogs, total UI time. Check that every M-n in `Reports/interventions.md` has a row in the log, and the other way round.
  - [x] 9.3 M9, UI driver, Flow E: close the tabs of EmployeeCatalog and EmployeeCatalog_CS. Ask you before closing a tab with unsaved changes (Save writes a local file, and Don't Save throws changes away). Log M-9.
  - [x] 9.4 Report: ACs passed and how each was checked, the three publishes, the interventions and platform problems, and the UI flows that were not verified before and what happened to each. **Carry forward as the one unproven check: AC-01 signed in as the Staff test user.** The Browser re-run stayed on the environment owner's account, so AC-01 is proven for content (4 columns, 17 rows, Alice's row) and not for Staff-only access. Also report: the data checks M3 and M8 are done by hand because ss-vision-mcp has no menu route to entity data (M8 confirmed by the user); the extra publish of EmployeeCatalog for I-1; the theme property reorder on every EmployeeCatalog merge; P-4 (Outdated Consumer, EmployeeCatalog left as is, refresh planned for the Add Department change spec).
  - _Requirements: all_
