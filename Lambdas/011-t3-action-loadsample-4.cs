// Lambdas/011-t3-action-loadsample-4.cs: E5, Employee_LoadSampleData, rows 16 to 20 of the Sample data table (imports: [])
eSpace => {
    var createIfMissing = eSpace.ServerActions.Named("Employee_CreateIfMissing");
    var load = eSpace.ServerActions.Named("Employee_LoadSampleData");
    OutSystems.Model.Logic.Nodes.IActionNode prev = load.Nodes.OfType<OutSystems.Model.Logic.Nodes.IExecuteServerActionNode>().Named("Load_OliviaSandoval");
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
    Add("Pavel", "Hartmann", "pavel.hartmann@example.com", "Security Analyst", "True");
    Add("Quinn", "Abara", "quinn.abara@example.com", "Business Analyst", "False");
    Add("Rosa", "Lindqvist", "rosa.lindqvist@example.com", "Recruiter", "True");
    Add("Samir", "Haddad", "samir.haddad@example.com", "Solutions Architect", "True");
    Add("Tessa", "Moreau", "tessa.moreau@example.com", "Customer Success Manager", "True");
    load.CreateNode<OutSystems.Model.Logic.Nodes.IEndNode>().ConnectedBelow(prev);
}
