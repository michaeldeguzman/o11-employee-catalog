// Lambdas/044-d6-probe-readback-ui.cs: throw-probe, saves nothing. Reads back the widget order in MainContent, the dropdown properties and the table columns of Employee_List after lambdas 040 to 043 (imports: [])
eSpace => {
    var list = eSpace.MobileFlows.Named("MainFlow").Nodes.OfType<OutSystems.Model.UI.Mobile.IMobileScreen>().Named("Employee_List");
    var layout = list.Widgets.OfType<OutSystems.Model.UI.Mobile.Widgets.IMobileBlockInstanceWidget>().First();
    var main = layout.PlaceholdersContent.First(p => p.Placeholder?.Name == "MainContent");
    var s = "order=" + string.Join(",", main.Widgets.Select(w => w.GetType().Name + (string.IsNullOrEmpty(w.Name) ? "" : "[" + w.Name + "]")));
    var dd = main.Widgets.OfType<ServiceStudio.Plugin.NRWidgets.IDropdown>().Single();
    s += ";dd=" + dd.Name + ";var=" + dd.Variable + ";list=" + dd.List + ";values=" + dd.Values + ";labels=" + dd.Labels + ";empty=" + dd.EmptyValue + ";mode=" + dd.DropdownMode + ";onChange=" + (dd.OnChange.Destination == null ? "none" : dd.OnChange.Destination.Name);
    var table = main.Widgets.OfType<ServiceStudio.Plugin.NRWidgets.ITableRecords>().Single();
    s += ";headers=" + table.HeaderRow.Widgets.Count() + ";cells=" + table.Row.Widgets.Count();
    s += ";actions=" + string.Join(",", list.ScreenActions.Select(a => a.Name));
    s += ";roles=" + string.Join(",", list.Roles.Select(r => r.Name));
    var onSearch = list.Widgets.Count();
    var input = main.Widgets.OfType<ServiceStudio.Plugin.NRWidgets.IInput>().Single();
    s += ";searchOnChange=" + (input.OnChange.Destination == null ? "none" : input.OnChange.Destination.Name);
    throw new Exception("PROBE:" + s);
}
