// Lambdas/048-d7-probe-readback.cs: throw-probe, saves nothing. Reads back Employee_Detail after lambdas 046 and 047: aggregate name, sources, join, filter, field order, input and role (imports: [])
eSpace => {
    var detail = eSpace.MobileFlows.Named("MainFlow").Nodes.OfType<OutSystems.Model.UI.Mobile.IMobileScreen>().Named("Employee_Detail");
    var ge = detail.ScreenAggregates.Named("GetEmployeeById");
    var s = "aggregates=" + string.Join(",", detail.ScreenAggregates.Select(a => a.Name));
    s += ";sources=" + string.Join(",", ge.AsDatabaseAggregate.Sources.Select(x => x.Name));
    s += ";joins=" + string.Join("|", ge.AsDatabaseAggregate.Joins.Select(j => j.JoinType + " " + j.Condition));
    s += ";filters=" + string.Join("|", ge.AsDatabaseAggregate.Filters.Select(f => f.Condition));
    var layout = detail.Widgets.OfType<OutSystems.Model.UI.Mobile.Widgets.IMobileBlockInstanceWidget>().First();
    var main = layout.PlaceholdersContent.First(p => p.Placeholder?.Name == "MainContent");
    var rows = new List<string>();
    foreach (var c in main.Widgets.OfType<ServiceStudio.Plugin.NRWidgets.IContainer>()) {
        var text = c.Widgets.OfType<OutSystems.Model.UI.Mobile.Widgets.ITextWidget>().First().Text;
        var expr = c.Widgets.OfType<ServiceStudio.Plugin.NRWidgets.IExpression>().First().Value.ToString();
        rows.Add(text + expr);
    }
    s += ";rows=" + string.Join(" || ", rows);
    s += ";inputs=" + string.Join(",", detail.InputParameters.Select(p => p.Name));
    s += ";roles=" + string.Join(",", detail.Roles.Select(r => r.Name));
    throw new Exception("PROBE:" + s);
}
