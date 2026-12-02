using EcoToss.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace EcoToss.UI
{
    /// <summary>
    /// Accessibility option in the pause Settings panel: turns the aiming countdown on or off
    /// (WCAG 2.2.1 Timing Adjustable). Lives on the SettingsPanel, so OnEnable runs every time
    /// the panel opens and the toggle always shows the saved value. AimTimer handles saving.
    /// </summary>
    public class AimTimerSettingsView : MonoBehaviour
    {
        #region Serialized Fields

        [Header("References")]
        [SerializeField] private AimTimer aimTimer;
        [Tooltip("On = the aiming countdown is active (default).")]
        [SerializeField] private Toggle aimTimerToggle;

        #endregion

        #region Unity Lifecycle

        private void Awake()
        {
            if (aimTimer == null || aimTimerToggle == null)
            {
                Debug.LogError($"[{nameof(AimTimerSettingsView)}] Missing AimTimer or Toggle reference.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            // Sync first without notify, so opening the panel never re-saves the value.
            aimTimerToggle.SetIsOnWithoutNotify(aimTimer.AutoThrowEnabled);
            aimTimerToggle.onValueChanged.AddListener(HandleAimTimerToggleChanged);
        }

        private void OnDisable()
        {
            aimTimerToggle.onValueChanged.RemoveListener(HandleAimTimerToggleChanged);
        }

        #endregion

        #region Event Handlers

        private void HandleAimTimerToggleChanged(bool isTimerEnabled)
        {
            aimTimer.AutoThrowEnabled = isTimerEnabled;
        }

        #endregion
    }
}
