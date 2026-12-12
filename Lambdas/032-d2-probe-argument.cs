// Lambdas/032-d2-probe-argument.cs: throw-probe, saves nothing. Does the argument expression Entities.Department.Engineering parse on a call of Employee_CreateOrUpdate? (imports: [])
eSpace => {
    var action = eSpace.ServerActions.Named("Employee_CreateOrUpdate");
    var load = eSpace.ServerActions.Named("Employee_LoadSampleData");
    var alice = load.Nodes.OfType<OutSystems.Model.Logic.Nodes.IExecuteServerActionNode>().Named("Load_AliceAnderson");
    var param = action.InputParameters.Named("DepartmentId");
    alice.SetArgumentValue(param, "Entities.Department.Engineering");
    var s = "param=" + param.Name + ";type=" + param.DataType.ToString();
    s += ";calls=" + load.Nodes.OfType<OutSystems.Model.Logic.Nodes.IExecuteServerActionNode>().Count();
    throw new Exception("PROBE:" + s);
}
