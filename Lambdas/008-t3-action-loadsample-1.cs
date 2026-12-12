// Lambdas/008-t3-action-loadsample-1.cs: E5, Employee_LoadSampleData, rows 1 to 5 of the Sample data table (imports: [])
eSpace => {
    var createIfMissing = eSpace.ServerActions.Named("Employee_CreateIfMissing");
    var load = eSpace.CreateServerAction("Employee_LoadSampleData");
    var start = load.CreateNode<OutSystems.Model.Logic.Nodes.IStartNode>();
    OutSystems.Model.Logic.Nodes.IActionNode prev = start;
    void Add(string first, string last, string email, string title, string active) {
        var node = load.CreateNode<OutSystems.Model.Logic.Nodes.IExecuteServerActionNode>("Load_" + first + last).ConnectedBelow(prev);
        node.Action = createIfMissing;
        node.SetArgumentValue(createIfMissing.InputParameters.Named("FirstName"), "\"" + first + "\"");
        node.SetArgumentValue(createIfMissing.InputParameters.Named("LastName"), "\"" + last + "\"");
        node.SetArgumentValue(createIfMissing.InputParameters.Named("Email"), "\"" + email + "\"");
        node.SetArgumentValue(createIfMissing.InputParameters.Named("JobTitle"), "\"" + title + "\"");
        node.SetArgumentValue(createIfMissing.InputParameters.Named("IsActive"), active);
        prev = node;
    }
    Add("Alice", "Anderson", "alice.anderson@example.com", "Software Engineer", "True");
    Add("Bruno", "Castillo", "bruno.castillo@example.com", "Product Manager", "True");
    Add("Carla", "Dubois", "carla.dubois@example.com", "UX Designer", "True");
    Add("Devon", "Marsh", "devon.marsh@example.com", "QA Analyst", "True");
    Add("Elena", "Novak", "elena.novak@example.com", "Data Analyst", "True");
}
