using UnityEngine;

namespace Rulebreaker.Combat
{
    [RequireComponent(typeof(SpriteRenderer), typeof(Collider2D))]
    public class TrainingDummy : MonoBehaviour
    {
        [SerializeField] private Color _hitFlashColor = new Color(1f, 0.35f, 0.35f, 1f);
        [SerializeField] private float _flashDuration = 0.12f;
        [SerializeField] private float _shakeAmplitude = 0.08f;

        private SpriteRenderer _spriteRenderer;
        private Color _baseColor;
        private Vector3 _basePosition;
        private float _flashTimer;

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _baseColor = _spriteRenderer.color;
            _basePosition = transform.localPosition;
        }

        private void Update()
        {
            if (_flashTimer <= 0f) return;

            _flashTimer = Mathf.Max(0f, _flashTimer - Time.unscaledDeltaTime);
            float t = _flashDuration > 0f ? _flashTimer / _flashDuration : 0f;
            _spriteRenderer.color = Color.Lerp(_baseColor, _hitFlashColor, t);

            float offset = Mathf.Sin(Time.unscaledTime * 80f) * _shakeAmplitude * t;
            transform.localPosition = _basePosition + new Vector3(offset, 0f, 0f);

            if (_flashTimer <= 0f)
            {
                _spriteRenderer.color = _baseColor;
                transform.localPosition = _basePosition;
            }
        }

        public void TakeHit(int damage)
        {
            if (damage <= 0) return;
            _flashTimer = _flashDuration;
        }
    }
}
