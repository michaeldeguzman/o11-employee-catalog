// Lambdas/001-t1-probe-timer.cs: can a Service module hold a Timer with the schedule "WhenPublished"? (imports: [])
eSpace => {
    var action = eSpace.CreateServerAction("ProbeTimerAction");
    var start = action.CreateNode<OutSystems.Model.Logic.Nodes.IStartNode>();
    var end = action.CreateNode<OutSystems.Model.Logic.Nodes.IEndNode>().ConnectedBelow(start);
    var timer = eSpace.CreateTimer("ProbeTimer");
    timer.Action = action;
    timer.Schedule = "WhenPublished";
    throw new Exception("PROBE:timers=" + eSpace.Timers.Count() + ";action=" + timer.Action.Name + ";schedule=" + timer.Schedule);
}
