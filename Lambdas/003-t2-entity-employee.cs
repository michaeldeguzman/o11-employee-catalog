// Lambdas/003-t2-entity-employee.cs: E1, entity Employee with six attributes, identifier, Public, Expose Read-Only (imports: [])
eSpace => {
    var employee = eSpace.CreateServerEntity("Employee");
    var id = employee.CreateAttribute("Id");
    id.DataType = eSpace.LongIntegerType;
    id.IsAutoNumber = OutSystems.Model.Enumerations.AutoNumber.Yes;
    employee.IdentifierAttribute = id;
    var firstName = employee.CreateAttribute("FirstName");
    firstName.DataType = eSpace.TextType;
    firstName.Length = 50;
    var lastName = employee.CreateAttribute("LastName");
    lastName.DataType = eSpace.TextType;
    lastName.Length = 50;
    var email = employee.CreateAttribute("Email");
    email.DataType = eSpace.EmailType;
    email.Length = 250;
    email.IsMandatory = true;
    var jobTitle = employee.CreateAttribute("JobTitle");
    jobTitle.DataType = eSpace.TextType;
    jobTitle.Length = 100;
    var isActive = employee.CreateAttribute("IsActive");
    isActive.DataType = eSpace.BooleanType;
    employee.Public = true;
    employee.ExposeReadOnly = true;
}
