eSpace => {
    // Lambdas/056-d7-probe-detail.cs: throw-probe, saves nothing. Reads Employee_Detail before the change: aggregate sources, joins, filter and max records, the widgets in MainContent with the text and expression of each container, and the roles (imports: [])
    var detail = eSpace.MobileFlows.Named("MainFlow").Nodes.OfType<OutSystems.Model.UI.Mobile.IMobileScreen>().Named("Employee_Detail");
    var ge = detail.ScreenAggregates.Named("GetEmployeeById");
    var s = "aggregates=" + string.Join(",", detail.ScreenAggregates.Select(a => a.Name));
    s += ";sources=" + string.Join(",", ge.AsDatabaseAggregate.Sources.Select(x => x.Name));
    s += ";joins=" + ge.AsDatabaseAggregate.Joins.Count();
    s += ";filters=" + ge.AsDatabaseAggregate.Filters.Count() + ":" + ge.AsDatabaseAggregate.Filters.ElementAt(0).Condition;
    s += ";max=" + ge.MaxRecords;
    var layout = detail.Widgets.OfType<OutSystems.Model.UI.Mobile.Widgets.IMobileBlockInstanceWidget>().First();
    var main = layout.PlaceholdersContent.First(p => p.Placeholder?.Name == "MainContent");
    s += ";main=" + string.Join(",", main.Widgets.Select(w => w.GetType().Name));
    var i = 0;
    foreach (var c in main.Widgets.OfType<ServiceStudio.Plugin.NRWidgets.IContainer>()) {
        s += ";c" + (i++) + "=" + string.Join("|", c.Widgets.Select(w => w.GetType().Name));
    }
    s += ";roles=" + string.Join(",", detail.Roles.Select(r => r.Name)) + ";inputs=" + string.Join(",", detail.InputParameters.Select(p => p.Name));
    throw new Exception("PROBE:" + s);
}