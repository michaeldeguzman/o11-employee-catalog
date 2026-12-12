# Counts only. Reads the task 6 after-snapshot (live module after the merge) and prints facts for AC-01 to AC-05.
import re
b = "Reports/modeldiff/snapshots/task6-after/ui/screens/"
L = open(b + "Employee_List.cs", encoding="utf-8").read()
D = open(b + "Employee_Detail.cs", encoding="utf-8").read()
def has(t, s): return s in t
print("== Employee_List ==")
print("roles added:", re.findall(r'\.Roles\.Add\((\w+)\)', L), "| Registered kept:", has(L, "RegisteredRole"))
print("aggregate GetEmployees:", has(L, 'CreateScreenAggregate(false, "GetEmployees")'), "| source Employee:", has(L, 'Named("Employee")'))
print("filter has IsActive:", has(L, "Employee.IsActive and"), "| FirstName/LastName ToUpper like:", has(L, "ToUpper(Employee.FirstName) like") and has(L, "ToUpper(Employee.LastName) like"), "| SearchText empty case:", has(L, 'SearchText = \\"\\"'))
print("SearchText local variable:", has(L, 'CreateLocalVariable("SearchText")'), "| Input bound:", has(L, 'SetVariable("SearchText")'))
print("table source GetEmployees.List:", has(L, 'tableRecords.SetSource("GetEmployees.List")'))
print("header cells:", len(re.findall(r'tableRecords\.HeaderRow\.CreateWidget', L)), "| texts:", re.findall(r'\.Text = "(First name|Last name|Job title|Email)"', L))
print("row cells:", len(re.findall(r'tableRecords\.Row\.CreateWidget', L)), "| bound attrs:", re.findall(r'GetEmployees\.List\.Current\.Employee\.(\w+)', L))
print("link to Employee_Detail:", has(L, 'builtinEvent2.Destination = employee_Detail'), "| EmployeeId arg:", has(L, 'GetEmployees.List.Current.Employee.Id'))
print("== Employee_Detail ==")
print("roles added:", re.findall(r'\.Roles\.Add\((\w+)\)', D), "| Registered kept:", has(D, "RegisteredRole"))
print("input EmployeeId:", has(D, 'CreateInputParameter("EmployeeId")'), "| type Employee Identifier:", has(D, "IdentifierType"))
print("aggregate GetEmployeeById: MaxRecords 1:", has(D, 'SetMaxRecords("1")'), "| filter Employee.Id = EmployeeId:", has(D, 'CreateFilter("Employee.Id = EmployeeId")'))
print("fields bound:", re.findall(r'GetEmployeeById\.List\.Current\.Employee\.(\w+)', D))
