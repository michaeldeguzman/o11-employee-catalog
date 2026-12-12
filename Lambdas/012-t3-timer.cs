// Lambdas/012-t3-timer.cs: E6, Timer_LoadSampleData runs Employee_LoadSampleData when the module is published (imports: [])
eSpace => {
    var timer = eSpace.CreateTimer("Timer_LoadSampleData");
    timer.Action = eSpace.ServerActions.Named("Employee_LoadSampleData");
    timer.Schedule = "WhenPublished";
    timer.TimeoutInMinutes = 20;
    timer.Priority = OutSystems.Model.Enumerations.Priority.Normal;
}
