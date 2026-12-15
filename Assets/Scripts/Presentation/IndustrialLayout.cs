using UnityEngine;
using UnityEngine.UI;

namespace AirportBaggageSimulator
{
    /// <summary>One idempotent layout path for factory UI and previously saved prefabs.
    /// Uses existing serialized controls; never creates a controller or an engine.</summary>
    public static class IndustrialLayout
    {
        public static void Apply(BagflowUi ui)
        {
            RefreshPalette(ui);
            if (ui.transform.Find("IndustrialLayoutV1") != null) { Bind(ui); return; }
            UiBuilder.Node("IndustrialLayoutV1", ui.transform);
            var root = (RectTransform)ui.transform;
            Place(root.Find("Header"), .015f,.935f,.985f,.99f);
            Place(ui.World.transform,.015f,.16f,.715f,.92f);
            Place(ui.Dashboard.transform,.73f,.16f,.985f,.92f);
            Place(ui.Controls.transform,.015f,.015f,.985f,.145f);
            var subtitle = root.Find("Header/Subtitle").GetComponent<Text>();
            subtitle.text = "OPERAÇÕES DE BAGAGENS  /  LINHA 01"; subtitle.fontSize=17;
            Place(subtitle.transform,.19f,0,.65f,1);
            var clock=UiBuilder.Label(root.Find("Header"),"Clock","00:00,0",26,UiTheme.Text,TextAnchor.MiddleRight,FontStyle.Bold);
            Place(clock.transform,.65f,0,.77f,1);
            var world = ui.World.transform;
            // Flat floor with restrained markings gives context without adding simulation objects.
            var floor = UiBuilder.Box(world,"Floor",UiTheme.Hex("263C49"),false);
            UiBuilder.Stretch(floor.rectTransform,2,2,2,2); floor.transform.SetSiblingIndex(1);
            for(int i=1;i<12;i++) {
                var line=UiBuilder.Box(floor.transform,"FloorJoint",new Color(1,1,1,.025f),false);
                UiBuilder.Anchor(line.rectTransform,i/12f,0,i/12f,1);line.rectTransform.sizeDelta=new Vector2(1,0);
            }
            var title = UiBuilder.Label(world,"LineTitle","01  /  TRIAGEM AUTOMÁTICA",24,UiTheme.Text,TextAnchor.MiddleLeft,FontStyle.Bold);
            Place(title.transform,.035f,.90f,.65f,.97f);
            var note=UiBuilder.Label(world,"LineNote","Transporte → fila FIFO → inspeção → saída",17,UiTheme.TextDim);
            Place(note.transform,.035f,.84f,.68f,.9f);
            BuildProfiles(ui);
            Place(world.Find("Entry"),.025f,.38f,.14f,.66f);
            Place(world.Find("Belt"),.15f,.44f,.47f,.56f);
            Place(world.Find("Scanner"),.735f,.31f,.845f,.69f);
            Place(world.Find("Approved"),.895f,.56f,.985f,.93f);
            Place(world.Find("Flagged"),.895f,.07f,.985f,.44f);
            // Raised edge and visible tunnel distinguish the scanner from the dashboard cards.
            var machine=world.Find("Scanner");
            var tunnel=machine.Find("Bay").GetComponent<Image>();tunnel.color=UiTheme.Hex("0E2029");
            for(int i=0;i<5;i++) {
                var flap=UiBuilder.Box(tunnel.transform,"Curtain",new Color(.2f,.35f,.4f,.7f),false);
                UiBuilder.Anchor(flap.rectTransform,.02f,.08f+i*.17f,.12f,.18f+i*.17f);
            }
            var badge=UiBuilder.Label(world.Find("Approved"),"Outcome","OK",18,UiTheme.Good,TextAnchor.LowerRight,FontStyle.Bold);
            Place(badge.transform,.6f,0,.95f,.10f);
            badge=UiBuilder.Label(world.Find("Flagged"),"Outcome","!",22,UiTheme.Warn,TextAnchor.LowerRight,FontStyle.Bold);
            Place(badge.transform,.6f,0,.95f,.10f);
            Place(world.Find("Legend"),.20f,.27f,.85f,.32f);
            BuildDetails(ui);
            LayoutDashboard(ui);
            LayoutControls(ui);
            var banner=root.Find("Banner");Place(banner,.08f,.82f,.64f,.9f);
            Bind(ui);
        }

        private static void RefreshPalette(BagflowUi ui)
        {
            if (ui.transform.Find("IndustrialPaletteV2") != null) return;
            string[] oldHex={"0E1621","152130","1C2B3D","2B3C52","8FA1B5","F0524F"};
            Color[] current={UiTheme.Background,UiTheme.Panel,UiTheme.PanelAlt,UiTheme.Stroke,UiTheme.TextDim,UiTheme.Bad};
            foreach(var graphic in ui.GetComponentsInChildren<Graphic>(true))
                for(int i=0;i<oldHex.Length;i++) {
                    var old=UiTheme.Hex(oldHex[i]);var c=graphic.color;
                    if(Mathf.Abs(c.r-old.r)+Mathf.Abs(c.g-old.g)+Mathf.Abs(c.b-old.b)<.005f) {
                        var replacement=current[i];replacement.a=c.a;graphic.color=replacement;break;
                    }
                }
            UiBuilder.Node("IndustrialPaletteV2",ui.transform);
        }

        private static void Bind(BagflowUi ui)
        {
            var clock=ui.transform.Find("Header/Clock");
            if(clock!=null)ui.SetHeaderClock(clock.GetComponent<Text>());
            var profiles=ui.World.transform.Find("Profiles");
            if(profiles!=null)for(int i=0;i<4;i++) {
                int index=i; var button=profiles.Find("Profile"+i).GetComponent<Button>();
                button.onClick.RemoveAllListeners(); button.onClick.AddListener(()=>ui.Controls.ApplyPreset(index));
            }
            var label=ui.Controls.transform.Find("PresetStatus");
            if(label!=null) ui.Controls.SetPresetLabel(label.GetComponent<Text>());
            var details=ui.World.transform.Find("BagDetails");
            if(details!=null)ui.World.SetDetails(details.GetComponent<BaggageDetailsView>());
        }

        private static void BuildProfiles(BagflowUi ui)
        {
            var holder=UiBuilder.Node("Profiles",ui.World.transform);Place(holder,.035f,.73f,.70f,.81f);
            string[] names={"Didático","Baixa procura","Alta procura","Bloqueios frequentes"};
            for(int i=0;i<names.Length;i++) {
                Text caption;var button=UiBuilder.MakeButton(holder,"Profile"+i,names[i],UiTheme.PanelAlt,out caption);
                caption.fontSize=17;
                Place(button.transform,i*.25f,0,i*.25f+.235f,.85f);

                // The controls decide when a new configuration is accepted, not these shortcuts.
            }
        }

        private static void BuildDetails(BagflowUi ui)
        {
            var panel=UiBuilder.Box(ui.World.transform,"BagDetails",UiTheme.Panel);
            Place(panel.transform,.035f,.025f,.85f,.22f);
            var title=UiBuilder.Label(panel.transform,"Title","",18,UiTheme.Accent,TextAnchor.MiddleLeft,FontStyle.Bold);
            Place(title.transform,.025f,.67f,.975f,.96f);
            var text=UiBuilder.Label(panel.transform,"Content","",18,UiTheme.Text);
            Place(text.transform,.025f,.24f,.975f,.68f);
            var mean=UiBuilder.Label(panel.transform,"Mean","",16,UiTheme.TextDim);
            Place(mean.transform,.025f,.015f,.975f,.23f);
            var details=panel.gameObject.AddComponent<BaggageDetailsView>();details.Wire(title,text,mean);
            ui.World.SetDetails(details);
        }

        private static void LayoutDashboard(BagflowUi ui)
        {
            var node=ui.Dashboard.transform;
            var title=node.Find("Title").GetComponent<Text>();title.text="PAINEL DE OPERAÇÕES";title.fontSize=19;
            int[] primary={2,7,11,13};
            var cards=new System.Collections.Generic.List<Transform>();
            foreach(Transform child in node) if(child.name=="Card")cards.Add(child);
            for(int i=0;i<cards.Count;i++) {
                int order=System.Array.IndexOf(primary,i);
                var label=cards[i].Find("Label").GetComponent<Text>();
                var value=cards[i].Find("Value").GetComponent<Text>();
                if(order>=0) {
                    int row=order/2,col=order%2;
                    Place(cards[i],.04f+col*.48f,.64f-row*.20f,.48f+col*.48f,.82f-row*.20f);
                    value.fontSize=34;label.fontSize=16;
                } else {
                    int slot=0;for(int j=0;j<i;j++)if(System.Array.IndexOf(primary,j)<0)slot++;
                    int row=slot/2,col=slot%2;
                    Place(cards[i],.04f+col*.48f,.355f-row*.075f,.48f+col*.48f,.425f-row*.075f);
                    value.fontSize=22;label.fontSize=14;
                }
            }
            var note=UiBuilder.Label(node,"ModelNote","Cenário didático · segundos / kg\nPeso elevado não altera a triagem.",16,UiTheme.TextDim);
            Place(note.transform,.04f,.83f,.96f,.89f);
        }

        private static void LayoutControls(BagflowUi ui)
        {
            var c=ui.Controls.transform;c.Find("Title").gameObject.SetActive(false);
            Place(c.Find("MalasLabel"),.012f,.63f,.055f,.95f); Place(c.Find("MalasInput"),.059f,.57f,.115f,.96f);
            Place(c.Find("SeedLabel"),.13f,.63f,.17f,.95f); Place(c.Find("SeedInput"),.175f,.57f,.245f,.96f);
            Place(c.Find("ArrivalLabel"),.26f,.63f,.35f,.95f);Place(c.Find("Arrival"),.35f,.57f,.49f,.96f);
            Place(c.Find("SpeedLabel"),.515f,.63f,.59f,.95f);
            for(int i=0;i<4;i++) Place(c.Find("Speed"+SimulationControlPanel.Speeds[i]),.60f+i*.065f,.57f,.66f+i*.065f,.96f);
            Place(c.Find("Start"),.012f,.06f,.11f,.46f);Place(c.Find("PauseResume"),.12f,.06f,.23f,.46f);
            Place(c.Find("Reset"),.24f,.06f,.34f,.46f);Place(c.Find("Export"),.35f,.06f,.51f,.46f);
            Place(c.Find("Advanced"),.52f,.06f,.69f,.46f);
            Place(c.Find("Error"),.71f,.06f,.99f,.47f);Place(c.Find("ExportStatus"),.71f,.06f,.99f,.47f);
            var status=UiBuilder.Label(c,"PresetStatus","Perfil: Didático · parâmetros aplicados ao iniciar",16,UiTheme.TextDim);
            Place(status.transform,.86f,.53f,.99f,.97f);ui.Controls.SetPresetLabel(status);
        }

        private static void Place(Transform item,float x0,float y0,float x1,float y1)
        { if(item!=null)UiBuilder.Anchor((RectTransform)item,x0,y0,x1,y1); }
    }
}
