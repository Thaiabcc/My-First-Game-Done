using UnityEngine;
using UnityEngine.InputSystem;

namespace Rulebreaker.Player
{
    public class PlayerInputHandler : MonoBehaviour
    {
        [SerializeField] private InputActionReference _moveAction;
        [SerializeField] private InputActionReference _jumpAction;
        [SerializeField] private InputActionReference _slideAction;
        [SerializeField] private InputActionReference _attackAction;

        private float _jumpBufferTimer;
        private float _slideBufferTimer;
        private float _attackBufferTimer;

        public Vector2 MoveInput { get; private set; }
        public bool JumpCutPending { get; private set; }
        public bool HasJumpBuffer => _jumpBufferTimer > 0f;
        public bool HasSlideBuffer => _slideBufferTimer > 0f;
        public bool HasAttackBuffer => _attackBufferTimer > 0f;

        private void OnEnable()
        {
            _moveAction?.action.Enable();
            _jumpAction?.action.Enable();
            _slideAction?.action.Enable();
            _attackAction?.action.Enable();
        }

        private void OnDisable()
        {
            _moveAction?.action.Disable();
            _jumpAction?.action.Disable();
            _slideAction?.action.Disable();
            _attackAction?.action.Disable();
        }

        public void SampleInputs(float jumpBufferTime, float actionBufferTime)
        {
            MoveInput = _moveAction != null ? _moveAction.action.ReadValue<Vector2>() : Vector2.zero;

            if (_jumpAction != null && _jumpAction.action.WasPressedThisFrame())
            {
                _jumpBufferTimer = jumpBufferTime;
                JumpCutPending = false;
            }

            if (_jumpAction != null && _jumpAction.action.WasReleasedThisFrame())
            {
                JumpCutPending = true;
            }

            if (_slideAction != null && _slideAction.action.WasPressedThisFrame())
            {
                _slideBufferTimer = actionBufferTime;
            }

            if (_attackAction != null && _attackAction.action.WasPressedThisFrame())
            {
                _attackBufferTimer = actionBufferTime;
            }
        }

        public void TickBuffers(float unscaledDeltaTime)
        {
            _jumpBufferTimer = Mathf.Max(0f, _jumpBufferTimer - unscaledDeltaTime);
            _slideBufferTimer = Mathf.Max(0f, _slideBufferTimer - unscaledDeltaTime);
            _attackBufferTimer = Mathf.Max(0f, _attackBufferTimer - unscaledDeltaTime);
        }

        public void ConsumeJumpBuffer() => _jumpBufferTimer = 0f;
        public void ConsumeSlideBuffer() => _slideBufferTimer = 0f;
        public void ConsumeAttackBuffer() => _attackBufferTimer = 0f;
        public void ConsumeJumpCut() => JumpCutPending = false;
    }
}
