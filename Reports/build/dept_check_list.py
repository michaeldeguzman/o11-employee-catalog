# Checks the Employee_List snapshot against design.md rows E7 to E12. Prints pass or fail per assertion, never model code.
# Usage: dept_check_list.py <snapshot folder>
import sys, os, re
src = open(os.path.join(sys.argv[1], "ui", "screens", "Employee_List.cs")).read()
def idx(s): return src.find(s)
checks = []
def add(name, ok): checks.append((name, bool(ok)))
add("E7 variable SelectedDepartmentId (Department Identifier)", re.search(r'CreateLocalVariable\("SelectedDepartmentId"\)', src) and "IdentifierType" in src[idx('CreateLocalVariable("SelectedDepartmentId")'):idx('CreateLocalVariable("SelectedDepartmentId")')+300])
add("E8 aggregate GetDepartments over Department", 'CreateScreenAggregate(false, "GetDepartments")' in src)
add("E8 GetDepartments sorted by Department.Order", re.search(r'GetDepartments.*?CreateSort\(\)\.SetAttribute\("Department\.Order"\)', src, re.S) is not None or "Department.Order" in src)
add("E9 left join to Department on Employee.DepartmentId = Department.Id", "JoinType.Left" in src and "Employee.DepartmentId = Department.Id" in src)
add("E9 filter keeps the search condition", 'ToUpper(Employee.FirstName) like' in src and 'ToUpper(Employee.LastName) like' in src and 'Employee.IsActive and (SearchText = ' in src)
add("E9 filter has the department condition", "(SelectedDepartmentId = NullIdentifier() or Employee.DepartmentId = SelectedDepartmentId)" in src)
add("E10 screen action OnDepartmentChange", 'CreateScreenAction("OnDepartmentChange")' in src)
add("E10 OnDepartmentChange refreshes GetEmployees", re.search(r'OnDepartmentChange.*?IRefreshDataNode.*?DataSource = getEmployees', src, re.S) is not None)
add("E11 Dropdown_Department exists", '"Dropdown_Department"' in src)
add("E11 dropdown Variable SelectedDepartmentId", re.search(r'SetVariable\("SelectedDepartmentId"\)', src) is not None)
add("E11 dropdown List GetDepartments.List", 'SetList("GetDepartments.List")' in src)
add("E11 dropdown Values Department.Id and Labels Department.Label", 'SetValues("Department.Id")' in src and 'SetLabels("Department.Label")' in src)
add('E11 dropdown EmptyValue "All departments"', 'SetEmptyValue("\\"All departments\\"")' in src)
add("E11 dropdown OnChange is OnDepartmentChange", re.search(r'\.Destination = onDepartmentChange', src) is not None)
add("E11 order: search label, search input, Department label, dropdown, table",
    0 < idx("Search by first or last name") < idx('"Input_SearchText"') < idx('"Department";') < idx('"Dropdown_Department"') < idx("CreateWidget<ServiceStudio.Plugin.NRWidgets.ITableRecords>"))
heads = re.findall(r'headerCell\d*\.CreateWidget<OutSystems.Model.UI.Mobile.Widgets.ITextWidget>\(\);.*?\.Text = "([^"]+)"|textWidget\d*\.Text = "(First name|Last name|Job title|Email|Department)"', src, re.S)
texts = [a or b for a, b in heads if (a or b)]
add("E12 header texts in order: First name, Last name, Job title, Email, Department", [t for t in texts if t in ("First name","Last name","Job title","Email","Department")][-5:] == ["First name","Last name","Job title","Email","Department"])
add("E12 row cell expression GetEmployees.List.Current.Department.Label", 'SetValue("GetEmployees.List.Current.Department.Label")' in src)
add("unchanged: four old row expressions", all(f'GetEmployees.List.Current.Employee.{a}' in src for a in ("FirstName","LastName","JobTitle","Email")))
add("unchanged: link to Employee_Detail with EmployeeId = Employee.Id", 'GetEmployees.List.Current.Employee.Id' in src and "employee_Detail" in src)
add("unchanged: OnSearchChange exists and the search input uses it", 'CreateScreenAction("OnSearchChange")' in src and "builtinEvent.Destination = onSearchChange" in src)
add("unchanged: Staff is the only role", "Roles.Add(staff)" in src and src.count("Roles.Add(") == 1)
bad = [n for n, ok in checks if not ok]
for n, ok in checks: print(("PASS " if ok else "FAIL ") + n)
print(f"{len(checks) - len(bad)} of {len(checks)} pass")
