// Lambdas/025-i1-probe-readback.cs: read-back of the screen actions of Employee_List, their nodes and the OnChange wiring. Throw-probe, saves nothing (imports: [])
eSpace => {
    var list = eSpace.MobileFlows.Named("MainFlow").Nodes.OfType<OutSystems.Model.UI.Mobile.IMobileScreen>().Named("Employee_List");
    var s = "actions=" + string.Join(",", list.ScreenActions.Select(a => a.Name));
    var act = list.ScreenActions.Named("OnSearchChange");
    s += ";nodes=" + string.Join(",", act.Nodes.Select(n => n.GetType().Name));
    var refresh = act.Nodes.OfType<OutSystems.Model.Logic.Nodes.IRefreshDataNode>().First();
    s += ";refreshSource=" + refresh.DataSource.Name;
    var layout = list.Widgets.OfType<OutSystems.Model.UI.Mobile.Widgets.IMobileBlockInstanceWidget>().First();
    var main = layout.PlaceholdersContent.First(p => p.Placeholder?.Name == "MainContent");
    var input = main.Widgets.OfType<ServiceStudio.Plugin.NRWidgets.IInput>().First();
    s += ";onChangeDestination=" + (input.OnChange.Destination == null ? "null" : input.OnChange.Destination.Name);
    s += ";aggregates=" + string.Join(",", list.ScreenAggregates.Select(a => a.Name));
    throw new Exception("PROBE:" + s);
}
