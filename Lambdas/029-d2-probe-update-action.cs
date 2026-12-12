// Lambdas/029-d2-probe-update-action.cs: throw-probe, saves nothing. Names of the Employee entity actions, the DepartmentId attribute and the Department record identifiers (imports: [])
eSpace => {
    var employee = eSpace.Entities.OfType<OutSystems.Model.Data.IServerEntity>().Named("Employee");
    var department = eSpace.Entities.OfType<OutSystems.Model.Data.IStaticEntity>().Named("Department");
    var s = "create=" + employee.CreateAction.Name;
    s += ";update=" + employee.UpdateAction.Name;
    s += ";createOrUpdate=" + employee.CreateOrUpdateAction.Name;
    s += ";updateParams=" + string.Join(",", employee.UpdateAction.InputParameters.Select(p => p.Name));
    s += ";attrs=" + string.Join(",", employee.Attributes.Select(a => a.Name));
    s += ";records=" + string.Join(",", department.Records.Select(r => r.Identifier));
    throw new Exception("PROBE:" + s);
}
