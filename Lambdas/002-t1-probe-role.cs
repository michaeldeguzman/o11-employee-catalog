// Lambdas/002-t1-probe-role.cs: can the Staff role be made Public through the Model API? (imports: [])
eSpace => {
    var role = eSpace.CreateRole("ProbeRole");
    role.Public = true;
    throw new Exception("PROBE:role=" + role.Name + ";public=" + role.Public);
}
