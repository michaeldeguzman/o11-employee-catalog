// Lambdas/028-d1-attribute-departmentid.cs: E2, Employee.DepartmentId, Department Identifier, not mandatory, delete rule Protect (imports: [])
eSpace => {
    var employee = eSpace.Entities.OfType<OutSystems.Model.Data.IServerEntity>().Named("Employee");
    var department = eSpace.Entities.OfType<OutSystems.Model.Data.IStaticEntity>().Named("Department");
    var departmentId = employee.CreateAttribute("DepartmentId");
    departmentId.DataType = department.IdentifierType;
    departmentId.Label = "Department";
    departmentId.IsMandatory = false;
    departmentId.DeleteRule = OutSystems.Model.Enumerations.DeleteRule.Protect;
}
