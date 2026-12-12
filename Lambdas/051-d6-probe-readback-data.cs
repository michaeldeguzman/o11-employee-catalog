eSpace => {
    // Lambdas/051-d6-probe-readback-data.cs: throw-probe, saves nothing (redo of 039). Reads back names, variable type, sources, join type and condition, filter text and sort after lambda 050 (imports: [])
    var list = eSpace.MobileFlows.Named("MainFlow").Nodes.OfType<OutSystems.Model.UI.Mobile.IMobileScreen>().Named("Employee_List");
    var s = "aggregates=" + string.Join(",", list.ScreenAggregates.Select(a => a.Name));
    s += ";vars=" + string.Join(",", list.LocalVariables.Select(v => v.Name + ":" + v.DataType));
    var ge = list.ScreenAggregates.Named("GetEmployees");
    s += ";geSources=" + string.Join(",", ge.AsDatabaseAggregate.Sources.Select(x => x.Name));
    s += ";geJoins=" + string.Join("|", ge.AsDatabaseAggregate.Joins.Select(j => j.JoinType + " " + j.Condition));
    s += ";geFilters=" + ge.AsDatabaseAggregate.Filters.Count() + ":" + ge.AsDatabaseAggregate.Filters.ElementAt(0).Condition;
    var gd = list.ScreenAggregates.Named("GetDepartments");
    s += ";gdSources=" + string.Join(",", gd.AsDatabaseAggregate.Sources.Select(x => x.Name));
    s += ";gdSorts=" + gd.AsDatabaseAggregate.Sorts.Count() + ":" + string.Join(",", gd.AsDatabaseAggregate.Sorts.Select(x => x.ToString()));
    s += ";gdFetch=" + gd.Fetch + ";geMax=" + ge.MaxRecords;
    throw new Exception("PROBE:" + s);
}