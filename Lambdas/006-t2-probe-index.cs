// Lambdas/006-t2-probe-index.cs: read-back of the indexes on Employee, throw-probe, saves nothing (imports: [])
eSpace => {
    var employee = eSpace.Entities.OfType<OutSystems.Model.Data.IServerEntity>().Named("Employee");
    var s = "indexes=" + employee.Indexes.Count();
    foreach (var ix in employee.Indexes)
        s += ";" + ix.Name + "|unique=" + ix.Unique + "|attrs=" + string.Join(",", ix.IndexAttributes.Select(a => a.Attribute.Name));
    throw new Exception("PROBE:" + s);
}
