// Lambdas/045-d6-probe-readback-ui-fix.cs: throw-probe, saves nothing. Fix of 044 (compile error: Name is not on IMobileWidget or on a destination). Reads back the widget order in MainContent, the dropdown properties and the table columns of Employee_List (imports: [])
eSpace => {
    var list = eSpace.MobileFlows.Named("MainFlow").Nodes.OfType<OutSystems.Model.UI.Mobile.IMobileScreen>().Named("Employee_List");
    var layout = list.Widgets.OfType<OutSystems.Model.UI.Mobile.Widgets.IMobileBlockInstanceWidget>().First();
    var main = layout.PlaceholdersContent.First(p => p.Placeholder?.Name == "MainContent");
    var s = "order=" + string.Join(",", main.Widgets.Select(w => w.GetType().Name));
    var dd = main.Widgets.OfType<ServiceStudio.Plugin.NRWidgets.IDropdown>().Single();
    var onDept = list.ScreenActions.Named("OnDepartmentChange");
    var onSearch = list.ScreenActions.Named("OnSearchChange");
    s += ";dd=" + dd.Name + ";var=" + dd.Variable + ";list=" + dd.List + ";values=" + dd.Values + ";labels=" + dd.Labels + ";empty=" + dd.EmptyValue + ";mode=" + dd.DropdownMode + ";onChangeIsOnDepartmentChange=" + (dd.OnChange.Destination == onDept);
    var input = main.Widgets.OfType<ServiceStudio.Plugin.NRWidgets.IInput>().Single();
    s += ";searchOnChangeIsOnSearchChange=" + (input.OnChange.Destination == onSearch);
    var table = main.Widgets.OfType<ServiceStudio.Plugin.NRWidgets.ITableRecords>().Single();
    s += ";headers=" + table.HeaderRow.Widgets.Count() + ";cells=" + table.Row.Widgets.Count();
    s += ";actions=" + string.Join(",", list.ScreenActions.Select(a => a.Name));
    s += ";roles=" + string.Join(",", list.Roles.Select(r => r.Name));
    throw new Exception("PROBE:" + s);
}
