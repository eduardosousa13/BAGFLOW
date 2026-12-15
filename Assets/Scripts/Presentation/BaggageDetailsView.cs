using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

namespace AirportBaggageSimulator
{
    /// <summary>Read-only details of an actually visible bag; Scheduled records are never exposed here.</summary>
    public sealed class BaggageDetailsView : MonoBehaviour
    {
        [SerializeField] private Text heading, content, summary;
        private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("pt-PT");
        public string Content { get { return content == null ? "" : content.text; } }
        internal void Wire(Text title, Text body, Text mean) { heading = title; content = body; summary = mean; Clear(); }
        public void Clear()
        {
            heading.text = "BAGAGEM EM DETALHE";
            content.text = "Selecione uma mala na linha para consultar o peso e a inspeção.";
        }
        public void Render(BagRecord bag, double threshold, double meanWeight, int created)
        {
            summary.text = created == 0 ? "Peso médio das malas criadas: —" :
                "Peso médio das malas criadas: " + meanWeight.ToString("0.0", Culture) + " kg  ·  " + created + " malas";
            if (bag == null) { Clear(); return; }
            heading.text = "MALA #" + bag.Id + "  /  " + UiTheme.StateLabel(bag.State).ToUpperInvariant();
            string inspection = bag.ScanStartTimeSeconds.HasValue ? bag.InspectionSeconds.ToString("0.00", Culture) + " s (sorteada)" : "Ainda não iniciada";
            content.text = "Peso  " + bag.WeightKg.ToString("0.0", Culture) + " kg" +
                (bag.WeightKg > threshold ? "  ·  PESO ELEVADO" : "") +
                "    |    Limiar  " + threshold.ToString("0.0", Culture) + " kg\n" +
                "Transporte nominal  " + bag.NominalTransportSeconds.ToString("0.00", Culture) + " s    |    Inspeção  " + inspection;
        }
    }
}
