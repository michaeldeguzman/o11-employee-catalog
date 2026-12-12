eSpace => {
    // Lambdas/053-d6-list-dropdown.cs: E11, label "Department" and Dropdown_Department in MainContent of Employee_List, between Input_SearchText and the table, OnChange to OnDepartmentChange (redo of 041 after I-2) (imports: [])
    var list = eSpace.MobileFlows.Named("MainFlow").Nodes.OfType<OutSystems.Model.UI.Mobile.IMobileScreen>().Named("Employee_List");
    var layout = list.Widgets.OfType<OutSystems.Model.UI.Mobile.Widgets.IMobileBlockInstanceWidget>().First();
    var main = layout.PlaceholdersContent.First(p => p.Placeholder?.Name == "MainContent");
    var label = main.CreateWidget<ServiceStudio.Plugin.NRWidgets.ILabel>();
    ((OutSystems.Model.UI.Mobile.Widgets.ITextWidget)label.Widgets.First()).Text = "Department";
    var dropdown = main.CreateWidget<ServiceStudio.Plugin.NRWidgets.IDropdown>("Dropdown_Department");
    dropdown.SetVariable("SelectedDepartmentId");
    dropdown.SetList("GetDepartments.List");
    dropdown.SetValues("Department.Id");
    dropdown.SetLabels("Department.Label");
    dropdown.SetEmptyValue("\"All departments\"");
    dropdown.OnChange.Destination = list.ScreenActions.Named("OnDepartmentChange");
    label.TargetWidget = dropdown;
    label.MoveToNewAbsoluteIndex(2);
    dropdown.MoveToNewAbsoluteIndex(3);
}