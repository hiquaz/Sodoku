using UnityEngine;

using AssetKits.ParticleImage;

namespace Meowdoku.Gameplay
{
    public class UIController : MonoBehaviour
    {
        public GameplayView gameplayView;
        public LevelComplete levelComplete;
        public LevelFail levelFail;
        public SettingPopup settingPopup;
        [Header("Win FX")]
        public ParticleImage confetti;

        public void ResetConfetti()
        {
            confetti?.Stop(true);
        }

        public void PlayConfetti()
        {
            if (confetti == null)
                return;
            confetti.Stop(true);
            confetti.Play();
        }
    }
}
