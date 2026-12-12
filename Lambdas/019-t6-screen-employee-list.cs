// Lambdas/019-t6-screen-employee-list.cs: E7 part 1, screen Employee_List with role gate (Staff only), SearchText and the aggregate GetEmployees (imports: [])
eSpace => {
    var cs = eSpace.References.Named("EmployeeCatalog_CS");
    var staff = cs.Roles.Named("Staff");
    var employee = cs.Entities.OfType<OutSystems.Model.Data.IServerEntitySignature>().Named("Employee");
    var flow = eSpace.MobileFlows.Named("MainFlow");
    var list = flow.CreateScreen("Employee_List");
    list.HorizontalPosition = 800;
    list.VerticalPosition = 700;
    list.Roles.Remove(eSpace.RegisteredRole);
    if (!list.Roles.Contains(staff)) list.Roles.Add(staff);
    var searchText = list.CreateLocalVariable("SearchText");
    searchText.DataType = eSpace.TextType;
    var getEmployees = list.CreateScreenAggregate(false, "GetEmployees");
    getEmployees.AsDatabaseAggregate.CreateSource(employee);
    getEmployees.AsDatabaseAggregate.CreateFilter("Employee.IsActive and (SearchText = \"\" or ToUpper(Employee.FirstName) like \"%\" + ToUpper(SearchText) + \"%\" or ToUpper(Employee.LastName) like \"%\" + ToUpper(SearchText) + \"%\")");
    getEmployees.Name = "GetEmployees";
}
