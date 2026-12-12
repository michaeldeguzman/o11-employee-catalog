// Lambdas/004-t2-index-email.cs: E2, unique index UQ_Employee_Email on Employee.Email (imports: [])
eSpace => {
    var employee = eSpace.Entities.OfType<OutSystems.Model.Data.IServerEntity>().Named("Employee");
    var index = employee.CreateIndex("UQ_Employee_Email");
    index.Unique = true;
    index.AddAttribute(employee.Attributes.Named("Email"));
}
