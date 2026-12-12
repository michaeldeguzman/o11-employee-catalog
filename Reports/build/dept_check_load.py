# Reads one snapshot file of Employee_LoadSampleData and compares each call with the tables of the specs.
# Prints counts and mismatches only, never model code. Usage: dept_check_load.py <snapshot folder>
import re, sys, glob, os
folder = sys.argv[1]
path = glob.glob(os.path.join(folder, "actions", "server", "Employee_LoadSampleData.cs"))[0]
src = open(path).read()
params = {m.group(1): m.group(2) for m in re.finditer(r'var (\w+) = \w+\.InputParameters\.Named\("(\w+)"\);', src)}
nodes = {}
for m in re.finditer(r'(\w+)\.SetArgumentValue\((\w+), (".*")\);', src):
    node, var, val = m.group(1), m.group(2), m.group(3)
    nodes.setdefault(node, {})[params.get(var, var)] = val[1:-1].replace('\\"', '"').strip('"')
expected = """Alice Anderson|Engineering|True
Bruno Castillo|Engineering|True
Carla Dubois|Engineering|True
Devon Marsh|Engineering|True
Elena Novak|Finance|True
Felix Okafor|Engineering|True
Grace Lindholm|HumanResources|True
Hugo Brandt|Finance|False
Irene Takeda|Sales|True
Jonas Ferreira|Sales|True
Kara Whitfield|Finance|True
Liam Oduya|Sales|True
Maya Petrov|Engineering|False
Nolan Reyes|Engineering|True
Olivia Sandoval|HumanResources|True
Pavel Hartmann|Engineering|True
Quinn Abara|Finance|False
Rosa Lindqvist|HumanResources|True
Samir Haddad|Sales|True
Tessa Moreau|Sales|True""".split("\n")
bad = []
ok = 0
for line in expected:
    name, dept, active = line.split("|")
    node = "load_" + name.replace(" ", "")
    d = nodes.get(node, {})
    fn, ln = name.split(" ")
    email = (fn + "." + ln + "@example.com").lower()
    if d.get("DepartmentId") == "Entities.Department." + dept and d.get("IsActive") == active and d.get("Email") == email and d.get("FirstName") == fn and d.get("LastName") == ln:
        ok += 1
    else:
        bad.append(name)
counts = {}
for line in expected:
    counts[line.split("|")[1]] = counts.get(line.split("|")[1], 0) + 1
print("calls found:", len(nodes), "| matching the tables:", ok, "of", len(expected), "| mismatches:", bad)
print("department counts expected:", counts, "| IsActive False:", sum(1 for l in expected if l.endswith("False")))
