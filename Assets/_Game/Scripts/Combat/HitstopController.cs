using System;
using UnityEngine;

namespace Rulebreaker.Combat
{
    public class HitstopController : MonoBehaviour
    {
        [SerializeField] private float _defaultDuration = 0.04f;

        private float _remainingTime;

        public bool IsHitstopped => _remainingTime > 0f;

        public event Action<bool> OnHitstopChanged;

        private void Update()
        {
            if (_remainingTime <= 0f) return;

            // Unscaled timer avoids touching Time.timeScale directly.
            _remainingTime = Mathf.Max(0f, _remainingTime - Time.unscaledDeltaTime);
            if (_remainingTime <= 0f)
            {
                OnHitstopChanged?.Invoke(false);
            }
        }

        public void TriggerHitstop(float duration = -1f)
        {
            float targetDuration = duration > 0f ? duration : _defaultDuration;
            if (targetDuration <= 0f) return;

            bool wasStopped = IsHitstopped;
            _remainingTime = Mathf.Max(_remainingTime, targetDuration);

            if (!wasStopped)
            {
                OnHitstopChanged?.Invoke(true);
            }
        }
    }
}
