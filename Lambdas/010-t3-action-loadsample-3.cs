// Lambdas/010-t3-action-loadsample-3.cs: E5, Employee_LoadSampleData, rows 11 to 15 of the Sample data table (imports: [])
eSpace => {
    var createIfMissing = eSpace.ServerActions.Named("Employee_CreateIfMissing");
    var load = eSpace.ServerActions.Named("Employee_LoadSampleData");
    OutSystems.Model.Logic.Nodes.IActionNode prev = load.Nodes.OfType<OutSystems.Model.Logic.Nodes.IExecuteServerActionNode>().Named("Load_JonasFerreira");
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
    Add("Kara", "Whitfield", "kara.whitfield@example.com", "Project Manager", "True");
    Add("Liam", "Oduya", "liam.oduya@example.com", "Sales Representative", "True");
    Add("Maya", "Petrov", "maya.petrov@example.com", "Technical Writer", "False");
    Add("Nolan", "Reyes", "nolan.reyes@example.com", "Software Engineer", "True");
    Add("Olivia", "Sandoval", "olivia.sandoval@example.com", "Office Manager", "True");
}
