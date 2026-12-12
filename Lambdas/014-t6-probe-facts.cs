// Lambdas/014-t6-probe-facts.cs: read-only facts for task 6 (flows, references, referenced Employee and Staff, layout blocks). Throw-probe, saves nothing (imports: [])
eSpace => {
    var s = "flows=" + string.Join(",", eSpace.MobileFlows.Select(f => f.Name));
    s += ";refs=" + string.Join(",", eSpace.References.Select(r => r.Name));
    var cs = eSpace.References.Named("EmployeeCatalog_CS");
    s += ";csEntities=" + string.Join(",", cs.Entities.Select(e => e.Name));
    s += ";csRoles=" + string.Join(",", cs.Roles.Select(r => r.Name));
    var common = eSpace.MobileFlows.Named("Common");
    s += ";commonBlocks=" + string.Join(",", common.Nodes.OfType<OutSystems.Model.UI.Mobile.IMobileBlock>().Select(b => b.Name));
    s += ";commonScreens=" + string.Join(",", common.Nodes.OfType<OutSystems.Model.UI.Mobile.IMobileScreen>().Select(x => x.Name + "[" + string.Join("|", x.Roles.Select(r => r.Name)) + "]"));
    throw new Exception("PROBE:" + s);
}
