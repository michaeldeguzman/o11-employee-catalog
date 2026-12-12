// Lambdas/018-t6-probe-table.cs: can a TableRecords be created and bound to an aggregate over the referenced Employee? Also what the default widget of a new screen is. Throw-probe on a scratch screen, saves nothing (imports: [])
eSpace => {
    var flow = eSpace.MobileFlows.Named("MainFlow");
    var scr = flow.CreateScreen("ZzProbeTable");
    var s = "default=" + string.Join(",", scr.Widgets.Select(w => w.GetType().Name));
    var inst = scr.Widgets.OfType<OutSystems.Model.UI.Mobile.Widgets.IMobileBlockInstanceWidget>().First();
    s += ";src=" + inst.SourceBlock.Name + ";placeholders=" + string.Join(",", inst.PlaceholdersContent.Select(p => p.Placeholder?.Name));
    var employee = eSpace.References.Named("EmployeeCatalog_CS").Entities.OfType<OutSystems.Model.Data.IServerEntitySignature>().Named("Employee");
    var agg = scr.CreateScreenAggregate(false, "GetProbe");
    agg.AsDatabaseAggregate.CreateSource(employee);
    agg.AsDatabaseAggregate.CreateFilter("Employee.IsActive");
    s += ";aggName=" + agg.Name;
    var main = inst.PlaceholdersContent.First(p => p.Placeholder?.Name == "MainContent");
    var table = main.CreateWidget<ServiceStudio.Plugin.NRWidgets.ITableRecords>();
    table.SetSource("GetProbe.List");
    var header = table.HeaderRow.CreateWidget<ServiceStudio.Plugin.NRWidgets.IHeaderCell>();
    header.CreateWidget<OutSystems.Model.UI.Mobile.Widgets.ITextWidget>().Text = "First name";
    var cell = table.Row.CreateWidget<ServiceStudio.Plugin.NRWidgets.IRowCell>();
    cell.CreateWidget<ServiceStudio.Plugin.NRWidgets.IExpression>().SetValue("GetProbe.List.Current.Employee.FirstName");
    s += ";table=ok;headerCells=" + table.HeaderRow.Widgets.Count() + ";rowCells=" + table.Row.Widgets.Count();
    throw new Exception("PROBE:" + s);
}
