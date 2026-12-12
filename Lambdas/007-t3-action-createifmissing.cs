// Lambdas/007-t3-action-createifmissing.cs: E4, server action Employee_CreateIfMissing (imports: [])
eSpace => {
    var employee = eSpace.Entities.OfType<OutSystems.Model.Data.IServerEntity>().Named("Employee");
    var act = eSpace.CreateServerAction("Employee_CreateIfMissing");
    var firstName = act.CreateInputParameter("FirstName");
    firstName.DataType = eSpace.TextType;
    var lastName = act.CreateInputParameter("LastName");
    lastName.DataType = eSpace.TextType;
    var email = act.CreateInputParameter("Email");
    email.DataType = eSpace.EmailType;
    var jobTitle = act.CreateInputParameter("JobTitle");
    jobTitle.DataType = eSpace.TextType;
    var isActive = act.CreateInputParameter("IsActive");
    isActive.DataType = eSpace.BooleanType;
    var newEmployee = act.CreateLocalVariable("NewEmployee");
    newEmployee.DataType = employee;
    var start = act.CreateNode<OutSystems.Model.Logic.Nodes.IStartNode>();
    var find = act.CreateNode<OutSystems.Model.Logic.Nodes.IAggregateNode>("FindEmployeeByEmail").ConnectedBelow(start);
    find.SetMaxRecords("1");
    find.AsDatabaseAggregate.CreateSource(employee);
    find.AsDatabaseAggregate.CreateFilter("Employee.Email = Email");
    var missing = act.CreateNode<OutSystems.Model.Logic.Nodes.IIfNode>().ConnectedBelow(find);
    missing.SetCondition("FindEmployeeByEmail.List.Empty");
    missing.Label = "Missing?";
    var fill = act.CreateNode<OutSystems.Model.Logic.Nodes.IAssignNode>().ToTheRightOf(missing);
    fill.CreateAssignment("NewEmployee.FirstName", "FirstName");
    fill.CreateAssignment("NewEmployee.LastName", "LastName");
    fill.CreateAssignment("NewEmployee.Email", "Email");
    fill.CreateAssignment("NewEmployee.JobTitle", "JobTitle");
    fill.CreateAssignment("NewEmployee.IsActive", "IsActive");
    missing.TrueTarget = fill;
    var create = act.CreateNode<OutSystems.Model.Logic.Nodes.IExecuteServerActionNode>("CreateEmployee").ConnectedBelow(fill);
    create.Action = employee.CreateAction;
    create.SetArgumentValue(employee.CreateAction.InputParameters.Named("Source"), "NewEmployee");
    var end = act.CreateNode<OutSystems.Model.Logic.Nodes.IEndNode>().ConnectedBelow(create);
    missing.FalseTarget = end;
}
