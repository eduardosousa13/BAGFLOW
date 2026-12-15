using System;
using UnityEngine.EventSystems;
using UnityEngine;
using UnityEngine.UI;

namespace AirportBaggageSimulator
{
    /// <summary>Visual of one bag. Pure presentation: it only mirrors values handed over by
    /// BaggageWorldView (which reads them from the engine snapshot) and eases towards its target.</summary>
    [DisallowMultipleComponent]
    public sealed class BaggageSpriteView : MonoBehaviour, IPointerClickHandler
    {
        private const float FollowRate = 16f;
        private const float AppearSeconds = 0.25f;

        [SerializeField] private RectTransform rect;
        [SerializeField] private Image body;
        [SerializeField] private Image strap;
        [SerializeField] private Text idLabel;
        [SerializeField] private RectTransform progressBack;
        [SerializeField] private Image progressFill;

        [SerializeField] private Text heavyLabel, resultLabel;
        [SerializeField] private Outline selection;
        public Action<int> Clicked;
        public bool IsHeavy { get; private set; }
        public bool IsSelected { get; private set; }
        public void OnPointerClick(PointerEventData data) { Clicked?.Invoke(BagId); }
        public void SetWeight(double weight, double threshold) { EnsureAppearance(); IsHeavy = weight > threshold; heavyLabel.gameObject.SetActive(IsHeavy); }
        public void SetSelected(bool value) { EnsureAppearance(); IsSelected = value; selection.enabled = value; }
        public void PrepareAppearance() { EnsureAppearance(); }
        private void EnsureAppearance()
        {
            if (heavyLabel != null) return;
            body.raycastTarget = true;
            selection = body.GetComponent<Outline>();
            if (selection == null) selection = body.gameObject.AddComponent<Outline>();
            selection.effectColor = Color.white; selection.effectDistance = new Vector2(3, -3); selection.enabled = false;
            var handle = UiBuilder.Box(transform, "Handle", UiTheme.Stroke);
            UiBuilder.Anchor(handle.rectTransform, .34f, .94f, .66f, 1.12f);
            for (int i = 0; i < 2; i++) {
                var wheel = UiBuilder.Box(transform, "Wheel", UiTheme.Background);
                UiBuilder.Anchor(wheel.rectTransform, .12f + i*.63f, -.10f, .25f + i*.63f, .10f);
            }
            for (int i = 0; i < 2; i++) {
                var rib = UiBuilder.Box(transform, "Rib", new Color(1,1,1,.12f), false);
                UiBuilder.Anchor(rib.rectTransform, .25f+i*.4f, .22f, .29f+i*.4f, .8f);
            }
            heavyLabel = UiBuilder.Label(transform,"Heavy","H",11,UiTheme.Background,TextAnchor.MiddleCenter,FontStyle.Bold);
            var badge = heavyLabel.gameObject.AddComponent<Outline>(); badge.effectColor=UiTheme.Warn; badge.effectDistance=new Vector2(1,1);
            UiBuilder.Anchor(heavyLabel.rectTransform,.72f,.68f,1.08f,1.16f);
            heavyLabel.gameObject.SetActive(false);
            resultLabel = UiBuilder.Label(transform,"Result","",10,Color.white,TextAnchor.LowerRight,FontStyle.Bold);
            UiBuilder.Anchor(resultLabel.rectTransform,.55f,.08f,.96f,.45f);
            idLabel.transform.SetAsLastSibling();
        }

        private float appear;
        private float pulse;
        private float progress;

        public int BagId { get; private set; }
        public BagState State { get; private set; }
        public Vector2 Target { get; private set; }
        public Vector2 Position { get { return rect.anchoredPosition; } }
        public Color BodyColor { get { return body.color; } }
        public bool ProgressVisible { get { return progressBack.gameObject.activeSelf; } }
        public float Progress { get { return progress; } }
        /// <summary>Render pass in which the world view last saw this bag (used to release stale views).</summary>
        public int Stamp { get; set; }

        internal void Wire(RectTransform rectTransform, Image bodyImage, Image strapImage, Text label,
            RectTransform barBack, Image barFill)
        {
            rect = rectTransform; body = bodyImage; strap = strapImage; idLabel = label;
            progressBack = barBack; progressFill = barFill;
        }

        public void SetSize(Vector2 size)
        {
            rect.sizeDelta = size;
            int fontSize = Mathf.Clamp(Mathf.RoundToInt(size.y * 0.5f), 9, 22);
            idLabel.resizeTextMaxSize = fontSize;
        }

        /// <summary>Called when a view is (re)acquired for a bag.</summary>
        public void Begin(int bagId, BagState state)
        {
            EnsureAppearance();
            SetSelected(false);
            IsHeavy = false; heavyLabel.gameObject.SetActive(false);
            BagId = bagId;
            State = state;
            appear = 0f;
            pulse = 0f;
            idLabel.text = bagId.ToString();
            ApplyState(state);
            SetProgress(0f, false);
        }

        public void ChangeState(BagState state)
        {
            if (state == State) return;
            State = state;
            ApplyState(state);
            pulse = 1f;
        }

        private void ApplyState(BagState state)
        {
            body.color = UiTheme.StateColor(state);
            strap.color = new Color(0f, 0f, 0f, 0.22f + (BagId % 3) * .06f);
            if (resultLabel != null) resultLabel.text = state == BagState.Approved ? "OK" : state == BagState.Flagged ? "!" : "";
        }

        public void SnapTo(Vector2 position) { rect.anchoredPosition = position; }

        public void SetTarget(Vector2 target, bool snap)
        {
            Target = target;
            if (snap) rect.anchoredPosition = target;
        }

        public void SetProgress(float value01, bool visible)
        {
            progress = Mathf.Clamp01(value01);
            if (progressBack.gameObject.activeSelf != visible) progressBack.gameObject.SetActive(visible);
            if (visible) progressFill.rectTransform.anchorMax = new Vector2(progress, 1f);
        }

        public void Freeze() { rect.anchoredPosition = Target; appear = 1; pulse = 0; rect.localScale = Vector3.one; }

        public void Animate(float dt)
        {
            Vector2 position = rect.anchoredPosition;
            if ((position - Target).sqrMagnitude > 0.01f)
                rect.anchoredPosition = Vector2.Lerp(position, Target, 1f - Mathf.Exp(-FollowRate * dt));
            else
                rect.anchoredPosition = Target;
            if (appear < 1f) appear = Mathf.Min(1f, appear + dt / AppearSeconds);
            if (pulse > 0f) pulse = Mathf.Max(0f, pulse - dt * 4f);
            float ease = 1f - (1f - appear) * (1f - appear);
            float scale = Mathf.Lerp(0.5f, 1f, ease) * (1f + 0.18f * pulse);
            rect.localScale = new Vector3(scale, scale, 1f);
        }
    }
}
