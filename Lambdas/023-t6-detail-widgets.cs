// Lambdas/023-t6-detail-widgets.cs: E8 part 2, title and the five fields of Employee_Detail bound to GetEmployeeById (imports: [])
eSpace => {
    var detail = eSpace.MobileFlows.Named("MainFlow").Nodes.OfType<OutSystems.Model.UI.Mobile.IMobileScreen>().Named("Employee_Detail");
    var layout = detail.Widgets.OfType<OutSystems.Model.UI.Mobile.Widgets.IMobileBlockInstanceWidget>().First();
    var title = layout.PlaceholdersContent.First(p => p.Placeholder?.Name == "Title");
    title.CreateWidget<OutSystems.Model.UI.Mobile.Widgets.ITextWidget>().Text = "Employee details";
    var main = layout.PlaceholdersContent.First(p => p.Placeholder?.Name == "MainContent");
    var labels = new[] { "First name: ", "Last name: ", "Email: ", "Job title: ", "Is active: " };
    var attrs = new[] { "FirstName", "LastName", "Email", "JobTitle", "IsActive" };
    for (int i = 0; i < labels.Length; i++) {
        var row = main.CreateWidget<ServiceStudio.Plugin.NRWidgets.IContainer>();
        row.CreateWidget<OutSystems.Model.UI.Mobile.Widgets.ITextWidget>().Text = labels[i];
        row.CreateWidget<ServiceStudio.Plugin.NRWidgets.IExpression>().SetValue("GetEmployeeById.List.Current.Employee." + attrs[i]);
    }
}
