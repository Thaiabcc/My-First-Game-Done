using System;
using UnityEngine;
using Rulebreaker.Combat;
using Rulebreaker.Data;
using Rulebreaker.Player.States;

namespace Rulebreaker.Player
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(PlayerInputHandler))]
    public class PlayerController : MonoBehaviour
    {
        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
        private static readonly int VerticalVelocityHash = Animator.StringToHash("VerticalVelocity");
        private static readonly int IsSlidingHash = Animator.StringToHash("IsSliding");
        private static readonly int IsAttackingHash = Animator.StringToHash("IsAttacking");
        private static readonly int AttackTriggerHash = Animator.StringToHash("Attack");

        [Header("Config & References")]
        [SerializeField] private PlayerConfig _config;
        [SerializeField] private Transform _visualTransform;
        [SerializeField] private Animator _animator;
        [SerializeField] private ParticleSystem _dustParticles;
        [SerializeField] private AttackHitbox _attackHitbox;
        [SerializeField] private HitstopController _hitstopController;

        [Header("Environment Detection")]
        [SerializeField] private Transform _groundCheck;
        [SerializeField] private Vector2 _groundCheckSize = new Vector2(0.75f, 0.16f);
        [SerializeField] private float _slopeCheckDistance = 0.6f;
        [SerializeField] private LayerMask _groundLayer;

        private Rigidbody2D _rb;
        private PlayerInputHandler _input;
        private PlayerState _currentState;
        private float _defaultGravityScale;
        private float _coyoteTimer;
        private float _slideCooldownTimer;
        private float _attackCooldownTimer;
        private int _airSlidesUsed;
        private bool _isHitstopped;
        private Vector2 _velocityBeforeHitstop;

        public PlayerConfig Config => _config;
        public Rigidbody2D Rb => _rb;
        public int FacingDirection { get; private set; } = 1;
        public Vector2 MoveInput => _input.MoveInput;
        public bool HasJumpBuffer => _input.HasJumpBuffer;
        public bool HasSlideBuffer => _input.HasSlideBuffer;
        public bool HasAttackBuffer => _input.HasAttackBuffer;

        public bool IsGrounded { get; private set; }
        public bool IsOnSlope { get; private set; }
        public Vector2 SlopeTangent { get; private set; } = Vector2.right;
        public bool IsInvulnerable { get; private set; }

        public bool CanCoyoteJump => _coyoteTimer > 0f && _input.HasJumpBuffer;
        public bool CanSlideRoll => _slideCooldownTimer <= 0f && (IsGrounded || _airSlidesUsed < _config.MaxAirSlides);
        public bool CanAttack => _attackCooldownTimer <= 0f;

        public IdleState IdleState { get; private set; }
        public RunState RunState { get; private set; }
        public JumpState JumpState { get; private set; }
        public SlideRollState SlideRollState { get; private set; }
        public AttackState AttackState { get; private set; }

        public event Action OnJumped;
        public event Action OnLanded;
        public event Action OnSlideRollStarted;
        public event Action OnSlideRollEnded;
        public event Action<bool> OnInvulnerabilityChanged;
        public event Action OnAttackPerformed;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _input = GetComponent<PlayerInputHandler>();
            _defaultGravityScale = _rb.gravityScale;

            if (_hitstopController == null)
            {
                _hitstopController = FindAnyObjectByType<HitstopController>();
            }

            IdleState = new IdleState(this);
            RunState = new RunState(this);
            JumpState = new JumpState(this);
            SlideRollState = new SlideRollState(this);
            AttackState = new AttackState(this);
        }

        private void OnEnable()
        {
            if (_hitstopController != null)
            {
                _hitstopController.OnHitstopChanged += HandleHitstopChanged;
            }
        }

        private void OnDisable()
        {
            if (_hitstopController != null)
            {
                _hitstopController.OnHitstopChanged -= HandleHitstopChanged;
            }
        }

        private void Start()
        {
            ChangeState(IdleState);
        }

        private void Update()
        {
            _input.SampleInputs(_config.JumpBufferTime, _config.ActionBufferTime);
            if (_isHitstopped) return;

            UpdateTimers();
            CheckEnvironment();
            ApplyJumpCutIfNeeded();
            _currentState?.LogicUpdate();
            RecoverVisualScale();
            UpdateAnimator();
        }

        private void FixedUpdate()
        {
            if (_isHitstopped) return;
            _currentState?.PhysicsUpdate();
        }

        public void ChangeState(PlayerState nextState)
        {
            if (nextState == null || nextState == _currentState) return;
            _currentState?.Exit();
            _currentState = nextState;
            _currentState.Enter();
        }

        public float GetSlopeSpeedMultiplier(int directionSign, float downhillMultiplier, float uphillMultiplier)
        {
            if (!IsGrounded || !IsOnSlope || directionSign == 0) return 1f;

            float tangentY = SlopeTangent.y * directionSign;
            if (tangentY < -0.05f) return downhillMultiplier;
            if (tangentY > 0.05f) return uphillMultiplier;
            return 1f;
        }

        public void ApplyHorizontalVelocity(float targetSpeed, float rate)
        {
            if (IsGrounded && IsOnSlope && Mathf.Abs(targetSpeed) > 0.01f)
            {
                int dir = targetSpeed > 0f ? 1 : -1;
                float mult = GetSlopeSpeedMultiplier(dir, _config.DownhillRunMultiplier, _config.UphillRunMultiplier);
                Vector2 targetVel = SlopeTangent * (targetSpeed * mult);
                _rb.linearVelocity = Vector2.MoveTowards(_rb.linearVelocity, targetVel, rate * Time.fixedDeltaTime);
                return;
            }

            Vector2 vel = _rb.linearVelocity;
            vel.x = Mathf.MoveTowards(vel.x, targetSpeed, rate * Time.fixedDeltaTime);
            _rb.linearVelocity = vel;
        }

        public void ClampFallSpeed()
        {
            Vector2 vel = _rb.linearVelocity;
            if (vel.y < -_config.MaxFallSpeed)
            {
                vel.y = -_config.MaxFallSpeed;
                _rb.linearVelocity = vel;
            }
        }

        public void SetSlopeFreeze(bool freeze)
        {
            if (freeze && IsGrounded && IsOnSlope)
            {
                _rb.gravityScale = 0f;
                _rb.linearVelocity = Vector2.zero;
                return;
            }

            _rb.gravityScale = _defaultGravityScale;
        }

        public void UpdateFacing(float horizontalInput)
        {
            int dir = horizontalInput > 0f ? 1 : -1;
            if (dir == FacingDirection) return;

            FacingDirection = dir;
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * FacingDirection;
            transform.localScale = scale;
        }

        public void ConsumeJumpBuffer()
        {
            _input.ConsumeJumpBuffer();
            _coyoteTimer = 0f;
        }

        public void StartSlideRoll()
        {
            _input.ConsumeSlideBuffer();
            _slideCooldownTimer = _config.SlideCooldown;
            if (!IsGrounded) _airSlidesUsed++;
        }

        public void StartAttack()
        {
            _input.ConsumeAttackBuffer();
            _attackCooldownTimer = _config.AttackCooldown;
        }

        public void SetInvulnerable(bool value)
        {
            if (IsInvulnerable == value) return;
            IsInvulnerable = value;
            OnInvulnerabilityChanged?.Invoke(value);
        }

        public void ApplyVisualScale(Vector2 scale)
        {
            if (_visualTransform == null) return;
            _visualTransform.localScale = new Vector3(scale.x, scale.y, 1f);
        }

        public void SetDustActive(bool active)
        {
            if (_dustParticles == null) return;
            if (active) _dustParticles.Play();
            else _dustParticles.Stop();
        }

        public void SetAnimatorSliding(bool sliding) => _animator?.SetBool(IsSlidingHash, sliding);
        public void SetAnimatorAttacking(bool attacking) => _animator?.SetBool(IsAttackingHash, attacking);
        public void TriggerAnimatorAttack() => _animator?.SetTrigger(AttackTriggerHash);
        public void BeginAttackHitbox() => _attackHitbox?.BeginSwing(_config.AttackDamage, _config.HitstopDuration);
        public void EndAttackHitbox() => _attackHitbox?.EndSwing();

        public void NotifyJumped() => OnJumped?.Invoke();
        public void NotifyLanded()
        {
            ApplyVisualScale(_config.LandSquashScale);
            OnLanded?.Invoke();
        }

        public void NotifySlideRollStarted() => OnSlideRollStarted?.Invoke();
        public void NotifySlideRollEnded() => OnSlideRollEnded?.Invoke();
        public void NotifyAttackPerformed() => OnAttackPerformed?.Invoke();

        private void UpdateTimers()
        {
            // Player timers use unscaledDeltaTime to remain responsive during Time Freeze.
            float dt = Time.unscaledDeltaTime;
            _coyoteTimer = IsGrounded ? _config.CoyoteTime : Mathf.Max(0f, _coyoteTimer - dt);
            _input.TickBuffers(dt);
            _slideCooldownTimer = Mathf.Max(0f, _slideCooldownTimer - dt);
            _attackCooldownTimer = Mathf.Max(0f, _attackCooldownTimer - dt);
        }

        private void CheckEnvironment()
        {
            Vector2 checkPos = _groundCheck != null ? (Vector2)_groundCheck.position : (Vector2)transform.position;
            IsGrounded = Physics2D.OverlapBox(checkPos, _groundCheckSize, 0f, _groundLayer) != null;
            if (IsGrounded) _airSlidesUsed = 0;

            RaycastHit2D hit = Physics2D.Raycast(checkPos, Vector2.down, _slopeCheckDistance, _groundLayer);
            if (hit.collider != null)
            {
                float angle = Vector2.Angle(hit.normal, Vector2.up);
                IsOnSlope = angle > 0.5f && angle <= _config.MaxSlopeAngle;
                SlopeTangent = new Vector2(hit.normal.y, -hit.normal.x).normalized;
            }
            else
            {
                IsOnSlope = false;
                SlopeTangent = Vector2.right;
            }

            if (_currentState == IdleState) SetSlopeFreeze(true);
        }

        private void ApplyJumpCutIfNeeded()
        {
            if (!_input.JumpCutPending) return;
            _input.ConsumeJumpCut();

            if (_rb.linearVelocity.y > 0f && _currentState != SlideRollState)
            {
                Vector2 vel = _rb.linearVelocity;
                vel.y *= _config.JumpCutMultiplier;
                _rb.linearVelocity = vel;
            }
        }

        private void RecoverVisualScale()
        {
            if (_visualTransform == null) return;
            _visualTransform.localScale = Vector3.Lerp(
                _visualTransform.localScale,
                Vector3.one,
                _config.VisualScaleRecoverSpeed * Time.unscaledDeltaTime
            );
        }

        private void UpdateAnimator()
        {
            if (_animator == null) return;
            _animator.SetFloat(SpeedHash, Mathf.Abs(_rb.linearVelocity.x));
            _animator.SetBool(IsGroundedHash, IsGrounded);
            _animator.SetFloat(VerticalVelocityHash, _rb.linearVelocity.y);
        }

        private void HandleHitstopChanged(bool stopped)
        {
            _isHitstopped = stopped;
            if (stopped)
            {
                _velocityBeforeHitstop = _rb.linearVelocity;
                _rb.linearVelocity = Vector2.zero;
                _rb.simulated = false;
                if (_animator != null) _animator.speed = 0f;
            }
            else
            {
                _rb.simulated = true;
                _rb.linearVelocity = _velocityBeforeHitstop;
                if (_animator != null) _animator.speed = 1f;
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (_groundCheck == null) return;
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(_groundCheck.position, _groundCheckSize);
        }
    }
}
