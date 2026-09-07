using System;
using System.Collections;
using System.Collections.Generic;
using Coffee.UISoftMask;
using Meowdoku.Analytics;
using Meowdoku.Application;
using Meowdoku.Domain;
using Meowdoku.Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Meowdoku.Runtime
{
    public enum TutorialTargetType { Cell, Row, Column, NeighborCells, MultipleRects, BoardAndTargetCounter }
    public enum TutorialExpectedInput { None, SingleTap, DoubleTap, MarkX }
    public enum TutorialPanelPlacement { Top, Bottom }

    [Serializable]
    public sealed class GameplayTutorialStep
    {
        [TextArea(2, 5)] public string tutorialText;
        public TutorialTargetType targetType;
        public Vector2Int targetCell;
        public List<Vector2Int> additionalCells = new List<Vector2Int>();
        public bool blockInteraction = true;
        public TutorialExpectedInput expectedInput;
        public bool showHand;
        public TutorialPanelPlacement panelPlacement = TutorialPanelPlacement.Top;
        [Min(0f)] public float advanceDelay = 0.45f;
        public bool demonstrateCrosses;
    }

    public abstract class TutorialController : MonoBehaviour
    {
        [SerializeField] protected List<GameplayTutorialStep> steps = new List<GameplayTutorialStep>();
        protected int StepIndex { get; private set; }
        protected bool IsRunning { get; private set; }
        protected GameplayTutorialStep CurrentStep => StepIndex >= 0 && StepIndex < steps.Count ? steps[StepIndex] : null;

        public virtual void StartTutorial()
        {
            if (IsRunning || steps.Count == 0) return;
            StepIndex = 0;
            IsRunning = true;
            PresentStep(CurrentStep);
        }

        protected void AdvanceAfter(float delay)
        {
            if (IsRunning) StartCoroutine(AdvanceRoutine(delay));
        }

        protected void FinishTutorial()
        {
            if (!IsRunning) return;
            OnStepCompleted(StepIndex);
            IsRunning = false;
            OnTutorialFinished();
        }

        protected virtual void OnStepCompleted(int stepIndex) { }

        protected abstract void PresentStep(GameplayTutorialStep step);
        protected abstract void OnTutorialFinished();

        private IEnumerator AdvanceRoutine(float delay)
        {
            yield return new WaitForSecondsRealtime(Mathf.Max(0f, delay));
            if (!IsRunning) yield break;
            OnStepCompleted(StepIndex);
            StepIndex++;
            if (StepIndex >= steps.Count) FinishTutorial();
            else PresentStep(CurrentStep);
        }
    }

    public class GameplayTutorialController : TutorialController
    {
        private const int TutorialLevelIndex = 0;
        private const string TutorialLevelId = "level-01";
        private const int MaxSpotlights = 9;

        [Header("Scene references")]
        [SerializeField] private BoardPresenter boardPresenter;
        [SerializeField] private BoardView boardView;
        [SerializeField] private GameplayView gameplayView;
        [SerializeField] private RectTransform boardSpotlightTarget;
        [SerializeField] private RectTransform targetCounterSpotlightTarget;

        [Header("Presentation")]
        [SerializeField, Min(0f)] private float spotlightPadding = 9f;
        [SerializeField, Min(0.01f)] private float spotlightMoveDuration = 0.28f;

        [Header("Tutorial UI (Scene)")]
        [SerializeField] private GameObject tutorialLayer;
        [SerializeField] private TMP_Text tutorialText;
        [SerializeField] private TMP_Text stepText;
        [SerializeField] private TMP_Text handText;
        [SerializeField] private Button continueButton;
        [SerializeField] private CanvasGroup tutorialPanelGroup;
        [SerializeField] private List<RectTransform> spotlightRects = new List<RectTransform>();

        private GameController gameController;
        private UserData userData;
        private GameplayLevelContext levelContext;
        private RectTransform canvasRect;
        private readonly List<Vector2> spotlightStarts = new List<Vector2>();
        private readonly List<Vector2> spotlightStartSizes = new List<Vector2>();
        private readonly List<Vector2> spotlightTargets = new List<Vector2>();
        private readonly List<Vector2> spotlightTargetSizes = new List<Vector2>();
        private readonly HashSet<CellIndex> allowedCells = new HashSet<CellIndex>();
        private float spotlightTween;

        [Inject]
        private void Construct(GameController controller, UserData data, GameplayLevelContext context)
        {
            gameController = controller;
            userData = data;
            levelContext = context;
        }

        private void Start()
        {
            Test();
        }

        void Test()
        {
            if (!ValidateReferences()) { enabled = false; return; }
            InitializeSpotlightState();
            continueButton.onClick.RemoveListener(ContinuePressed);
            continueButton.onClick.AddListener(ContinuePressed);
            if (!ShouldRun()) { tutorialLayer.SetActive(false); enabled = false; return; }
            gameController.CellChecked += HandleCellChecked;
            boardPresenter.InputEnabled = false;
            StartCoroutine(BeginWhenLayoutIsReady());
        }

        private IEnumerator BeginWhenLayoutIsReady()
        {
            for (var frame = 0; frame < 120; frame++)
            {
                Canvas.ForceUpdateCanvases();
                var firstTarget = boardView.GetCellRect(new CellIndex(2, 0));
                if (boardView.Width == 5 && boardView.Height == 5 && firstTarget != null && firstTarget.rect.width > 1f)
                    break;
                yield return null;
            }
            yield return new WaitForEndOfFrame();
            Canvas.ForceUpdateCanvases();
            StartTutorial();
        }

        private void LateUpdate()
        {
            if (IsRunning && CurrentStep != null)
                RefreshSpotlightTargets(ResolveTargets(CurrentStep));
            UpdateSpotlights();
            if (handText != null && handText.gameObject.activeSelf)
            {
                var pulse = 1f + Mathf.Sin(Time.unscaledTime * 6f) * 0.08f;
                handText.rectTransform.localScale = Vector3.one * pulse;
            }
        }

        private void OnDestroy()
        {
            if (gameController != null) gameController.CellChecked -= HandleCellChecked;
            RestoreGameplay();
        }

        protected override void PresentStep(GameplayTutorialStep step)
        {
            StopAllCoroutines();
            tutorialLayer.SetActive(true);
            tutorialLayer.transform.SetAsLastSibling();
            tutorialText.text = step.tutorialText;
            stepText.text = string.Format("{0}/{1}", StepIndex + 1, steps.Count);

            var targets = ResolveTargets(step);
            MoveSpotlights(targets);
            ConfigureInput(step);

            continueButton.gameObject.SetActive(step.expectedInput == TutorialExpectedInput.None);
            SetButtonLabel(continueButton, StepIndex == steps.Count - 1 ? "TIẾP TỤC" : "ĐÃ HIỂU");
            handText.gameObject.SetActive(step.showHand && targets.Count > 0);
            if (handText.gameObject.activeSelf) PositionHand(targets[0]);
            if (step.demonstrateCrosses) StartCoroutine(DemonstrateCrosses(step));
            StartCoroutine(PlayStepTransition(step));
        }

        protected override void OnTutorialFinished()
        {
            tutorialLayer.SetActive(false);
            RestoreGameplay();
            gameController.CellChecked -= HandleCellChecked;
            enabled = false;
        }

        protected override void OnStepCompleted(int stepIndex)
        {
            EventTracking.Instance?.TutorialStepCompleted(stepIndex + 1);
        }

        private bool ShouldRun()
        {
            return levelContext != null
                   && levelContext.LevelIndex == TutorialLevelIndex && levelContext.LevelId == TutorialLevelId
                   && levelContext.LevelAsset.width == 5 && levelContext.LevelAsset.height == 5;
        }

        private bool ValidateReferences()
        {
            canvasRect = transform as RectTransform;
            if (canvasRect != null && boardPresenter != null && boardView != null && gameplayView != null
                && tutorialLayer != null && tutorialText != null && stepText != null && handText != null
                && continueButton != null && tutorialPanelGroup != null
                && boardSpotlightTarget != null && targetCounterSpotlightTarget != null
                && spotlightRects.Count >= MaxSpotlights && steps.Count > 0) return true;
            Debug.LogError("GameplayTutorialController is missing scene references.", this);
            return false;
        }

        private void ConfigureInput(GameplayTutorialStep step)
        {
            allowedCells.Clear();
            foreach (var index in ResolveCellIndices(step)) allowedCells.Add(index);
            var expectsInput = step.expectedInput != TutorialExpectedInput.None;
            boardPresenter.CancelInput();
            boardPresenter.SuppressSingleTap = step.expectedInput == TutorialExpectedInput.DoubleTap;
            boardPresenter.InputEnabled = expectsInput;
            boardPresenter.InputFilter = expectsInput ? new Func<CellIndex, bool>(index => allowedCells.Contains(index)) : null;
            SetGameplayButtonsInteractable(false);
        }

        private void RestoreGameplay()
        {
            if (boardPresenter != null) { boardPresenter.CancelInput(); boardPresenter.SuppressSingleTap = false; boardPresenter.InputFilter = null; boardPresenter.InputEnabled = true; }
            SetGameplayButtonsInteractable(true);
        }

        private void SetGameplayButtonsInteractable(bool value)
        {
            if (gameplayView == null) return;
            if (gameplayView.hintButton != null) gameplayView.hintButton.interactable = value;
            if (gameplayView.homeButton != null) gameplayView.homeButton.interactable = value;
            if (gameplayView.settingButton != null) gameplayView.settingButton.interactable = value;
        }

        private void HandleCellChecked(CellIndex index, CellCheckResult result)
        {
            var step = CurrentStep;
            if (!IsRunning || step == null || step.expectedInput != TutorialExpectedInput.DoubleTap) return;
            if (!allowedCells.Contains(index) || result != CellCheckResult.CorrectCat) return;
            boardPresenter.InputEnabled = false;
            AdvanceAfter(step.advanceDelay);
        }

        private IEnumerator DemonstrateCrosses(GameplayTutorialStep step)
        {
            yield return new WaitForSecondsRealtime(0.35f);
            gameController.ApplyTutorialCrosses(ResolveCellIndices(step));
        }

        private void ContinuePressed()
        {
            if (StepIndex == steps.Count - 1) FinishTutorial();
            else AdvanceAfter(CurrentStep.advanceDelay);
        }

        private List<CellIndex> ResolveCellIndices(GameplayTutorialStep step)
        {
            var result = new List<CellIndex>();
            var target = new CellIndex(step.targetCell.x, step.targetCell.y);
            switch (step.targetType)
            {
                case TutorialTargetType.Cell: result.Add(target); break;
                case TutorialTargetType.Row:
                    for (var x = 0; x < boardView.Width; x++) result.Add(new CellIndex(x, target.Y));
                    break;
                case TutorialTargetType.Column:
                    for (var y = 0; y < boardView.Height; y++) result.Add(new CellIndex(target.X, y));
                    break;
                case TutorialTargetType.NeighborCells:
                    for (var y = target.Y - 1; y <= target.Y + 1; y++)
                    for (var x = target.X - 1; x <= target.X + 1; x++)
                        if ((x != target.X || y != target.Y) && x >= 0 && x < boardView.Width && y >= 0 && y < boardView.Height)
                            result.Add(new CellIndex(x, y));
                    break;
                case TutorialTargetType.MultipleRects:
                    result.Add(target);
                    for (var i = 0; i < step.additionalCells.Count; i++)
                        result.Add(new CellIndex(step.additionalCells[i].x, step.additionalCells[i].y));
                    break;
            }
            return result;
        }

        private List<RectTransform> ResolveTargets(GameplayTutorialStep step)
        {
            if (step.targetType == TutorialTargetType.BoardAndTargetCounter)
                return new List<RectTransform> { boardSpotlightTarget, targetCounterSpotlightTarget };

            var cells = ResolveCellIndices(step);
            var result = new List<RectTransform>();
            if (step.targetType == TutorialTargetType.Row || step.targetType == TutorialTargetType.Column)
            {
                var proxy = CreateBoundsProxy(cells);
                if (proxy != null) result.Add(proxy);
                return result;
            }
            for (var i = 0; i < cells.Count; i++)
            {
                var rect = boardView.GetCellRect(cells[i]);
                if (rect != null) result.Add(rect);
            }
            return result;
        }

        private RectTransform CreateBoundsProxy(List<CellIndex> cells)
        {
            if (cells.Count == 0) return null;
            var min = new Vector2(float.MaxValue, float.MaxValue);
            var max = new Vector2(float.MinValue, float.MinValue);
            for (var i = 0; i < cells.Count; i++)
            {
                var rect = boardView.GetCellRect(cells[i]);
                if (rect == null) continue;
                var bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(spotlightRects[0].parent, rect);
                min = Vector2.Min(min, bounds.min);
                max = Vector2.Max(max, bounds.max);
            }
            var proxy = spotlightRects[MaxSpotlights - 1];
            proxy.anchoredPosition = (min + max) * 0.5f;
            proxy.sizeDelta = max - min;
            return proxy;
        }

        private void MoveSpotlights(List<RectTransform> targets)
        {
            spotlightTween = 0f;
            for (var i = 0; i < MaxSpotlights; i++)
            {
                var hole = spotlightRects[i];
                spotlightStarts[i] = hole.anchoredPosition;
                spotlightStartSizes[i] = hole.sizeDelta;
                if (i < targets.Count)
                {
                    var bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(spotlightRects[i].parent, targets[i]);
                    spotlightTargets[i] = bounds.center;
                    spotlightTargetSizes[i] = (Vector2)bounds.size + Vector2.one * spotlightPadding * 2f;
                    hole.gameObject.SetActive(true);
                }
                else { spotlightTargets[i] = hole.anchoredPosition; spotlightTargetSizes[i] = Vector2.zero; }
            }
        }

        private void RefreshSpotlightTargets(List<RectTransform> targets)
        {
            for (var i = 0; i < MaxSpotlights; i++)
            {
                if (i < targets.Count)
                {
                    var bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(spotlightRects[i].parent, targets[i]);
                    spotlightTargets[i] = bounds.center;
                    spotlightTargetSizes[i] = (Vector2)bounds.size + Vector2.one * spotlightPadding * 2f;
                    spotlightRects[i].gameObject.SetActive(true);
                }
                else
                {
                    spotlightTargetSizes[i] = Vector2.zero;
                }
            }
        }

        private void UpdateSpotlights()
        {
            if (spotlightRects.Count == 0) return;
            if (spotlightTween >= 1f)
            {
                for (var i = 0; i < spotlightRects.Count; i++)
                {
                    spotlightRects[i].anchoredPosition = spotlightTargets[i];
                    spotlightRects[i].sizeDelta = spotlightTargetSizes[i];
                    spotlightRects[i].gameObject.SetActive(spotlightTargetSizes[i] != Vector2.zero);
                }
                return;
            }
            spotlightTween = Mathf.Clamp01(spotlightTween + Time.unscaledDeltaTime / spotlightMoveDuration);
            var t = 1f - Mathf.Pow(1f - spotlightTween, 3f);
            for (var i = 0; i < spotlightRects.Count; i++)
            {
                var hole = spotlightRects[i];
                hole.anchoredPosition = Vector2.LerpUnclamped(spotlightStarts[i], spotlightTargets[i], t);
                hole.sizeDelta = Vector2.LerpUnclamped(spotlightStartSizes[i], spotlightTargetSizes[i], t);
                if (spotlightTween >= 1f && spotlightTargetSizes[i] == Vector2.zero) hole.gameObject.SetActive(false);
            }
        }

        private void PositionHand(RectTransform target)
        {
            var bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(canvasRect, target);
            handText.rectTransform.anchoredPosition = (Vector2)bounds.center + new Vector2(0f, -bounds.extents.y - 28f);
        }

        private IEnumerator PlayStepTransition(GameplayTutorialStep step)
        {
            var panel = tutorialPanelGroup.transform as RectTransform;
            var startAnchorMin = panel.anchorMin;
            var startAnchorMax = panel.anchorMax;
            var targetAnchorMin = step.panelPlacement == TutorialPanelPlacement.Bottom
                ? new Vector2(0.06f, 0.04f)
                : new Vector2(0.06f, 0.69f);
            var targetAnchorMax = step.panelPlacement == TutorialPanelPlacement.Bottom
                ? new Vector2(0.94f, 0.27f)
                : new Vector2(0.94f, 0.94f);
            tutorialPanelGroup.alpha = 0f;
            panel.localScale = new Vector3(0.94f, 0.94f, 1f);
            var elapsed = 0f;
            const float duration = 0.24f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                var t = Mathf.Clamp01(elapsed / duration);
                var eased = 1f - Mathf.Pow(1f - t, 3f);
                tutorialPanelGroup.alpha = eased;
                panel.localScale = Vector3.LerpUnclamped(new Vector3(0.94f, 0.94f, 1f), Vector3.one, eased);
                panel.anchorMin = Vector2.LerpUnclamped(startAnchorMin, targetAnchorMin, eased);
                panel.anchorMax = Vector2.LerpUnclamped(startAnchorMax, targetAnchorMax, eased);
                yield return null;
            }
            tutorialPanelGroup.alpha = 1f;
            panel.localScale = Vector3.one;
            panel.anchorMin = targetAnchorMin;
            panel.anchorMax = targetAnchorMax;
        }

        private void InitializeSpotlightState()
        {
            spotlightStarts.Clear();
            spotlightStartSizes.Clear();
            spotlightTargets.Clear();
            spotlightTargetSizes.Clear();
            for (var i = 0; i < spotlightRects.Count; i++)
            {
                spotlightStarts.Add(Vector2.zero);
                spotlightStartSizes.Add(Vector2.zero);
                spotlightTargets.Add(Vector2.zero);
                spotlightTargetSizes.Add(Vector2.zero);
            }
        }

        private static void SetButtonLabel(Button button, string value)
        {
            var label = button.GetComponentInChildren<TMP_Text>();
            if (label != null) label.text = value;
        }
    }

    public sealed class MeowdokuTutorial : GameplayTutorialController { }
}
