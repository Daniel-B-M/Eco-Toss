using System;
using UnityEngine;

namespace EcoToss.Gameplay
{
    /// <summary>
    /// Countdown for each aiming turn. When it reaches zero it raises TimeExpired
    /// so the thrower can auto-launch. Freezes whenever input is not allowed
    /// (briefing, pause, end screens). Accessibility can disable the auto throw.
    /// </summary>
    public class AimTimer : MonoBehaviour
    {
        #region Serialized Fields

        [Header("References")]
        [SerializeField] private ThrowInputReader throwInputReader;

        [Header("Timer Settings")]
        [SerializeField, Min(0.1f)] private float aimDuration = 5f;

        [Tooltip("If false, the timer never expires (Accessibility). At runtime it is loaded from PlayerPrefs (enabled on first launch).")]
        [SerializeField] private bool autoThrowEnabled = true;

        #endregion

        #region Constants

        // Saved between matches and sessions; missing key = first launch = timer enabled.
        private const string AutoThrowEnabledPrefsKey = "EcoToss.AimTimer.AutoThrowEnabled";

        #endregion

        #region Events

        /// <summary>Raised once when the countdown reaches zero.</summary>
        public event Action TimeExpired;

        #endregion

        #region Public Properties

        public float RemainingTime { get; private set; }
        public bool IsRunning { get; private set; }

        /// <summary>Accessibility setting (pause menu). Disabling it stops any running countdown. The value is saved.</summary>
        public bool AutoThrowEnabled
        {
            get => autoThrowEnabled;
            set
            {
                autoThrowEnabled = value;
                if (!autoThrowEnabled) RemainingTime = aimDuration;
                SaveAutoThrowPreference();
            }
        }

        #endregion

        #region Unity Lifecycle

        private void Awake()
        {
            LoadAutoThrowPreference();
        }

        private void Update()
        {
            if (!IsRunning || !autoThrowEnabled) return;
            if (!throwInputReader.IsInputAllowed) return;

            RemainingTime = Mathf.Max(0f, RemainingTime - Time.deltaTime);

            if (RemainingTime <= 0f)
            {
                IsRunning = false;
                TimeExpired?.Invoke();
            }
        }

        #endregion

        #region Public API

        /// <summary>Restarts the countdown for a new aiming turn.</summary>
        public void Begin()
        {
            RemainingTime = aimDuration;
            IsRunning = true;
        }

        /// <summary>Stops the countdown without raising TimeExpired (e.g. the player threw manually).</summary>
        public void Stop()
        {
            IsRunning = false;
        }

        #endregion

        #region Persistence

        private void LoadAutoThrowPreference()
        {
            const int enabledByDefault = 1;
            autoThrowEnabled = PlayerPrefs.GetInt(AutoThrowEnabledPrefsKey, enabledByDefault) == 1;
        }

        private void SaveAutoThrowPreference()
        {
            PlayerPrefs.SetInt(AutoThrowEnabledPrefsKey, autoThrowEnabled ? 1 : 0);
            PlayerPrefs.Save();
        }

        #endregion
    }
}
