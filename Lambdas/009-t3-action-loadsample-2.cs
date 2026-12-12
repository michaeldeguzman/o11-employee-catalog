// Lambdas/009-t3-action-loadsample-2.cs: E5, Employee_LoadSampleData, rows 6 to 10 of the Sample data table (imports: [])
eSpace => {
    var createIfMissing = eSpace.ServerActions.Named("Employee_CreateIfMissing");
    var load = eSpace.ServerActions.Named("Employee_LoadSampleData");
    OutSystems.Model.Logic.Nodes.IActionNode prev = load.Nodes.OfType<OutSystems.Model.Logic.Nodes.IExecuteServerActionNode>().Named("Load_ElenaNovak");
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
    Add("Felix", "Okafor", "felix.okafor@example.com", "DevOps Engineer", "True");
    Add("Grace", "Lindholm", "grace.lindholm@example.com", "HR Specialist", "True");
    Add("Hugo", "Brandt", "hugo.brandt@example.com", "Finance Analyst", "False");
    Add("Irene", "Takeda", "irene.takeda@example.com", "Marketing Manager", "True");
    Add("Jonas", "Ferreira", "jonas.ferreira@example.com", "Support Agent", "True");
}
