using System;
using System.IO;
using System.Linq;
using AirportBaggageSimulator;
public static class AuditExperiments {
 static string F(double x) { return x.ToString("R",System.Globalization.CultureInfo.InvariantCulture); }
 public static int Main() {
  foreach(var mode in new[]{ArrivalMode.Constant,ArrivalMode.Exponential}) foreach(int n in new[]{1,60,500}) {
   var r=ValidationBatchRunner.Run(new SimulationConfig{BaggageCount=n,ArrivalMode=mode});
   if(r.Metrics.Completed!=n || r.Metrics.Approved+r.Metrics.Flagged!=n) throw new Exception("Conservation");
   Console.WriteLine("SMOKE "+mode+" N="+n+" time="+F(r.EndTimeSeconds)+" approved="+r.Metrics.Approved+" flagged="+r.Metrics.Flagged);
  }
  foreach(var mode in new[]{ArrivalMode.Constant,ArrivalMode.Exponential}) {
   string reference=null;
   foreach(double speed in new[]{1.0,20.0}) {
    var engine=new SimulationEngine(); var session=new SimulationSession(engine);
    var cfg=new SimulationConfig{BaggageCount=60,ArrivalMode=mode,PlaybackSpeed=speed};
    session.Start(cfg);
    while(session.IsRunning)session.Advance(.37);
    string csv=SimulationExporter.BagsCsv(engine.GetBagRecords())+SimulationExporter.EventsCsv(engine.GetEventRecords());
    if(reference!=null && reference!=csv) throw new Exception("Playback mismatch"); reference=csv;
    session.Reset(); if(session.IsRunning || session.Snapshot.SimulationTimeSeconds!=0)throw new Exception("Reset");
    session.Resume(); while(session.IsRunning)session.Advance(.13);
    if(reference!=SimulationExporter.BagsCsv(engine.GetBagRecords())+SimulationExporter.EventsCsv(engine.GetEventRecords()))throw new Exception("Replay mismatch");
   }
   Console.WriteLine("REPLAY "+mode+" speed1/20 reset identical");
  }
  using(var w=new StreamWriter("/tmp/bagflow-audit-20261215/paired-scenarios.csv")) {
   w.WriteLine("scenario,seed,arrival_mean,inspection_mean,arrival_mode,blockage_rate,wait,total,end,observed_transport,blocked,utilization");
   foreach(string name in new[]{"baseline","baseline_no_blocks","low_demand","low_demand_no_blocks","low_demand_frequent","service4","service4_no_blocks","service4_exp","service4_exp_no_blocks"}) {
    for(int i=0;i<300;i++) {
     var c=new SimulationConfig{Seed=400000+i};
     if(name.StartsWith("low_demand"))c.MeanArrivalIntervalSeconds=10;
     if(name.StartsWith("service4"))c.MeanInspectionSeconds=4;
     if(name.Contains("exp"))c.ArrivalMode=ArrivalMode.Exponential;
     if(name.Contains("no_blocks"))c.BlockageRatePerSecond=0;
     if(name.Contains("frequent"))c.BlockageRatePerSecond=1.0/20;
     var r=ValidationBatchRunner.Run(c);var m=r.Metrics;
     w.WriteLine(string.Join(",",new[]{name,c.Seed.ToString(),F(c.MeanArrivalIntervalSeconds),F(c.MeanInspectionSeconds),c.ArrivalMode.ToString(),F(c.BlockageRatePerSecond),F(m.MeanQueueWaitSeconds),F(m.MeanTotalSeconds),F(r.EndTimeSeconds),F(r.Bags.Average(b=>b.ObservedTransportSeconds)),F(m.TotalBlockedSeconds),F(m.ScannerUtilization)}));
    }
    w.Flush(); Console.WriteLine("PAIRED "+name+" 300 completed");
   }
  }
  return 0;
 }
}
