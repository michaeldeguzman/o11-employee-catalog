// Lambdas/020-t6-screen-employee-detail.cs: E8 part 1, screen Employee_Detail with role gate (Staff only), input EmployeeId and the aggregate GetEmployeeById (imports: [])
eSpace => {
    var cs = eSpace.References.Named("EmployeeCatalog_CS");
    var staff = cs.Roles.Named("Staff");
    var employee = cs.Entities.OfType<OutSystems.Model.Data.IServerEntitySignature>().Named("Employee");
    var flow = eSpace.MobileFlows.Named("MainFlow");
    var detail = flow.CreateScreen("Employee_Detail");
    detail.HorizontalPosition = 3400;
    detail.VerticalPosition = 700;
    detail.Roles.Remove(eSpace.RegisteredRole);
    if (!detail.Roles.Contains(staff)) detail.Roles.Add(staff);
    var employeeId = detail.CreateInputParameter("EmployeeId");
    employeeId.DataType = employee.IdentifierType;
    var getEmployeeById = detail.CreateScreenAggregate(false, "GetEmployeeById");
    getEmployeeById.SetMaxRecords("1");
    getEmployeeById.AsDatabaseAggregate.CreateSource(employee);
    getEmployeeById.AsDatabaseAggregate.CreateFilter("Employee.Id = EmployeeId");
}
