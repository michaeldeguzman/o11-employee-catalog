eSpace => {
    // Lambdas/050-d6-list-data.cs: E7, E8, E9 on Employee_List (redo of 038 after I-2): variable SelectedDepartmentId, aggregate GetDepartments sorted by Order, left join of GetEmployees to Department and the department condition in its filter (imports: [])
    var cs = eSpace.References.Named("EmployeeCatalog_CS");
    var dept = cs.Entities.OfType<OutSystems.Model.Data.IStaticEntitySignature>().Named("Department");
    var list = eSpace.MobileFlows.Named("MainFlow").Nodes.OfType<OutSystems.Model.UI.Mobile.IMobileScreen>().Named("Employee_List");
    var selected = list.CreateLocalVariable("SelectedDepartmentId");
    selected.DataType = dept.IdentifierType;
    var getDepartments = list.CreateScreenAggregate(false, "GetDepartments");
    getDepartments.AsDatabaseAggregate.CreateSource(dept);
    getDepartments.AsDatabaseAggregate.CreateSort().SetAttribute("Department.Order");
    var getEmployees = list.ScreenAggregates.Named("GetEmployees");
    var source = getEmployees.AsDatabaseAggregate.CreateSource(dept, "Department");
    var join = getEmployees.AsDatabaseAggregate.CreateJoin();
    join.LeftSource = getEmployees.AsDatabaseAggregate.Sources.Named("Employee");
    join.RightSource = source;
    join.JoinType = OutSystems.Model.Enumerations.JoinType.Left;
    join.SetCondition("Employee.DepartmentId = Department.Id");
    var filter = getEmployees.AsDatabaseAggregate.Filters.ElementAt(0);
    filter.SetCondition("Employee.IsActive and (SearchText = \"\" or ToUpper(Employee.FirstName) like \"%\" + ToUpper(SearchText) + \"%\" or ToUpper(Employee.LastName) like \"%\" + ToUpper(SearchText) + \"%\") and (SelectedDepartmentId = NullIdentifier() or Employee.DepartmentId = SelectedDepartmentId)");
}