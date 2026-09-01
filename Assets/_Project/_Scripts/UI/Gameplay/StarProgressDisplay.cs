using Meowdoku.Application;
using TMPro;
using UnityEngine;

namespace Meowdoku.Gameplay
{
    public sealed class StarProgressDisplay : MonoBehaviour
    {
        [Header("Progress")]
        [SerializeField] private SliderAnimation slider;
        [SerializeField] private StarDisplay stars;

        [Header("Score Milestones")]
        [SerializeField] private TMP_Text oneStarScoreText;
        [SerializeField] private TMP_Text twoStarScoreText;
        [SerializeField] private TMP_Text threeStarScoreText;

        private int _displayedScore = int.MinValue;
        private int _displayedStars = int.MinValue;
        private int _oneStarScore = int.MinValue;
        private int _twoStarScore = int.MinValue;
        private int _threeStarScore = int.MinValue;
        private readonly Vector3[] _trackCorners = new Vector3[4];

        public void Refresh(GameplayScoreState state)
        {
            if (state == null)
                return;

            RefreshMilestones(state);

            if (_displayedScore != state.Score)
            {
                bool animated = _displayedScore != int.MinValue;
                _displayedScore = state.Score;
                slider?.SetValue(CalculateSliderValue(state), animated);
            }

            int earnedStars = CalculateEarnedStars(state);
            if (_displayedStars != earnedStars)
            {
                bool animated = _displayedStars != int.MinValue;
                _displayedStars = earnedStars;

                if (stars == null)
                    return;

                if (animated)
                    stars.SetStar(earnedStars, true);
                else
                    stars.SetDefaultStar(earnedStars);
            }
        }

        private static int CalculateEarnedStars(GameplayScoreState state)
        {
            if (state.Score >= state.ThreeStarScore)
                return 3;
            if (state.Score >= state.TwoStarScore)
                return 2;
            return state.Score >= state.OneStarScore ? 1 : 0;
        }

        private void RefreshMilestones(GameplayScoreState state)
        {
            if (_oneStarScore != state.OneStarScore)
            {
                _oneStarScore = state.OneStarScore;
                SetText(oneStarScoreText, state.OneStarScore);
            }

            if (_twoStarScore != state.TwoStarScore)
            {
                _twoStarScore = state.TwoStarScore;
                SetText(twoStarScoreText, state.TwoStarScore);
            }

            if (_threeStarScore != state.ThreeStarScore)
            {
                _threeStarScore = state.ThreeStarScore;
                SetText(threeStarScoreText, state.ThreeStarScore);
            }

        }

        private float CalculateSliderValue(GameplayScoreState state)
        {
            RectTransform track = slider != null ? slider.TrackRect : null;
            if (track == null)
                return state.StarProgressNormalized;

            track.GetWorldCorners(_trackCorners);

            float onePosition = GetMilestonePosition(0, oneStarScoreText);
            float twoPosition = GetMilestonePosition(1, twoStarScoreText);
            float threePosition = GetMilestonePosition(2, threeStarScoreText);

            if (state.Score <= state.OneStarScore)
                return Mathf.Lerp(0f, onePosition, InverseLerpScore(0, state.OneStarScore, state.Score));

            if (state.Score <= state.TwoStarScore)
                return Mathf.Lerp(onePosition, twoPosition,
                    InverseLerpScore(state.OneStarScore, state.TwoStarScore, state.Score));

            if (state.Score <= state.ThreeStarScore)
                return Mathf.Lerp(twoPosition, threePosition,
                    InverseLerpScore(state.TwoStarScore, state.ThreeStarScore, state.Score));

            int lastScoreSpan = Mathf.Max(1, state.ThreeStarScore - state.TwoStarScore);
            float lastUiSpan = Mathf.Max(0.0001f, threePosition - twoPosition);
            float valuePastThreeStars = threePosition
                + (state.Score - state.ThreeStarScore) / (float)lastScoreSpan * lastUiSpan;
            return Mathf.Clamp01(valuePastThreeStars);
        }

        private float GetMilestonePosition(int starIndex, TMP_Text fallbackText)
        {
            float worldX;
            if (stars != null && stars.TryGetStarWorldPosition(starIndex, out Vector3 starPosition))
                worldX = starPosition.x;
            else if (fallbackText != null)
                worldX = fallbackText.rectTransform.position.x;
            else
                return (starIndex + 1) / 3f;

            return Mathf.InverseLerp(_trackCorners[0].x, _trackCorners[3].x, worldX);
        }

        private static float InverseLerpScore(int minimum, int maximum, int score)
        {
            return maximum <= minimum ? 1f : Mathf.InverseLerp(minimum, maximum, score);
        }

        private static void SetText(TMP_Text text, int score)
        {
            if (text != null)
                text.text = score.ToString();
        }
    }
}
