// Lambdas/035-d2-loadsample-args-2.cs: E4, DepartmentId argument on calls 11 to 20 of Employee_LoadSampleData, from the Department_Assignment table (imports: [])
eSpace => {
    var action = eSpace.ServerActions.Named("Employee_CreateOrUpdate");
    var load = eSpace.ServerActions.Named("Employee_LoadSampleData");
    var param = action.InputParameters.Named("DepartmentId");
    void Set(string node, string record) {
        load.Nodes.OfType<OutSystems.Model.Logic.Nodes.IExecuteServerActionNode>().Named(node).SetArgumentValue(param, "Entities.Department." + record);
    }
    Set("Load_KaraWhitfield", "Finance");
    Set("Load_LiamOduya", "Sales");
    Set("Load_MayaPetrov", "Engineering");
    Set("Load_NolanReyes", "Engineering");
    Set("Load_OliviaSandoval", "HumanResources");
    Set("Load_PavelHartmann", "Engineering");
    Set("Load_QuinnAbara", "Finance");
    Set("Load_RosaLindqvist", "HumanResources");
    Set("Load_SamirHaddad", "Sales");
    Set("Load_TessaMoreau", "Sales");
}
