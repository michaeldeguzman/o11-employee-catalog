# Counts only. Reads the i1 after-snapshot (live module after the merge) and prints facts for the D-1 fix on Employee_List.
import re
a = open("Reports/modeldiff/snapshots/i1-after/ui/screens/Employee_List.cs", encoding="utf-8").read()
b = open("Reports/modeldiff/snapshots/i1-before/ui/screens/Employee_List.cs", encoding="utf-8").read()
print("screen actions created:", re.findall(r'CreateScreenAction\("(\w+)"\)', a), "| before:", re.findall(r'CreateScreenAction\("(\w+)"\)', b))
print("nodes in OnSearchChange: Start", a.count("onSearchChange.CreateNode<OutSystems.Model.Logic.Nodes.IStartNode>"), "| Refresh", a.count("onSearchChange.CreateNode<OutSystems.Model.Logic.Nodes.IRefreshDataNode>"), "| End", a.count("onSearchChange.CreateNode<OutSystems.Model.Logic.Nodes.IEndNode>"))
print("refresh DataSource = getEmployees:", "refreshDataNode.DataSource = getEmployees;" in a)
print("input OnChange destination = onSearchChange:", "builtinEvent.Destination = onSearchChange;" in a, "| before it was null:", "builtinEvent.Destination = null;" in b)
print("aggregate name still GetEmployees:", 'CreateScreenAggregate(false, "GetEmployees")' in a, "| filter unchanged:", re.findall(r'CreateFilter\((.*)\);', a) == re.findall(r'CreateFilter\((.*)\);', b))
print("roles unchanged:", re.findall(r'Roles\.Add\((\w+)\)', a) == re.findall(r'Roles\.Add\((\w+)\)', b))
print("table, link and header counts same:", a.count("HeaderRow.CreateWidget") == b.count("HeaderRow.CreateWidget") and a.count("Row.CreateWidget") == b.count("Row.CreateWidget"))
d = open("Reports/modeldiff/snapshots/i1-after/ui/screens/Employee_Detail.cs", encoding="utf-8").read() == open("Reports/modeldiff/snapshots/i1-before/ui/screens/Employee_Detail.cs", encoding="utf-8").read()
print("Employee_Detail identical before and after:", d)
