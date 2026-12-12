// Lambdas/017-t6-probe-layout.cs: fix of 016 (IMobileFlowNode has no Name, so list screens by type). Layout blocks, placeholder names and inputs on a scratch screen, plus the default widgets of a new screen. Throw-probe, saves nothing (imports: [])
eSpace => {
    var layouts = eSpace.MobileFlows.Named("Layouts");
    var s = "layoutBlocks=" + string.Join(",", layouts.Nodes.OfType<OutSystems.Model.UI.Mobile.IMobileBlock>().Select(b => b.Name));
    var flow = eSpace.MobileFlows.Named("MainFlow");
    s += ";mainFlowScreens=" + string.Join(",", flow.Nodes.OfType<OutSystems.Model.UI.Mobile.IMobileScreen>().Select(x => x.Name));
    var scr = flow.CreateScreen("ZzProbeLayout");
    s += ";defaultWidgets=" + scr.Widgets.Count();
    var blk = layouts.Nodes.OfType<OutSystems.Model.UI.Mobile.IMobileBlock>().First();
    s += ";block=" + blk.Name + ";inputs=" + string.Join(",", blk.InputParameters.Select(p => p.Name));
    var inst = scr.CreateWidget<OutSystems.Model.UI.Mobile.Widgets.IMobileBlockInstanceWidget>();
    inst.SourceBlock = blk;
    s += ";placeholders=" + string.Join(",", inst.PlaceholdersContent.Select(p => p.Placeholder?.Name));
    throw new Exception("PROBE:" + s);
}
