// Lambdas/024-i1-screen-action-onsearchchange.cs: I-1 fix for D-1, screen action OnSearchChange on Employee_List (Start, Refresh Data on GetEmployees, End), wired to the OnChange of the search Input (imports: [])
eSpace => {
    var list = eSpace.MobileFlows.Named("MainFlow").Nodes.OfType<OutSystems.Model.UI.Mobile.IMobileScreen>().Named("Employee_List");
    var getEmployees = list.ScreenAggregates.Named("GetEmployees");
    var onSearchChange = list.CreateScreenAction("OnSearchChange");
    var start = onSearchChange.CreateNode<OutSystems.Model.Logic.Nodes.IStartNode>();
    var refresh = onSearchChange.CreateNode<OutSystems.Model.Logic.Nodes.IRefreshDataNode>().ConnectedBelow(start);
    refresh.DataSource = getEmployees;
    var end = onSearchChange.CreateNode<OutSystems.Model.Logic.Nodes.IEndNode>().ConnectedBelow(refresh);
    var layout = list.Widgets.OfType<OutSystems.Model.UI.Mobile.Widgets.IMobileBlockInstanceWidget>().First();
    var main = layout.PlaceholdersContent.First(p => p.Placeholder?.Name == "MainContent");
    var searchInput = main.Widgets.OfType<ServiceStudio.Plugin.NRWidgets.IInput>().First();
    searchInput.OnChange.Destination = onSearchChange;
}
