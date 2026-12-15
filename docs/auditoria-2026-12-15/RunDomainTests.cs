using System;
using System.Collections.Generic;
using NUnit.Framework.Api;
using NUnit.Framework.Internal;
public static class RunDomainTests {
 public static int Main() {
  var runner = new NUnitTestAssemblyRunner(new DefaultTestAssemblyBuilder());
  runner.Load(typeof(AirportBaggageSimulator.Tests.ProbabilityTests).Assembly, new Dictionary<string, object>());
  var result = runner.Run(TestListener.NULL, TestFilter.Empty);
  System.IO.File.WriteAllText("/tmp/bagflow-audit-20261215/domain-tests.xml", result.ToXml(true).OuterXml);
  Console.WriteLine("TOTAL="+(result.PassCount+result.FailCount+result.SkipCount+result.InconclusiveCount)+" PASS="+result.PassCount+" FAIL="+result.FailCount+" SKIP="+result.SkipCount);
  return result.FailCount==0 ? 0:1;
 }
}
