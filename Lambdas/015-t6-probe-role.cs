// Lambdas/015-t6-probe-role.cs: can the referenced Staff role be added to a new screen's Roles, with Registered removed? Throw-probe on a scratch screen, saves nothing (imports: [])
eSpace => {
    var flow = eSpace.MobileFlows.Named("MainFlow");
    var scr = flow.CreateScreen("ZzProbeRole");
    var staff = eSpace.References.Named("EmployeeCatalog_CS").Roles.Named("Staff");
    var before = string.Join("|", scr.Roles.Select(r => r.Name));
    scr.Roles.Remove(eSpace.RegisteredRole);
    scr.Roles.Add(staff);
    var after = string.Join("|", scr.Roles.Select(r => r.Name));
    throw new Exception("PROBE:before=" + before + ";after=" + after);
}
