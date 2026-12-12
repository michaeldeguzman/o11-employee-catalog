# Counts only. Reads the task 3 after-snapshot (the live module after the merge) and prints facts for AC-06.
import re, sys
base = "Reports/modeldiff/snapshots/task3-after/"
load = open(base + "actions/server/Employee_LoadSampleData.cs", encoding="utf-8").read()
cim = open(base + "actions/server/Employee_CreateIfMissing.cs", encoding="utf-8").read()
tim = open(base + "logic/Timers.cs", encoding="utf-8").read().replace("\\u0022", '"')  # the snapshot keeps the server's JSON text, quotes escaped
nodes = re.findall(r'var (\w+) = \w+\.CreateNode<OutSystems\.Model\.Logic\.Nodes\.IExecuteServerActionNode>\("(Load_\w+)"\)', load)
print("execute-action nodes:", len(nodes))
rows = {}
for var, name in nodes:
    em = re.search(re.escape(var) + r'\.SetArgumentValue\(email, "\\"([^"\\]+)\\""\)', load)
    ia = re.search(re.escape(var) + r'\.SetArgumentValue\(isActive, "(True|False)"\)', load)
    rows[name] = (em.group(1) if em else None, ia.group(1) if ia else None)
emails = [v[0] for v in rows.values()]
print("emails found:", sum(e is not None for e in emails), "unique:", len(set(emails)))
inactive = [k for k, v in rows.items() if v[1] == "False"]
print("IsActive False:", len(inactive), sorted(inactive))
print("IsActive missing:", sum(v[1] is None for v in rows.values()))
print("Alice Anderson:", rows.get("Load_AliceAnderson"))
print("all emails end @example.com:", all(e and e.endswith("@example.com") for e in emails))
print("calls to Employee_CreateIfMissing:", load.count(".Action = employee_CreateIfMissing"))
print("end nodes in load:", load.count("IEndNode"))
print("CreateIfMissing: aggregate FindEmployeeByEmail:", "FindEmployeeByEmail" in cim, "| MaxRecords 1:", 'SetMaxRecords("1")' in cim,
      "| filter:", 'CreateFilter("Employee.Email = Email")' in cim, "| If condition:", 'SetCondition("FindEmployeeByEmail.List.Empty")' in cim,
      "| CreateEmployee calls:", cim.count('CreateNode<OutSystems.Model.Logic.Nodes.IExecuteServerActionNode>("CreateEmployee")'))
print("Timer: WhenPublished:", 'Schedule = "WhenPublished"' in tim, "| action Employee_LoadSampleData:", "Employee_LoadSampleData" in tim, "| timeout 20:", "TimeoutInMinutes = 20" in tim, "| timers:", tim.count("CreateTimer("))
