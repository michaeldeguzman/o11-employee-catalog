// Lambdas/022-t6-list-table.cs: E7 part 3, table with FirstName, LastName, JobTitle, Email, and a link on FirstName to Employee_Detail (imports: [])
eSpace => {
    var flow = eSpace.MobileFlows.Named("MainFlow");
    var list = flow.Nodes.OfType<OutSystems.Model.UI.Mobile.IMobileScreen>().Named("Employee_List");
    var detail = flow.Nodes.OfType<OutSystems.Model.UI.Mobile.IMobileScreen>().Named("Employee_Detail");
    var layout = list.Widgets.OfType<OutSystems.Model.UI.Mobile.Widgets.IMobileBlockInstanceWidget>().First();
    var main = layout.PlaceholdersContent.First(p => p.Placeholder?.Name == "MainContent");
    var table = main.CreateWidget<ServiceStudio.Plugin.NRWidgets.ITableRecords>();
    table.SetSource("GetEmployees.List");
    var h1 = table.HeaderRow.CreateWidget<ServiceStudio.Plugin.NRWidgets.IHeaderCell>();
    h1.CreateWidget<OutSystems.Model.UI.Mobile.Widgets.ITextWidget>().Text = "First name";
    var h2 = table.HeaderRow.CreateWidget<ServiceStudio.Plugin.NRWidgets.IHeaderCell>();
    h2.CreateWidget<OutSystems.Model.UI.Mobile.Widgets.ITextWidget>().Text = "Last name";
    var h3 = table.HeaderRow.CreateWidget<ServiceStudio.Plugin.NRWidgets.IHeaderCell>();
    h3.CreateWidget<OutSystems.Model.UI.Mobile.Widgets.ITextWidget>().Text = "Job title";
    var h4 = table.HeaderRow.CreateWidget<ServiceStudio.Plugin.NRWidgets.IHeaderCell>();
    h4.CreateWidget<OutSystems.Model.UI.Mobile.Widgets.ITextWidget>().Text = "Email";
    var c1 = table.Row.CreateWidget<ServiceStudio.Plugin.NRWidgets.IRowCell>();
    var link = c1.CreateWidget<ServiceStudio.Plugin.NRWidgets.ILink>();
    link.Widgets.ToList().ForEach(x => x.Delete());
    link.SetEnabled("True");
    link.CreateWidget<ServiceStudio.Plugin.NRWidgets.IExpression>().SetValue("GetEmployees.List.Current.Employee.FirstName");
    link.OnClick.Destination = detail;
    link.OnClick.SetArgumentValue(detail.InputParameters.Named("EmployeeId"), "GetEmployees.List.Current.Employee.Id");
    var c2 = table.Row.CreateWidget<ServiceStudio.Plugin.NRWidgets.IRowCell>();
    c2.CreateWidget<ServiceStudio.Plugin.NRWidgets.IExpression>().SetValue("GetEmployees.List.Current.Employee.LastName");
    var c3 = table.Row.CreateWidget<ServiceStudio.Plugin.NRWidgets.IRowCell>();
    c3.CreateWidget<ServiceStudio.Plugin.NRWidgets.IExpression>().SetValue("GetEmployees.List.Current.Employee.JobTitle");
    var c4 = table.Row.CreateWidget<ServiceStudio.Plugin.NRWidgets.IRowCell>();
    c4.CreateWidget<ServiceStudio.Plugin.NRWidgets.IExpression>().SetValue("GetEmployees.List.Current.Employee.Email");
}
