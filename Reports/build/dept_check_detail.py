# Checks the Employee_Detail snapshot against design.md rows E13 and E14. Prints pass or fail per assertion, never model code.
import sys, os, re
src = open(os.path.join(sys.argv[1], "ui", "screens", "Employee_Detail.cs")).read()
checks = []
def add(n, ok): checks.append((n, bool(ok)))
add("E13 left join to Department on Employee.DepartmentId = Department.Id", "JoinType.Left" in src and "Employee.DepartmentId = Department.Id" in src)
add("E13 filter Employee.Id = EmployeeId and MaxRecords 1 kept", 'CreateFilter("Employee.Id = EmployeeId")' in src and 'SetMaxRecords("1")' in src)
add("E14 label text Department:", '.Text = "Department: "' in src)
add("E14 expression GetEmployeeById.List.Current.Department.Label", 'SetValue("GetEmployeeById.List.Current.Department.Label")' in src)
order = [m.group(1) for m in re.finditer(r'\.Text = "(First name: |Last name: |Email: |Job title: |Department: |Is active: )"', src)]
add("E14 order: First name, Last name, Email, Job title, Department, Is active", order == ["First name: ","Last name: ","Email: ","Job title: ","Department: ","Is active: "])
add("unchanged: five old expressions", all(f"GetEmployeeById.List.Current.Employee.{a}" in src for a in ("FirstName","LastName","Email","JobTitle","IsActive")))
add("unchanged: input EmployeeId", 'CreateInputParameter("EmployeeId")' in src)
add("unchanged: Staff is the only role", "Roles.Add(staff)" in src and src.count("Roles.Add(") == 1)
for n, ok in checks: print(("PASS " if ok else "FAIL ") + n)
print(f"{sum(1 for _, o in checks if o)} of {len(checks)} pass")
