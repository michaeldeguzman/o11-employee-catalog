// Lambdas/027-d1-static-department.cs: E1, static entity Department with four records in order, Public = true (imports: [])
eSpace => {
    var department = eSpace.CreateStaticEntity("Department");
    department.Label = "Department";
    department.LabelPlural = "Departments";
    department.Public = true;
    var id = department.CreateAttribute("Id");
    id.DataType = eSpace.IntegerType;
    id.Label = "Id";
    department.IdentifierAttribute = id;
    var label = department.CreateAttribute("Label");
    label.DataType = eSpace.TextType;
    label.IsMandatory = true;
    label.Label = "Label";
    label.Length = 50;
    department.LabelAttribute = label;
    var order = department.CreateAttribute("Order");
    order.DataType = eSpace.IntegerType;
    order.IsMandatory = true;
    order.Label = "Order";
    department.OrderByAttribute = order;
    var isActive = department.CreateAttribute("Is_Active");
    isActive.DataType = eSpace.BooleanType;
    isActive.IsMandatory = true;
    isActive.Label = "Is Active";
    department.IsActiveAttribute = isActive;
    void Add(string identifier, string text, string n) {
        var rec = department.CreateRecord();
        rec.Identifier = identifier;
        rec.SetAttributeValue(order, n);
        rec.SetAttributeValue(isActive, "True");
        rec.SetAttributeValue(id, n);
        rec.SetAttributeValue(label, "\"" + text + "\"");
    }
    Add("Engineering", "Engineering", "1");
    Add("Finance", "Finance", "2");
    Add("HumanResources", "Human Resources", "3");
    Add("Sales", "Sales", "4");
}
