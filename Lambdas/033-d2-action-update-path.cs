// Lambdas/033-d2-action-update-path.cs: E3 part 3, the exists path of Employee_CreateOrUpdate: If "Department differs?", Assign ExistingEmployee, Execute UpdateEmployee, then End (imports: [])
eSpace => {
    var action = eSpace.ServerActions.Named("Employee_CreateOrUpdate");
    var employee = eSpace.Entities.OfType<OutSystems.Model.Data.IServerEntity>().Named("Employee");
    var missing = action.Nodes.OfType<OutSystems.Model.Logic.Nodes.IIfNode>().Single();
    var endNode = action.Nodes.OfType<OutSystems.Model.Logic.Nodes.IEndNode>().Single();
    var differs = action.CreateNode<OutSystems.Model.Logic.Nodes.IIfNode>();
    differs.Label = "Department differs?";
    differs.SetCondition("FindEmployeeByEmail.List.Current.Employee.DepartmentId <> DepartmentId");
    var assign = action.CreateNode<OutSystems.Model.Logic.Nodes.IAssignNode>();
    assign.CreateAssignment("ExistingEmployee", "FindEmployeeByEmail.List.Current.Employee");
    assign.CreateAssignment("ExistingEmployee.DepartmentId", "DepartmentId");
    var update = action.CreateNode<OutSystems.Model.Logic.Nodes.IExecuteServerActionNode>("UpdateEmployee").ConnectedBelow(assign);
    update.Action = employee.UpdateAction;
    update.SetArgumentValue(employee.UpdateAction.InputParameters.Named("Source"), "ExistingEmployee");
    update.Target = endNode;
    missing.FalseTarget = differs;
    differs.TrueTarget = assign;
    differs.FalseTarget = endNode;
}
