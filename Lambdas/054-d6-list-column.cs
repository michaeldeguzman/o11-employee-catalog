eSpace => {
    // Lambdas/054-d6-list-column.cs: E12, Department header cell and row cell after Email in the table of Employee_List (redo of 042 after I-2), from Lambdas/022-t6-list-table.cs (imports: [])
    var list = eSpace.MobileFlows.Named("MainFlow").Nodes.OfType<OutSystems.Model.UI.Mobile.IMobileScreen>().Named("Employee_List");
    var layout = list.Widgets.OfType<OutSystems.Model.UI.Mobile.Widgets.IMobileBlockInstanceWidget>().First();
    var main = layout.PlaceholdersContent.First(p => p.Placeholder?.Name == "MainContent");
    var table = main.Widgets.OfType<ServiceStudio.Plugin.NRWidgets.ITableRecords>().Single();
    var h5 = table.HeaderRow.CreateWidget<ServiceStudio.Plugin.NRWidgets.IHeaderCell>();
    h5.CreateWidget<OutSystems.Model.UI.Mobile.Widgets.ITextWidget>().Text = "Department";
    var c5 = table.Row.CreateWidget<ServiceStudio.Plugin.NRWidgets.IRowCell>();
    c5.CreateWidget<ServiceStudio.Plugin.NRWidgets.IExpression>().SetValue("GetEmployees.List.Current.Department.Label");
}