using UnityEngine;

namespace Rulebreaker.Data
{
    [CreateAssetMenu(fileName = "PlayerConfig", menuName = "Rulebreaker/Player Config")]
    public class PlayerConfig : ScriptableObject
    {
        [Header("Movement")]
        [SerializeField] private float _moveSpeed = 8f;
        [SerializeField] private float _groundAcceleration = 70f;
        [SerializeField] private float _groundDeceleration = 65f;
        [SerializeField] private float _airAcceleration = 45f;
        [SerializeField] private float _airDeceleration = 30f;
        [SerializeField] private float _maxFallSpeed = 18f;
        [SerializeField] private float _maxSlopeAngle = 50f;
        [SerializeField] private float _downhillRunMultiplier = 1.15f;
        [SerializeField] private float _uphillRunMultiplier = 0.85f;

        [Header("Jump & Feel")]
        [SerializeField] private float _jumpVelocity = 14.5f;
        [SerializeField] private float _coyoteTime = 0.1f;
        [SerializeField] private float _jumpBufferTime = 0.13f;
        [SerializeField] private float _actionBufferTime = 0.18f;
        [SerializeField] private float _jumpCutMultiplier = 0.45f;

        [Header("Slide-Roll")]
        [SerializeField] private float _slideSpeed = 13.5f;
        [SerializeField] private float _slideDuration = 0.28f;
        [SerializeField] private float _slideCooldown = 0.35f;
        [SerializeField] private float _slideIFrameDuration = 0.2f;
        [SerializeField] private float _slideAttackCancelStart = 0.1f;
        [SerializeField] private int _maxAirSlides = 1;
        [SerializeField] private float _slopeBoostMultiplier = 1.25f;
        [SerializeField] private float _uphillSlideMultiplier = 0.88f;
        [SerializeField] private Vector2 _slideSquashScale = new Vector2(1.3f, 0.7f);
        [SerializeField] private Vector2 _jumpStretchScale = new Vector2(0.8f, 1.25f);
        [SerializeField] private Vector2 _landSquashScale = new Vector2(1.22f, 0.78f);
        [SerializeField] private float _visualScaleRecoverSpeed = 14f;

        [Header("Attack")]
        [SerializeField] private float _attackDuration = 0.22f;
        [SerializeField] private float _attackActiveStart = 0.05f;
        [SerializeField] private float _attackActiveEnd = 0.12f;
        [SerializeField] private float _attackCancelStart = 0.12f;
        [SerializeField] private float _attackCooldown = 0.28f;
        [SerializeField] private int _attackDamage = 1;
        [SerializeField] private float _hitstopDuration = 0.04f;

        public float MoveSpeed => _moveSpeed;
        public float GroundAcceleration => _groundAcceleration;
        public float GroundDeceleration => _groundDeceleration;
        public float AirAcceleration => _airAcceleration;
        public float AirDeceleration => _airDeceleration;
        public float MaxFallSpeed => _maxFallSpeed;
        public float MaxSlopeAngle => _maxSlopeAngle;
        public float DownhillRunMultiplier => _downhillRunMultiplier;
        public float UphillRunMultiplier => _uphillRunMultiplier;

        public float JumpVelocity => _jumpVelocity;
        public float CoyoteTime => _coyoteTime;
        public float JumpBufferTime => _jumpBufferTime;
        public float ActionBufferTime => _actionBufferTime;
        public float JumpCutMultiplier => _jumpCutMultiplier;

        public float SlideSpeed => _slideSpeed;
        public float SlideDuration => _slideDuration;
        public float SlideCooldown => _slideCooldown;
        public float SlideIFrameDuration => _slideIFrameDuration;
        public float SlideAttackCancelStart => _slideAttackCancelStart;
        public int MaxAirSlides => _maxAirSlides;
        public float SlopeBoostMultiplier => _slopeBoostMultiplier;
        public float UphillSlideMultiplier => _uphillSlideMultiplier;
        public Vector2 SlideSquashScale => _slideSquashScale;
        public Vector2 JumpStretchScale => _jumpStretchScale;
        public Vector2 LandSquashScale => _landSquashScale;
        public float VisualScaleRecoverSpeed => _visualScaleRecoverSpeed;

        public float AttackDuration => _attackDuration;
        public float AttackActiveStart => _attackActiveStart;
        public float AttackActiveEnd => _attackActiveEnd;
        public float AttackCancelStart => _attackCancelStart;
        public float AttackCooldown => _attackCooldown;
        public int AttackDamage => _attackDamage;
        public float HitstopDuration => _hitstopDuration;
    }
}
