// Lambdas/046-d7-detail-join.cs: E13, left join of GetEmployeeById on Employee_Detail to Department on Employee.DepartmentId = Department.Id (imports: [])
eSpace => {
    var cs = eSpace.References.Named("EmployeeCatalog_CS");
    var dept = cs.Entities.OfType<OutSystems.Model.Data.IStaticEntitySignature>().Named("Department");
    var detail = eSpace.MobileFlows.Named("MainFlow").Nodes.OfType<OutSystems.Model.UI.Mobile.IMobileScreen>().Named("Employee_Detail");
    var getEmployeeById = detail.ScreenAggregates.Named("GetEmployeeById");
    var source = getEmployeeById.AsDatabaseAggregate.CreateSource(dept, "Department");
    var join = getEmployeeById.AsDatabaseAggregate.CreateJoin();
    join.LeftSource = getEmployeeById.AsDatabaseAggregate.Sources.Named("Employee");
    join.RightSource = source;
    join.JoinType = OutSystems.Model.Enumerations.JoinType.Left;
    join.SetCondition("Employee.DepartmentId = Department.Id");
}
