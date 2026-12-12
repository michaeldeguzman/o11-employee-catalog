# AC-06 data check: Employee data after publish 1 (task 4.3)
Status: **checked by hand** by the user, after publish 1. The UI driver found no menu route to the entity's data (M-3), so the data view was not read by the driver.

Publish 1 of EmployeeCatalog_CS: `published: true`, `status: success`, messages Uploading, Compiling, Deploying, Done (2026-12-10, about 06:31 UTC). The module has the Timer `Timer_LoadSampleData` with schedule "When Published".

## What to check (in Service Studio, EmployeeCatalog_CS, Data tab, entity Employee, "View Data" or "Edit data while developing")
- 20 rows.
- IsActive is false for exactly three: Maya Petrov, Hugo Brandt, Quinn Abara.
- Alice Anderson is there with IsActive true, email alice.anderson@example.com.
- Do not edit any row.

The Timer may need a minute or more after the publish to run. If the view shows fewer than 20 rows or none, wait a minute and refresh once before reporting. If it still shows fewer than 20, do not change any logic: the next step is M10 (the Timer's status in Service Center, module EmployeeCatalog_CS, Timers).

## Result
Checked by hand (not by the UI driver), reported by the user after publish 1:
- 20 rows.
- IsActive false for exactly Maya Petrov, Hugo Brandt and Quinn Abara.
- Alice Anderson true.
- Nothing edited.

Pass. This also shows the Timer ran after the publish and the load created all 20 rows. M10 was not needed, and no logic was changed.


# AC-06 duplicate check after publish 3 (task 8.2)
Status: **checked by hand** by the user, after publish 3, with real values. (An earlier version of this file recorded a result from a message that was an unfilled template. It was reverted, and the result below is from the user's later message.) The UI driver found no menu route to the entity's data (M-8, same as M-3), so the data view was not read by the driver.

Publish 3 of EmployeeCatalog_CS (the second of the service module, with no change to it): `published: true`, `status: success`, messages Uploading, Compiling, Deploying, Outdated Consumer, Done (2026-12-10, about 08:30 UTC). The Timer `Timer_LoadSampleData` has the schedule "When Published", so it should have run again, and Employee_CreateIfMissing should have found all 20 Emails and created nothing.

## What to check (in Service Studio, EmployeeCatalog_CS, Data tab, entity Employee, "View Data" or "Edit data while developing")
- **Close the Employee Data grid that is already open and open it again.** The one open now was opened after publish 1 and may show data from before this publish.
- 20 rows, not 40.
- IsActive false for exactly three: Maya Petrov, Hugo Brandt, Quinn Abara.
- Do not edit any row.

If the view shows more than 20 rows, the duplicate protection failed: stop and tell me, and do not change anything. If it shows 20, AC-06 holds for a repeat publish. This does not prove the Timer ran on this publish, only that a run, if any, added nothing. If you want proof it ran, Service Center (module EmployeeCatalog_CS, Timers) shows its last run (M10).

## Result
Checked by hand (not by the UI driver), reported by the user in a message with the values filled in:
- 20 rows.
- IsActive false for exactly Maya Petrov, Hugo Brandt and Quinn Abara.
- Service Center: `Timer_LoadSampleData` last ran at 2026-12-10 08:29:57 UTC.

Timing, by my own comparison: publish 1 of EmployeeCatalog_CS was uploaded at 06:31 UTC and my M-8 started at 08:30:19 UTC, straight after publish 3 returned. A run at 08:29:57 is about two hours after publish 1 and 22 seconds before M-8, so it is the run of publish 3. (This was first an inference from the recorded times. It is confirmed: when the EmployeeCatalog_CS tab was closed in task 9.3, Service Studio's status bar showed "EmployeeCatalog_CS uploaded at 7:29 PM" in the user's local time, which is 08:29 UTC, the upload of publish 3. The Timer's 08:29:57 run follows it.)

So the load ran again after publish 3 and added nothing: still 20 rows, not 40. Pass. M10 was not needed.

## AC-06 status: closed
AC-06 is closed on the user's confirmation. How each part was checked:

| Part | Check | Done by | State |
|---|---|---|---|
| Read-back before the first publish: 20 calls, 3 inactive, Alice true (`Reports/check-ac06-readback.md`) | Read-back | Kiro, through the Service Studio MCP | Pass |
| Data after publish 1: 20 rows, 3 inactive names (M-3) | Data view | The user by hand. The UI driver found no menu route to the data. | Pass |
| Browser part: 17 rows including Alice Anderson (`Reports/check-browser.md`) | Browser | Claude in Chrome, outside Kiro | Pass |
| Data after publish 3: still 20 rows, the same 3 inactive names, Timer ran at 08:29:57 UTC after the publish (M-8) | Data view and Service Center | The user by hand | Pass |

The one thing AC-06 does not prove: a test that the database rejects a duplicate Email. It is not in this spec.
