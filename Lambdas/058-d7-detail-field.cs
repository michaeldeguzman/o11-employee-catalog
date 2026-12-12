eSpace => {
    // Lambdas/058-d7-detail-field.cs: E14 (redo of 047 after I-2), Department field on Employee_Detail, same container, text and expression pattern as the other five (Lambdas/023-t6-detail-widgets.cs), placed after Job title (imports: [])
    var detail = eSpace.MobileFlows.Named("MainFlow").Nodes.OfType<OutSystems.Model.UI.Mobile.IMobileScreen>().Named("Employee_Detail");
    var layout = detail.Widgets.OfType<OutSystems.Model.UI.Mobile.Widgets.IMobileBlockInstanceWidget>().First();
    var main = layout.PlaceholdersContent.First(p => p.Placeholder?.Name == "MainContent");
    var row = main.CreateWidget<ServiceStudio.Plugin.NRWidgets.IContainer>();
    row.CreateWidget<OutSystems.Model.UI.Mobile.Widgets.ITextWidget>().Text = "Department: ";
    row.CreateWidget<ServiceStudio.Plugin.NRWidgets.IExpression>().SetValue("GetEmployeeById.List.Current.Department.Label");
    row.MoveToNewAbsoluteIndex(4);
}