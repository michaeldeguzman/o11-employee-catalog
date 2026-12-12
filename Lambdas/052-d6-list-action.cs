eSpace => {
    // Lambdas/052-d6-list-action.cs: E10, screen action OnDepartmentChange on Employee_List (Start, Refresh Data on GetEmployees, End), redo of 040 after I-2, from Lambdas/024-i1-screen-action-onsearchchange.cs (imports: [])
    var list = eSpace.MobileFlows.Named("MainFlow").Nodes.OfType<OutSystems.Model.UI.Mobile.IMobileScreen>().Named("Employee_List");
    var getEmployees = list.ScreenAggregates.Named("GetEmployees");
    var onDepartmentChange = list.CreateScreenAction("OnDepartmentChange");
    var start = onDepartmentChange.CreateNode<OutSystems.Model.Logic.Nodes.IStartNode>();
    var refresh = onDepartmentChange.CreateNode<OutSystems.Model.Logic.Nodes.IRefreshDataNode>().ConnectedBelow(start);
    refresh.DataSource = getEmployees;
    var end = onDepartmentChange.CreateNode<OutSystems.Model.Logic.Nodes.IEndNode>().ConnectedBelow(refresh);
}