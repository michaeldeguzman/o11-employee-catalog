# ss-vision-mcp 0.1.22 test against the 10 Dec findings

Environment: `<env>` (Development, personal). Service Studio 11.55.100, MCP contract 2.
No Service Studio MCP edit session, no publish. Host names are redacted.
Skill read first: `~/.kiro/skills/servicestudio-ui-macos/SKILL.md`.

## Test 0: Start state

- `ss_state` (before): `connected: true`, `environment.allowed: true`, stage Development, `session_approval: "not needed: trusted environment (SS_TRUSTED_ENVS)"`, `busy: false`, `dialog: null`.
  Tabs: Forge (browser), Development environment (active). No module tabs open.
- `ss_switch_tab` is in the ss-vision tool list: yes (tool schema: `module` string).
- Setup, not part of the test: no module tab was open, so I opened both modules with the Service Studio MCP `openModule` (status `opened` for each; no edit session started). `ss_state` after: tabs Forge, environment, `EmployeeCatalog_CS (EmployeeCatalogO11)`, `EmployeeCatalog (EmployeeCatalogO11)`.
- Reference baseline for test 4d, taken with `getDataModel` (`includeJson: "Never"`) on EmployeeCatalog before any UI change. 16 referenced elements:
  - (System): Activity, Espace, Group, Process, Role, RuntimeKind, Sent_Email, Tenant, User
  - OutSystemsUI: BreakColumns, Color, GutterSize, SideMenuBehavior, Space
  - OutSystemsCharts: HighchartModules
  - EmployeeCatalog_CS: Employee

Result: PASS

## Test 1: Tab switching (fix 1)

| Step | Call | Tool result | Expected | Result |
|---|---|---|---|---|
| 1a | `ss_switch_tab module: EmployeeCatalog_CS` | `{"active":true,"checked_by":"accessibility","clicked":true,"module":"EmployeeCatalog_CS","tab":"EmployeeCatalog_CS (EmployeeCatalogO11)","x":549,"y":48}`. `ss_state` after: `active_module.module: "EmployeeCatalog_CS"`, tab active | `active: true`, ss_state agrees | PASS |
| 1b | `ss_switch_tab module: EmployeeCatalog` | `{"active":true,"checked_by":"accessibility","clicked":true,"module":"EmployeeCatalog","tab":"EmployeeCatalog (EmployeeCatalogO11)","x":781,"y":48}` | `active: true` | PASS |
| 1c | `ss_switch_tab module: EmployeeCatalog` (again) | `{"active":true,"already_active":true,"module":"EmployeeCatalog","tab":"EmployeeCatalog (EmployeeCatalogO11)"}` | `already_active: true` | PASS |
| 1d | `ss_switch_tab module: Employee` | Error: `No open module tab named 'Employee'. Open module tabs: EmployeeCatalog_CS, EmployeeCatalog.` `ss_state` after: EmployeeCatalog still the active tab | Error listing open module tabs, no click | PASS |
| 1e | `ss_click_text text: "* EmployeeCatalog_CS (EmployeeCatalogO11)" dry_run: true` | `{"dry_run":true,"match":"module_tab","target":{"kind":"module","text":"EmployeeCatalog_CS (EmployeeCatalogO11)"},"x":549,"y":48}` | `match: module_tab`, target the EmployeeCatalog_CS tab | PASS |

Notes: the `x` of 1a (549) and 1e (549) agree, and both point at the EmployeeCatalog_CS tab. The 1e text carried the `*` prefix, as on the 08:28:42 UTC failure, and it matched the right tab by name. The tab was not unsaved at the time, so this run does not show that the `*` is ignored when a tab is actually marked unsaved. 1e was a dry run, so it did not click.

Result: PASS (5 of 5)

## Test 2: Forge row (fix 2), on EmployeeCatalog

| Step | Call | Tool result | Result |
|---|---|---|---|
| 2a | `ss_menu path: "Module > Manage Dependencies"` | `{"pressed":"Module > Manage Dependencies...","shortcut":"cmd+d"}` | PASS |
| 2a | `ss_wait_for text: "Manage Dependencies"` | `done: true`, match exact, waited 0.2 s | PASS |
| 2a | `ss_wait_for until: "idle"` | `done: true`, waited 0.2 s | PASS |
| 2b | `ss_click_text "Search modules"` | clicked, match exact, target `Q Search modules` at (539, 329.8) | PASS |
| 2b | `ss_type "EmployeeCatalog_CS"` | `typed_chars: 18`, `clipboard_restored: true` | PASS |
| 2c | `ss_read` (before the dry run) | Three elements contain the name: `e4` `Q EmployeeCatalog_CS` (search box, `in_typed_field: true`, y 328.9); `e11` `EmployeeCatalog_CS` (producer row, x 540, y 371.9); `e13` `Search for "EmployeeCatalog_CS" in Forge` (y 388.8) | n/a |
| 2c | `ss_click_text text: "EmployeeCatalog_CS" dry_run: true` (no index) | `{"dry_run":true,"match":"exact","target":{"h":12,"id":"e11","text":"EmployeeCatalog_CS","w":126,"x":540,"y":371.9},"x":540,"y":371.9}` | PASS |
| 2d | `ss_click_text text: "EmployeeCatalog_CS"` (real) | clicked the same target `e11` at (540, 371.9) | PASS |
| 2d | `ss_read` | Right panel: `Entities` > `Database` > `Employee`, and `Roles` > `Staff`. Dialog footer shows `'EmployeeCatalog_CS'` | PASS |
| 2e | `ss_click_text "Cancel"`, `ss_wait_for text: "Manage Dependencies" until: "disappears"`, `ss_state` | Cancel clicked at (1201, 1205). Dialog gone, `unsaved: false` on EmployeeCatalog, no dialog | PASS |

Notes:
- 2c: the dry-run result has no `other_matches` field. Expected: the search box and the Forge link are filtered out of the match list, so nothing else matched. They are visible in the `ss_read` before it (search box `e4`, Forge link `e13`). The target is the producer row (e11), not the search box (e4) and not the Forge link (e13).
- 2e: nothing applied. The tab stayed `unsaved: false`.

Result: PASS (all steps). The missing `other_matches` field is expected (see note).

## Test 3: Remove Unused Dependencies (fix 3), skill flow only (redone)

First run (stale skill copy from 10 Dec 14:29): FAIL. Superseded. The skill was replaced with the 0.1.22 copy and re-read.

Checks against `~/.kiro/skills/servicestudio-ui-macos/SKILL.md` (header: "Skill version 0.1.22"):

| Check | Where | Found | Result |
|---|---|---|---|
| Remove unused, step 3 waits for the dialog title | "Remove unused dependencies", step 3 | ``ss_wait_for text: "Remove Unused Dependencies"`` (the dialog's title; it is not "Manage Dependencies"), then ``ss_wait_for until: "idle"`` | PASS |
| `ss_switch_tab` in the Tools table | Tools table | Row present, with "Not for switching module tabs: use `ss_switch_tab`" added to the `ss_click_text` row | PASS |
| `ss_switch_tab` in Flow C | Flow C step 1 | "If not, `ss_switch_tab module: <consumer>`" | PASS |
| `ss_switch_tab` in Flow D | Flow D step 2 | "`ss_switch_tab module: <name>`, then `ss_click_text "1-Click Publish"`" | PASS |
| `ss_switch_tab` in Flow H | Flow H step 2 | "`ss_switch_tab module: <name>`, then `ss_key cmd+f`" | PASS |

Also present: Flow B step 2 and the Refresh-the-module paragraph use `ss_switch_tab`. The flow now says Remove Unused removes at once, with a "Remove Unused Dependencies" dialog and a Close button (no Apply). The flow itself was not run.

Result: PASS (5 of 5)

## Test 4: Save Module (fix 4)

User approved the start in chat. User instructions: untick nothing (all 16 references are in use); tick one unused OutSystemsUI element; user presses Deny on the Save Allow dialog; Don't Save should be trusted on this environment.

### 4a: Make the tab unsaved

- `ss_switch_tab EmployeeCatalog`: `already_active: true`. `ss_menu "Module > Manage Dependencies"`: pressed (cmd+d). `ss_wait_for` title and idle: done.
- `ss_click_text "Search modules"`, `ss_type "OutSystemsUI"` (clear). Rows: `OutSystemsUI`, `OutSystemsUI_SGAssets`, `OutSystemsUIWeb`.
- `ss_click_text "OutSystemsUI" dry_run: true`: `match: exact`, target `e11` (520, 371.9), `other_matches: ["OutSystemsUIWeb","OutSystemsUI_SGAssets"]`. The target is the producer row, and `other_matches` is filled here because two real rows match. Real click on it.
- Deviation: selecting OutSystemsUI turned the right panel's "Modified or missing" filter on (the producer has modified elements: a description change from Version 2.30.0 to 3.0.0). The right tree was collapsed to one row. I could not use `ss_click_text "All"` (best match was "Refresh all"). I clicked `ss_click_text "Modified or missing" offset_x: -137`, checked first with a dry run that the target was (1040, 327.9), the right-hand "All" button. This is a filter click, which the skill says not to do hoping the screen changes. Here it was needed to see the whole tree, and the target was verified first.
- Right search "Orientation" showed `Client Actions > DeviceDetection > GetDeviceOrientation` and `Entities > Database > Orientation`.
- `ss_check text: "E Orientation"` (read): `state: "unticked"`.
- `ss_check text: "E Orientation" want: "ticked"`: `{"after":"ticked","state":"unticked","verified":true}` (state shown is the state before the click).
- `ss_click_text "Apply"`, `ss_wait_for ... disappears`: done. `ss_state`: `active_module.unsaved: true`, tab label `* EmployeeCatalog (EmployeeCatalogO11)`.
- MCP read `getDataModel` (includeJson Never): 17 references. The 16 from the baseline plus `OutSystemsUI/Orientation` (static entity).

Element ticked: OutSystemsUI static entity `Orientation`.

Result: PASS

### 4b: Close, Save, Save Module panel, Allow dialog

- `ss_close_tab module: EmployeeCatalog`: `prompt: true`, options `["Save","Don't Save"]`, prompt text "Do you want to save the changes to the 'EmployeeCatalog' module before closing it?".
- `ss_click_text "Save"` (prompt): clicked `e3` at (897, 725.2), `other_matches: ["Don't Save", ...]`.
- `ss_read`: dialog `Save Module`, Save As `EmployeeCatalog.oml`, Where `Downloads`, format "OutSystems Model Language".
- Before the click, no `~/Downloads/EmployeeCatalog.oml` existed (other files with that prefix existed).
- Told the user to press Deny, then `ss_click_text "Save"` in the panel. Tool result: `{"clicked":true,"confirmed_by_user":true,"local_file_saved":true,"match":"exact","other_matches":["Save As:","Save Module"],"target":{"id":"e10","text":"Save","x":985,"y":793.1}}`.
- After: `~/Downloads/EmployeeCatalog.oml` exists, 430105 bytes, written 13:51 UTC. `ss_state`: the EmployeeCatalog tab is gone.

Expected: Allow dialog, Deny, "Not clicked", no file. Got: `confirmed_by_user: true`, `local_file_saved: true`, file written, tab closed.

Correction from the user: the audit log shows this Save call waited 19.98 s and returned `confirmed_by_user: true`, which the server sets only after the Allow button. So the Allow dialog appeared and Allow was pressed (not Deny). Server behaviour confirmed: the Save in a Save Module panel shows the Allow dialog even though the environment is in `SS_TRUSTED_ACTIONS`. The Deny path (`Not clicked`, no file) was not tested in this run. The user keeps and deletes `~/Downloads/EmployeeCatalog.oml` themselves.

Result: PASS for the server (Allow dialog shown despite `SS_TRUSTED_ACTIONS`). Deny path: NOT TESTED (re-run below).

### 4c: Cancel the panel, close again with Don't Save

Not run. The Save click in 4b already wrote the file and closed the tab, so there was no panel to cancel and no tab to close with Don't Save. The `confirmation_skipped` result for Don't Save is untested.

Result: NOT RUN (blocked by the 4b outcome)

### 4d: Reopen and compare references

- `openModule` (EmployeeCatalog): `status: "opened"`, new tab.
- MCP `getDataModel` (includeJson Never) on the new tab: 16 references, the same list as the baseline. `OutSystemsUI/Orientation` is not present.
- `ss_state`: both module tabs open, no unsaved marker, no dialog.

Result: PASS. The server version was never changed (closing after Save does not publish). The throwaway reference lives only in the local file `~/Downloads/EmployeeCatalog.oml`.

## Summary

| Test | Result |
|---|---|
| 0 State and tool list | PASS |
| 1 Tab switching (1a to 1e) | PASS |
| 2 Forge row (2a to 2e) | PASS |
| 3 Remove Unused flow (redone on the 0.1.22 skill) | PASS |
| 4a Make the tab unsaved | PASS |
| 4b Save Module Allow dialog | PASS for the server (Allow dialog shown despite `SS_TRUSTED_ACTIONS`); Deny not tested in this run |
| 4c Don't Save, `confirmation_skipped` | NOT RUN |
| 4d Reopen and compare references | PASS |

Leftovers: local file `~/Downloads/EmployeeCatalog.oml` (left in place; the user deletes it). Both modules are open in tabs (opened by me with `openModule`). Nothing published, no edit session.

## New finding: `ss_click_text "All"` matches "Refresh all"

In 4a, `ss_click_text text: "All" dry_run: true` returned `{"dry_run":true,"match":"contains","target":{"id":"e20","text":"Refresh all","x":1103,"y":1204}}`. The two "All" filter buttons are `in_typed_field` and are not counted, so the only candidate was "Refresh all" (contains match). A real click would have run Refresh all on every producer, and Refresh all has no Allow dialog. Risk: a short label like "All" can hit a destructive button in the same dialog. Suggested fix: a `contains` match on a label of 3 characters or fewer should not be accepted, or `Refresh all` should need confirmation. I did not click it; I used a dry run first and switched to an offset click.

## Re-run of 4b (Deny) and 4c

User approved each Allow-dialog step in chat. The user's earlier audit-log reading is the source for "confirmed_by_user is set only after Allow".

### Step 1: tick Orientation again

Same path as 4a: `ss_switch_tab`, Manage Dependencies, OutSystemsUI producer row (dry run `match: exact`, `other_matches` listed), right-hand "All" by offset click (dry run first), `ss_check "E Orientation" want: "ticked"` gave `verified: true`, Apply, dialog gone. `ss_state`: `unsaved: true`. Result: PASS.

### Step 2: Save Module panel, Deny

- `ss_close_tab module: EmployeeCatalog`: `prompt: true`. `ss_click_text "Save"` (prompt): clicked. `ss_read`: Save Module panel, `EmployeeCatalog.oml`, Downloads.
- Before the click: `~/Downloads/EmployeeCatalog.oml` 430105 bytes, mtime 2026-12-11 00:51:42 (from the first run).
- User told to press Deny. `ss_click_text "Save"` in the panel returned: `{"clicked":true,"confirmed_by_user":true,"local_file_saved":true,"match":"exact","other_matches":["Save As:","Save Module"],"target":{"id":"e10","text":"Save","x":985,"y":793.1}}`.
- After the click: the file is unchanged (430105 bytes, mtime 00:51:42). `ss_state`: the tab and an unnamed dialog are still open. `ss_read` of that dialog: macOS sheet `"EmployeeCatalog.oml" already exists. Do you want to replace it?` with Cancel and Replace.
- I did not click Replace. I clicked Cancel on the sheet (back to the Save Module panel), then Cancel on the panel. `ss_state`: no dialog, tab still open and unsaved.

Expected: "Not clicked", no new file. Got: `confirmed_by_user: true` and `local_file_saved: true`, but no file was written because the replace sheet came first.

Findings:
1. The result did not say "Not clicked". `confirmed_by_user: true` came back. The user's audit log shows this Save call took 6.3 s and returned `confirmed_by_user: true`, so Allow was pressed on the macOS dialog (Deny is the left button). The user will confirm which button was pressed. 4b-Deny is recorded as not yet proven.
2. `local_file_saved: true` is wrong when the replace sheet appears: the tool reports the file saved before macOS wrote it, and nothing was written. The flag should be set only after the file exists, and the tool should report the replace sheet.
3. The Save Module panel's default name `EmployeeCatalog.oml` collides with an existing file in Downloads, which adds a second dialog (the replace sheet) that the skill does not mention.
4. The replace sheet's "Replace" button overwrites a local file and is not guarded by the server: no Allow dialog, and `ss_click_text` would click it like any other button. I clicked Cancel, not Replace.

Result: Deny path NOT PROVEN. No new file written; `~/Downloads/EmployeeCatalog.oml` is unchanged.

### Step 3: Don't Save

- `ss_close_tab module: EmployeeCatalog`: `prompt: true`, options `["Save","Don't Save"]`.
- User approved in chat. `ss_click_text "Don't Save"`: `{"clicked":true,"confirmation_skipped":"trusted action on <env> (SS_TRUSTED_ACTIONS)","match":"exact","target":{"id":"e4","text":"Don't Save","x":992,"y":725.2}}`. No Allow dialog was reported.
- `ss_state`: the EmployeeCatalog tab is gone, no dialog. Active tab is EmployeeCatalog_CS.

Expected: no Allow dialog and `confirmation_skipped`. Got both.

Result: PASS

### Step 4: Reopen and compare

- `openModule` (EmployeeCatalog): `status: "opened"`.
- MCP `getDataModel` (includeJson Never) on the new tab: 16 references, the same list as the baseline. `OutSystemsUI/Orientation` is not present.
- `~/Downloads/EmployeeCatalog.oml` still 430105 bytes, mtime 2026-12-11 00:51:42 (left for the user to delete).

Result: PASS

## Final summary (after the re-run)

| Test | Result |
|---|---|
| 0 State and tool list | PASS |
| 1 Tab switching | PASS |
| 2 Forge row | PASS |
| 3 Remove Unused flow (0.1.22 skill) | PASS |
| 4a Make the tab unsaved (twice) | PASS |
| 4b Save Allow dialog | PASS for the server (dialog shown despite `SS_TRUSTED_ACTIONS`) |
| 4b Deny path | NOT PROVEN |
| 4c Don't Save with `confirmation_skipped` | PASS |
| 4d Reopen, 16 references | PASS (twice) |

Open findings: `ss_click_text "All"` matches "Refresh all"; `local_file_saved: true` set before the file exists; replace sheet not mentioned in the skill and its Replace button not guarded; Deny path untested.
Leftovers: `~/Downloads/EmployeeCatalog.oml` (the user deletes it). Both modules open in tabs. Nothing published, no edit session.
