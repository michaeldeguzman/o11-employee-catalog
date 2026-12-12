// Lambdas/030-d2-rename-action.cs: E3 part 1, rename the server action Employee_CreateIfMissing to Employee_CreateOrUpdate (imports: [])
eSpace => {
    var action = eSpace.ServerActions.Named("Employee_CreateIfMissing");
    action.Name = "Employee_CreateOrUpdate";
}
