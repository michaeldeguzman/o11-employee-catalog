// Lambdas/037-d6-probe-widgets.cs: throw-probe, saves nothing. Does Department resolve from the reference, can a Dropdown with EmptyValue be created in MainContent, and can a left join to the referenced static entity be created on GetEmployees? (imports: [])
eSpace => {
    var cs = eSpace.References.Named("EmployeeCatalog_CS");
    var dept = cs.Entities.OfType<OutSystems.Model.Data.IStaticEntitySignature>().Named("Department");
    var s = "dept=" + dept.Name + ";attrs=" + string.Join(",", dept.Attributes.Select(a => a.Name));
    var list = eSpace.MobileFlows.Named("MainFlow").Nodes.OfType<OutSystems.Model.UI.Mobile.IMobileScreen>().Named("Employee_List");
    s += ";aggregates=" + string.Join(",", list.ScreenAggregates.Select(a => a.Name));
    s += ";vars=" + string.Join(",", list.LocalVariables.Select(v => v.Name));
    s += ";actions=" + string.Join(",", list.ScreenActions.Select(a => a.Name));
    var layout = list.Widgets.OfType<OutSystems.Model.UI.Mobile.Widgets.IMobileBlockInstanceWidget>().First();
    var main = layout.PlaceholdersContent.First(p => p.Placeholder?.Name == "MainContent");
    s += ";main=" + string.Join(",", main.Widgets.Select(w => w.GetType().Name));
    var dd = main.CreateWidget<ServiceStudio.Plugin.NRWidgets.IDropdown>("Probe_Dropdown");
    dd.SetEmptyValue("\"All departments\"");
    s += ";dropdown=" + dd.Name + ";mode=" + dd.DropdownMode;
    var getEmployees = list.ScreenAggregates.Named("GetEmployees");
    var source = getEmployees.AsDatabaseAggregate.CreateSource(dept, "Department");
    var join = getEmployees.AsDatabaseAggregate.CreateJoin();
    join.LeftSource = getEmployees.AsDatabaseAggregate.Sources.Named("Employee");
    join.RightSource = source;
    join.JoinType = OutSystems.Model.Enumerations.JoinType.Left;
    join.SetCondition("Employee.DepartmentId = Department.Id");
    s += ";sources=" + string.Join(",", getEmployees.AsDatabaseAggregate.Sources.Select(x => x.Name));
    s += ";joins=" + getEmployees.AsDatabaseAggregate.Joins.Count() + ";joinType=" + join.JoinType;
    throw new Exception("PROBE:" + s);
}
