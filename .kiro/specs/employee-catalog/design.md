# Design Document
> Changed later by the Add Department spec, `.kiro/specs/employee-catalog-department/`: the action Employee_CreateIfMissing is now Employee_CreateOrUpdate, and Employee_List and Employee_Detail gained the Department. This file keeps the first build as written.

## Overview

EmployeeCatalog_CS (Service module, Core layer) holds the Employee entity with a unique index on Email, the Staff role, and the Sample_Data_Load. The load is a server action that creates each of the 20 sample employees only if no Employee has that Email, and a Timer with the schedule "When Published" runs it after each publish. EmployeeCatalog (Reactive Web, End-user layer) reads Employee from EmployeeCatalog_CS and has two screens, Employee_List and Employee_Detail, open to the Staff role only. The Service Studio steps the MCP can't do (create the application and modules, add the dependency, show an element, remove unused dependencies, the Employee data view, close the tabs) are done by the ss-vision-mcp UI driver. Creating the Staff test user in the Users app is done by me.

Environment: <env>, the personal development environment. MCP contract 2 (Service Studio 11.55.100). The skill is written for contract 3, so `reference/contracts.md` applies to every write. For this build that changes only one thing: reads and the merge can return the default of a secret site property, and this build has no site properties.

Docs: outsystems-docs MCP, source "o11", synced 2026-10-28T09:05:12Z (see requirements.md, Research notes).

## Placement

| Change | Module | Layer | Why here |
|---|---|---|---|
| Employee entity, unique index on Email | EmployeeCatalog_CS | Core | The business concept and its rules live in the `_CS` module. The entity is Public and exposes read-only, so no consumer can write to it. |
| Staff role | EmployeeCatalog_CS | Core | You asked for it here. It is Public so EmployeeCatalog can use it on its screens. |
| Sample_Data_Load (two server actions) and its Timer | EmployeeCatalog_CS | Core | The module loads its own data and is the only module that writes Employee. The actions are not Public, because no other module calls them. |
| Employee_List, Employee_Detail | EmployeeCatalog | End-user | Screens for one group of users, no reusable services. |
| Dependency on Employee and Staff | EmployeeCatalog to EmployeeCatalog_CS | End-user to Core | Allowed direction. A strong reference to the entity and the role. No reference goes the other way. |

## Element plan

One row per element. "Example" paths are in `~/.kiro/skills/servicestudio-mcp-oml/`. The Model API has no example for an index, so the Data interfaces in `docs/` are the source for E2.

| # | Task | Element (kind/name) | Create or change | Example to lift | Verify with | ACs |
|---|---|---|---|---|---|---|
| E1 | 2 | entity/Employee in EmployeeCatalog_CS: Id (Long Integer, auto number, identifier), FirstName (Text 50), LastName (Text 50), Email (Email 250, mandatory), JobTitle (Text 100), IsActive (Boolean). Public, Expose Read-Only | Create | `examples/AddServerEntity.cs`, `reference/patterns-by-element.md` § "Creating an entity from scratch" | `getDataModel` | AC-01 to AC-06 |
| E2 | 2 | index/UQ_Employee_Email on Employee.Email, Unique | Create | `docs/OutSystems.Model.Data.Generated.cs` (`CreateIndex`, `Unique`, `AddAttribute`) | `getDataModel`, else `getSerializedObjectByNameAndType` | AC-06 |
| E3 | 2 | role/Staff in EmployeeCatalog_CS, Public | Create | `examples/SetScreenAccess.cs` (`CreateRole`), `IAppRole.Public` | `getRole`, `getRoleNames` | AC-01 to AC-05 |
| E4 | 3 | server action/Employee_CreateIfMissing (inputs FirstName, LastName, Email, JobTitle, IsActive). Reads Employee by Email with an aggregate named FindEmployeeByEmail, and calls CreateEmployee only if the result is empty | Create | `examples/AddServerActionWithAggregate.cs`, `examples/AddParameter.cs`, `examples/AddServerActionCreateOrUpdate.cs` | `getServerAction` | AC-06 |
| E5 | 3 | server action/Employee_LoadSampleData. 20 Execute Action nodes of E4, one per row of the Sample data table in requirements.md, in table order | Create | `examples/AddServerActionCreateOrUpdate.cs` (Execute Action node), `examples/LayoutActionFlow.cs` | `getServerAction` | AC-06 |
| E6 | 3 | timer/Timer_LoadSampleData: action E5, Schedule "WhenPublished", timeout 20 minutes | Create | `examples/AddTimer.cs` | `getTimers` | AC-06 |
| E7 | 6 | screen/Employee_List in EmployeeCatalog: local variable SearchText, aggregate GetEmployees over Employee, an Input bound to SearchText, a table with FirstName, LastName, JobTitle, Email, and a link to Employee_Detail on each row. Screen role: Staff only | Create | `examples/AddListScreen.cs`, `reference/reactive-ui-creation.md`, `reference/reactive-widget-api.md` | `getScreen` | AC-01 to AC-05 |
| E8 | 6 | screen/Employee_Detail in EmployeeCatalog: input EmployeeId (Employee Identifier), aggregate GetEmployeeById, shows FirstName, LastName, Email, JobTitle, IsActive. Screen role: Staff only | Create | `examples/AddEditScreen.cs`, `examples/SetScreenAccess.cs` | `getScreen` | AC-04 |
| E9 | 5 | reference: Employee (entity) and Staff (role) from EmployeeCatalog_CS into EmployeeCatalog | Create (manual M4) | none, the MCP can't add dependencies (skill § 8) | `getDataModel`, `getRoleNames`, `listOpenModules` | AC-01 to AC-05 |

Existing elements that change: none. Both modules are new. Task 6 does not change the Index, Login or InvalidPermissions screens that the Reactive module template creates, and `getReferrers` is not needed for any row.

### How the elements work

- **Sample_Data_Load key (E1, E2, E4).** An employee is created only if no Employee has that Email. Email is mandatory and has a unique index, so the key is also enforced by the database. FindEmployeeByEmail is an aggregate with the filter `Employee.Email = Email` and MaxRecords 1. I use an aggregate and not the entity action that a unique index may generate (`GetEmployeeByEmail`), because a generated name that is already taken is silently suffixed (skill § "Silent renames").
- **No duplicates on a repeat publish (E5, E6).** The Timer runs after every publish. A second run finds all 20 Emails and creates nothing, so the count stays at 20.
- **Search (E7).** The aggregate filter is `Employee.IsActive and (SearchText = "" or ToUpper(Employee.FirstName) like "%" + ToUpper(SearchText) + "%" or ToUpper(Employee.LastName) like "%" + ToUpper(SearchText) + "%")`. This is "contains, ignoring case" for AC-02 and does not depend on the database collation. An empty SearchText shows all 17 active employees, which is AC-01 and AC-03. A search that matches nothing shows no rows, which is AC-05. The aggregate runs again when SearchText changes, so the screen needs no screen action and no new flow.
- **Row to detail (E7, E8).** The FirstName cell is a link to Employee_Detail with EmployeeId set to the row's Employee.Id.
- **Access (E3, E7, E8).** A new screen starts with Registered and every app role. Both screens get Registered removed and Staff added, so a user without Staff lands on InvalidPermissions. Roles are not in any AC, so this is only checked while I build, with `getScreen`.
- **Sign-in.** The Browser checks open the screen by its address. I don't change the template's Index screen or the app's default screen (the Model API can't set it).

## Manual steps

Every UI step uses the `servicestudio-ui-macos` skill, follows `#service-studio-ui`, and is logged as M-n in `Reports/interventions.md` and as a row in `Reports/ss-vision-log.md`, with the flow, result, duration, Allow dialogs shown, and anything that needed me. Neither file gets the host name. A UI step never runs while an edit session is open on that module.

| # | Task | Step in Service Studio | Why the MCP can't | Done by |
|---|---|---|---|---|
| M1 | 1 | Create the application EmployeeCatalogO11 (Reactive Web App) with its first module EmployeeCatalog (Reactive Web). Flow F, consent gate: I show you the exact summary and wait for your yes. The wizard pre-fills the module name with the application name, so the module name is changed to EmployeeCatalog | The MCP can't create applications or modules | UI driver |
| M2 | 1 | Add the module EmployeeCatalog_CS (type Service) to EmployeeCatalogO11. Flow F, consent gate | Same | UI driver |
| M3 | 4 | Employee data view, after the first publish: open the Employee data of EmployeeCatalog_CS in Service Studio, read the row count and the names with IsActive false. Flow I below. **Not verified on macOS, and not in the skill.** ss-vision-mcp can't right-click, so the flow needs a menu route to the data (`ss_menu list: true`). If there is none, or it fails, I stop and you check by hand | The MCP reads the model, not the data | UI driver |
| M4 | 5 | Add EmployeeCatalog_CS to EmployeeCatalog as a dependency, ticking the Employee entity and the Staff role. Flow C. It lists only published public elements, so task 4 publishes EmployeeCatalog_CS first | The MCP can't add dependencies | UI driver |
| M5 | 6 | Show Employee_List in the editor. Flow H, only to let you see it. **Cmd+F search not verified on macOS** | Only the UI shows the editor | UI driver |
| M6 | 6 | Remove unused dependencies from EmployeeCatalog. Flow C, consent: I ask you first, the driver shows what would be removed, and you say yes again before Apply. **Not verified on macOS.** The driver does not publish | The MCP route opens a separate merge review | UI driver |
| M7 | 7 | In the Users app, create a Staff test user and give it the Staff role. No real name or email in any report | The Users app is not Service Studio, and I don't handle credentials | me |
| M8 | 8 | Employee data view, after the second publish. Flow I again | Same as M3 | UI driver |
| M9 | 9 | Close the tabs of EmployeeCatalog and EmployeeCatalog_CS. Flow E. A tab with unsaved changes needs your Save or Don't Save, and the driver never chooses Don't Save | `closeModule` refuses tabs the MCP didn't open | UI driver |
| M10 | 4 or 8, only if needed | Check the Timer's status in Service Center (module EmployeeCatalog_CS, Timers). Only if the data view shows fewer than 20 rows, or Employee_List is empty after a publish | The MCP has no runtime view | me |

### Flow I: Employee data view (new, not in the skill)

The skill has no flow for this, so this is my proposal, built on Flow A, Flow H and the `ss_key` shortcuts. Docs: Service Studio can show and edit the data of a server entity that has an Identifier attribute ("Edit data while developing"). I did not verify the menu path in Service Studio 11.55.100.

1. `ss_state`. The active tab must be EmployeeCatalog_CS, and no edit session may be open on it.
2. `ss_key cmd+4` (Show Data), then `ss_click_text Employee` to select the entity. ss-vision-mcp can't right-click, and the Employee data view opens from the entity's context menu. So run `ss_menu list: true` and look for a menu route to the entity's data (for example "View or Edit Data"). If there is one, use it. If there isn't, stop at once and hand the data check to me. Do not try a second route and do not retry.
3. `ss_wait_for until: idle`, then `ss_read` the grid. Report the row count and the names of the rows with IsActive false. Do not edit any data. Do not type into the grid.
4. Close the data view without saving.
5. Stop and describe the screen when a label is missing or a dialog I didn't expect appears. After two failures at the same step after step 2, stop and ask me to check by hand.

Gap found: "no right-click in ss-vision-mcp". It is already recorded in `Reports/ss-vision-log.md` under "Gaps found", and the M3 and M8 rows there say whether the menu route existed.

## Merge and publish points

- **Task 2** ends with one merge. In Compare and Merge, look for: entity Employee with six attributes, Public and read-only; index UQ_Employee_Email, unique; role Staff, Public.
- **Task 3** ends with one merge. Look for: two server actions, one Timer with schedule "When Published", and no other change.
- **Task 6** ends with one merge. Look for: two screens, each with Staff as its only role, and nothing else in the module.
- **Publish 1**, task 4: EmployeeCatalog_CS, only on your yes. It comes before M4, because Manage Dependencies lists published public elements only.
- **Publish 2**, task 7: EmployeeCatalog, only on your yes.
- **Publish 3**, task 8: EmployeeCatalog_CS again, only on your yes, for the AC-06 duplicate check.
- `omlPublish` needs the write permission in the MCP Server dialog, and the project keeps the default setting. If it answers `blocked`, I tell you and you publish from Service Studio. I don't retry, and the UI driver never publishes.
- The UI driver also never accepts a Compare and Merge, answers the MCP connection prompt, or chooses Don't Save.

## Checks

The Browser checks are run by Claude in Chrome, outside Kiro, and Claude in Chrome writes `Reports/check-browser.md`. When task 7 reaches the Browser checks I stop and tell you they are ready to run, with the app's URL path (no host name): `/EmployeeCatalog/Employee_List`, and `/EmployeeCatalog/Employee_Detail` for the detail screen (opened from a row of the list). I don't run them and I don't write that file. When it exists, I read it and compare it with the ACs below.

| AC | Check | Proven by |
|---|---|---|
| AC-01 | Browser | Task 7: Employee_List shows the four columns and 17 rows, including Alice Anderson. While building, `getScreen` shows the four columns bound to GetEmployees and the IsActive filter. |
| AC-02 | Browser | Task 7: "Alice" and "alice" each show one row, Alice Anderson. While building, `getScreen` shows the filter text from "How the elements work". |
| AC-03 | Browser | Task 7: no row for Maya Petrov, Hugo Brandt or Quinn Abara, and 17 rows. The three exist with IsActive false: AC-06. |
| AC-04 | Browser | Task 7: Employee_Detail for Alice Anderson shows Alice, Anderson, alice.anderson@example.com, Software Engineer, True. |
| AC-05 | Browser | Task 7: "Zzyzx" shows no rows. |
| AC-06 | Read-back, then Browser | Task 3: `getServerAction` for E5 shows 20 calls with the Emails and IsActive values of the Sample data table, 3 with false, and Alice Anderson true. `getDataModel` shows the unique index and Email mandatory. `getTimers` shows schedule "WhenPublished". Task 4: M3 shows 20 rows and the 3 inactive names. Task 7: 17 rows in Employee_List. Task 8: after the second publish, M8 shows 20 rows again. |

What the second publish proves: the load adds nothing when every Email already exists, so the count stays at 20. The index is proven by the read-back, and the second publish also deploys the index on a table that already holds the 20 rows. A test that the database rejects a duplicate Email is not in this spec.

## Model diff

Each chain uses the o11-model-diff skill (`~/.kiro/skills/o11-model-diff`). Scope file per task, in `Reports/modeldiff/`, listing that task's E rows as snapshot paths:

| Task | Module | Scope file | Lines |
|---|---|---|---|
| 2 | EmployeeCatalog_CS | `scope-task2.txt` | `data/DataModel`, `security/roles/Staff` |
| 3 | EmployeeCatalog_CS | `scope-task3.txt` | `actions/server/Employee_CreateIfMissing`, `actions/server/Employee_LoadSampleData`, `logic/Timers` |
| 6 | EmployeeCatalog | `scope-task6.txt` | `ui/screens/Employee_List`, `ui/screens/Employee_Detail` |

- Task 1 changes no module (the modules are new and the probe saves nothing), and has no snapshot. Task 6's reference to the Employee entity and Staff role (E9) is made before its before-snapshot, so it is part of the baseline of task 6.
- Each snapshot opens its own MCP connection, so Service Studio asks me to approve it: two prompts per task, six in all. Run them with `/opt/homebrew/bin/python3.12` and the script at `~/.kiro/skills/o11-model-diff/scripts/o11snap.py`.
- Site property changes don't show in the diff. This build has none.
- I read only the diff report, never the snapshots or the patch.

## Service-module Timer probe

**Status: run in task 1 (steps 1.4 and 1.5), 2026-12-10.** The probe needs an open Service module with an edit session, so it ran after M-2 created EmployeeCatalog_CS.

The probe is a throw-probe. It saves nothing and the session pointer doesn't move, but it needs an edit session, which `startOmlEditSession` opens and `endOmlEditSession` closes (expect `discardedChanges: false`). Two lambdas, each saved in `Lambdas/` first:

```csharp
// Lambdas/001-t1-probe-timer.cs: can a Service module hold a Timer with the schedule "WhenPublished"?
eSpace => {
    var action = eSpace.CreateServerAction("ProbeTimerAction");
    var start = action.CreateNode<OutSystems.Model.Logic.Nodes.IStartNode>();
    var end = action.CreateNode<OutSystems.Model.Logic.Nodes.IEndNode>().ConnectedBelow(start);
    var timer = eSpace.CreateTimer("ProbeTimer");
    timer.Action = action;
    timer.Schedule = "WhenPublished";
    throw new Exception("PROBE:timers=" + eSpace.Timers.Count() + ";action=" + timer.Action.Name + ";schedule=" + timer.Schedule);
}
```

```csharp
// Lambdas/002-t1-probe-role.cs: can the Staff role be made Public through the Model API?
eSpace => {
    var role = eSpace.CreateRole("ProbeRole");
    role.Public = true;
    throw new Exception("PROBE:role=" + role.Name + ";public=" + role.Public);
}
```

How I read the result:
- `exceptionMessage` starts with `PROBE:`, and `validationMessages` has no Error about the Timer or the role: the answer is **yes**. I record it here and carry on.
- `validationMessages` has an Error that says a Service module can't hold a Timer, or `exceptionMessage` names a Timer or module-type problem: the answer is **no**. **I stop and ask you.** I don't move the load to another module without your answer.
- A compile error (`OML_TOOL_CODE_REJECTED`) or an empty result is my lambda, not an answer about Service modules. I fix the lambda or bisect with `PROBE:ok`. I don't count it as a no.

The second probe is my addition: it checks the one fact E3 depends on, that Staff can be made Public through the API. If it fails, making Staff Public becomes a manual step for you in Service Studio, and I ask you before adding it.

**Result (task 1, 2026-12-10):** both answers are **yes**. Each probe ran in one edit session on EmployeeCatalog_CS (moduleType Service). Nothing was saved or merged, and `endOmlEditSession` answered `discardedChanges: false`.

| Probe | Lambda file | `exceptionMessage` | `validationMessages` | `mutatedOmlPath` | Answer |
|---|---|---|---|---|---|
| Timer in a Service module | `Lambdas/001-t1-probe-timer.cs` | `PROBE:timers=1;action=ProbeTimerAction;schedule=WhenPublished` | none (0 Error, 0 Warning) | empty, as expected for a throw-probe | Yes: a Service module accepts a Timer with the schedule "WhenPublished" |
| Staff role can be Public | `Lambdas/002-t1-probe-role.cs` | `PROBE:role=ProbeRole;public=True` | none (0 Error, 0 Warning) | empty, as expected | Yes: `Public` can be set through the Model API, so E3 stays an API step |

What this does not prove: a throw-probe shows the API accepts the objects and TrueChange raises nothing on the working copy. It does not prove that the Timer survives the merge and publish, or that it runs after a publish. Task 3's read-back and task 4's data check cover that. The probe's own `ProbeTimerAction`, `ProbeTimer` and `ProbeRole` were never saved, so nothing needs to be removed.

## Risks

- **Service module and Timer.** The probe answered yes: a Service module accepts a Timer with the schedule "WhenPublished" (see "Service-module Timer probe", Result). The probe saved nothing, so task 4 proves the run: the Employee data view shows 20 rows after the first publish.
- **Personal environment and Timers.** A personal environment may limit Timers, so the load may not run after a publish. If Employee_List is empty or M3 shows fewer than 20 rows, check the Timer's status in Service Center (M10) before assuming the logic is wrong. A Timer can also be woken from Service Center ("Run Now"). That would show the logic works, but it does not prove the load runs after a publish, so I'd tell you which one was proven.
- **A second publish of an unchanged module.** Publishing a module with no change may do nothing, or may not wake the Timer. If the second publish does not run the load, I stop and ask you. I don't add a change to EmployeeCatalog_CS to force it.
- **Role access across modules.** Adding a role from another module to a screen's roles has no example in the skill. Task 6 reads how the referenced Staff role appears (`getRoleNames`) and probes `screen.Roles.Add` with a throw-probe before building. If the referenced role can't be added, I stop and ask you.
- **The table.** `TableRecords` is named in `reference/osui-verified-blocks.md`, but the Model API shape is not in a verified recipe. Task 6 reads that reference and probes the widget first. If a table can't be created, I stop and report it, and I don't swap in a list without asking you.
- **Search refresh.** If the aggregate does not run again when SearchText changes, or only does so when the field loses focus, the Browser check for AC-02 and AC-05 will show it. The Browser steps say to press Tab after typing. A screen action would then be needed, which adds a flow and a layout pass.
- **`ToUpper` in an aggregate filter.** TrueChange will say if it isn't allowed. The fallback is `like` without `ToUpper`, which depends on the database collation, so I'd ask you first.
- **Beta and contract 2.** The first write in the conversation needs the Beta Feature notice, with https://www.outsystems.com/legal/beta-features-agreement. Where a tool's live description differs from the skill, the description wins.
- **Unverified UI flows on macOS.** Flow I (new, and it needs a menu route because ss-vision-mcp can't right-click), Flow H's Cmd+F, and the Remove Unused Dependencies dialog. Each stops and describes the screen when it doesn't match. Flow F (new application, new Service module) and Flow C's add-dependency steps are described by the skill as verified or standard.
