// Lambdas/021-t6-list-search.cs: E7 part 2, page title and the search Input bound to SearchText on Employee_List (imports: [])
eSpace => {
    var list = eSpace.MobileFlows.Named("MainFlow").Nodes.OfType<OutSystems.Model.UI.Mobile.IMobileScreen>().Named("Employee_List");
    var layout = list.Widgets.OfType<OutSystems.Model.UI.Mobile.Widgets.IMobileBlockInstanceWidget>().First();
    var title = layout.PlaceholdersContent.First(p => p.Placeholder?.Name == "Title");
    title.CreateWidget<OutSystems.Model.UI.Mobile.Widgets.ITextWidget>().Text = "Employees";
    var main = layout.PlaceholdersContent.First(p => p.Placeholder?.Name == "MainContent");
    var searchLabel = main.CreateWidget<ServiceStudio.Plugin.NRWidgets.ILabel>();
    ((OutSystems.Model.UI.Mobile.Widgets.ITextWidget)searchLabel.Widgets.First()).Text = "Search by first or last name";
    var searchInput = main.CreateWidget<ServiceStudio.Plugin.NRWidgets.IInput>();
    searchInput.SetVariable("SearchText");
    searchLabel.TargetWidget = searchInput;
}
