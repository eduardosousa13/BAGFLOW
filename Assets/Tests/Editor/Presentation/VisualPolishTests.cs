using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace AirportBaggageSimulator.Tests
{
    public sealed class VisualPolishTests
    {
        private GameObject integration;
        private BagflowUi ui;
        private SimulationController controller;
        [SetUp] public void SetUp()
        {
            integration=new GameObject("visual tests");controller=integration.AddComponent<SimulationController>();
            ui=BagflowUiFactory.Build();
            controller.Bind(new SimulationEngine(),ui.World,ui.Dashboard,ui.Controls);
        }
        [TearDown] public void TearDown()
        {
            Object.DestroyImmediate(ui.gameObject);Object.DestroyImmediate(integration);
        }
        private static SimulationSnapshot Snapshot(params BagRecord[] bags)
        {
            return new SimulationSnapshot { Bags=bags, SimulationTimeSeconds=1, Metrics=new SimulationMetrics { Created=bags.Length } };
        }
        [Test] public void LayoutUpgradeIsIdempotentAndProfilesStillEmitRealConfigurations()
        {
            int count=ui.GetComponentsInChildren<Transform>(true).Length;
            IndustrialLayout.Apply(ui);IndustrialLayout.Apply(ui);
            Assert.AreEqual(count,ui.GetComponentsInChildren<Transform>(true).Length);
            ui.World.transform.Find("Profiles/Profile1").GetComponent<Button>().onClick.Invoke();
            SimulationConfig config;string error;
            Assert.IsTrue(ui.Controls.TryReadConfig(out config,out error),error);
            Assert.AreEqual(10,config.MeanArrivalIntervalSeconds);
            Assert.AreEqual(8,config.MeanInspectionSeconds);
            ui.World.transform.Find("Profiles/Profile3").GetComponent<Button>().onClick.Invoke();
            Assert.IsTrue(ui.Controls.TryReadConfig(out config,out error),error);
            Assert.AreEqual(1.0/20,config.BlockageRatePerSecond);
        }
        [Test] public void MarkerUsesAcceptedConfigurationAndResetIgnoresUnappliedFormEdits()
        {
            ui.Controls.Fields.HeavyThreshold.text="10";ui.Controls.ClickStart();
            Assert.AreEqual(10,ui.World.HeavyThreshold);
            ui.Controls.ClickPauseResume();
            ui.Controls.Fields.HeavyThreshold.text="30";
            ui.Controls.Fields.BaggageCount.text="501";ui.Controls.ClickStart();
            Assert.AreEqual(10,ui.World.HeavyThreshold,"Rejected start cannot change active threshold");
            ui.Controls.ClickReset();Assert.AreEqual(10,ui.World.HeavyThreshold);
            var records=new[]{new BagRecord { Id=1,WeightKg=9,State=BagState.Transporting },
                new BagRecord { Id=2,WeightKg=10,State=BagState.Transporting },
                new BagRecord { Id=3,WeightKg=11,State=BagState.Transporting }};
            ui.World.Render(Snapshot(records));
            for(int i=1;i<=3;i++) {
                BaggageSpriteView view;Assert.IsTrue(ui.World.TryGetView(i,out view));Assert.AreEqual(i==3,view.IsHeavy);
            }
        }
        [Test] public void SelectionReadsOnlyVisibleRecordsAndClearsWhenPoolReleasesThem()
        {
            var bag=new BagRecord { Id=1,WeightKg=24,State=BagState.Transporting,NominalTransportSeconds=9 };
            var future=new BagRecord { Id=2,WeightKg=32,State=BagState.Scheduled };
            ui.World.Render(Snapshot(bag,future));ui.World.SelectBag(1);
            Assert.AreEqual(1,ui.World.SelectedBagId);
            StringAssert.Contains("24,0 kg",ui.World.Details.Content);
            StringAssert.Contains("Ainda não iniciada",ui.World.Details.Content);
            ui.World.SelectBag(2);Assert.AreEqual(-1,ui.World.SelectedBagId);
            ui.World.SelectBag(1);ui.World.Render(Snapshot());Assert.AreEqual(-1,ui.World.SelectedBagId);
            bag.Id=3;bag.WeightKg=12;ui.World.Render(Snapshot(bag));
            BaggageSpriteView reused;Assert.IsTrue(ui.World.TryGetView(3,out reused));
            Assert.IsFalse(reused.IsSelected);Assert.IsFalse(reused.IsHeavy);
        }
        [Test] public void PausedResizeUpdatesBagTargetsWithoutResumingAnimation()
        {
            var bag=new BagRecord { Id=1,State=BagState.Transporting,TransportProgress01=.5 };
            ui.World.Render(Snapshot(bag));ui.World.SetRunning(false);
            BaggageSpriteView view;Assert.IsTrue(ui.World.TryGetView(1,out view));
            var layer=(RectTransform)ui.World.transform.Find("BagLayer");
            layer.sizeDelta += new Vector2(200,100);
            ui.World.Animate(.1f);
            var target=ui.World.ToLayer(Vector2.Lerp(WorldLayout.BeltStart,WorldLayout.BeltEnd,.5f));
            Assert.AreEqual(target.x,view.Target.x,.01f);Assert.AreEqual(target.y,view.Target.y,.01f);
            Assert.AreEqual(view.Target,view.Position);
        }

        [Test] public void PauseFreezesPositionsAndShowsPauseWithoutChangingDomainTime()
        {
            ui.Controls.ClickStart();controller.Advance(1);
            ui.Controls.ClickPauseResume();
            Assert.AreEqual("EM PAUSA",ui.Dashboard.Status);
            string clock=ui.Dashboard.SimulatedTimeText;
            var views=ui.World.GetComponentsInChildren<BaggageSpriteView>().Where(v=>v.gameObject.activeInHierarchy).ToArray();
            var positions=views.Select(v=>v.Position).ToArray();
            for(int i=0;i<20;i++)ui.World.Animate(.1f);
            CollectionAssert.AreEqual(positions,views.Select(v=>v.Position).ToArray());
            controller.Advance(100);Assert.AreEqual(clock,ui.Dashboard.SimulatedTimeText);
        }
    }
}
