// Lambdas/031-d2-action-input-create.cs: E3 part 2, Employee_CreateOrUpdate gets input DepartmentId (mandatory), local variable ExistingEmployee, and NewEmployee.DepartmentId = DepartmentId on the create path (imports: [])
eSpace => {
    var action = eSpace.ServerActions.Named("Employee_CreateOrUpdate");
    var employee = eSpace.Entities.OfType<OutSystems.Model.Data.IServerEntity>().Named("Employee");
    var department = eSpace.Entities.OfType<OutSystems.Model.Data.IStaticEntity>().Named("Department");
    var departmentId = action.CreateInputParameter("DepartmentId");
    departmentId.DataType = department.IdentifierType;
    departmentId.IsMandatory = true;
    var existing = action.CreateLocalVariable("ExistingEmployee");
    existing.DataType = employee;
    var assign = action.Nodes.OfType<OutSystems.Model.Logic.Nodes.IAssignNode>().Single();
    assign.CreateAssignment("NewEmployee.DepartmentId", "DepartmentId");
}
