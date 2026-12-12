// Lambdas/034-d2-loadsample-args-1.cs: E4, DepartmentId argument on calls 1 to 10 of Employee_LoadSampleData, from the Department_Assignment table (imports: [])
eSpace => {
    var action = eSpace.ServerActions.Named("Employee_CreateOrUpdate");
    var load = eSpace.ServerActions.Named("Employee_LoadSampleData");
    var param = action.InputParameters.Named("DepartmentId");
    void Set(string node, string record) {
        load.Nodes.OfType<OutSystems.Model.Logic.Nodes.IExecuteServerActionNode>().Named(node).SetArgumentValue(param, "Entities.Department." + record);
    }
    Set("Load_AliceAnderson", "Engineering");
    Set("Load_BrunoCastillo", "Engineering");
    Set("Load_CarlaDubois", "Engineering");
    Set("Load_DevonMarsh", "Engineering");
    Set("Load_ElenaNovak", "Finance");
    Set("Load_FelixOkafor", "Engineering");
    Set("Load_GraceLindholm", "HumanResources");
    Set("Load_HugoBrandt", "Finance");
    Set("Load_IreneTakeda", "Sales");
    Set("Load_JonasFerreira", "Sales");
}
