using UnityEngine;

namespace Rulebreaker.Player.States
{
    public class SlideRollState : PlayerState
    {
        private float _elapsed;
        private int _direction;

        public SlideRollState(PlayerController player) : base(player) { }

        public override void Enter()
        {
            _elapsed = 0f;
            _direction = Mathf.Abs(Player.MoveInput.x) > 0.01f
                ? (Player.MoveInput.x > 0f ? 1 : -1)
                : Player.FacingDirection;

            Player.UpdateFacing(_direction);
            Player.SetInvulnerable(true);
            Player.StartSlideRoll();
            Player.ApplyVisualScale(Player.Config.SlideSquashScale);
            Player.SetDustActive(true);
            Player.SetAnimatorSliding(true);
            Player.NotifySlideRollStarted();
        }

        public override void Exit()
        {
            if (Player.IsGrounded && !Player.HasJumpBuffer && Player.Rb.linearVelocity.y > 0f)
            {
                Vector2 vel = Player.Rb.linearVelocity;
                vel.y = 0f;
                Player.Rb.linearVelocity = vel;
            }

            Player.SetInvulnerable(false);
            Player.SetDustActive(false);
            Player.SetAnimatorSliding(false);
            Player.NotifySlideRollEnded();
        }

        public override void LogicUpdate()
        {
            _elapsed += Time.unscaledDeltaTime;

            if (_elapsed >= Player.Config.SlideIFrameDuration && Player.IsInvulnerable)
            {
                Player.SetInvulnerable(false);
            }

            if (Player.CanCoyoteJump)
            {
                Player.ChangeState(Player.JumpState);
                return;
            }

            if (_elapsed >= Player.Config.SlideAttackCancelStart && Player.HasAttackBuffer && Player.CanAttack)
            {
                Player.ChangeState(Player.AttackState);
                return;
            }

            if (_elapsed >= Player.Config.SlideDuration)
            {
                if (!Player.IsGrounded)
                {
                    Player.ChangeState(Player.JumpState);
                    return;
                }

                Player.ChangeState(Mathf.Abs(Player.MoveInput.x) > 0.01f ? Player.RunState : Player.IdleState);
            }
        }

        public override void PhysicsUpdate()
        {
            float speed = Player.Config.SlideSpeed;

            if (Player.IsGrounded && Player.IsOnSlope)
            {
                float mult = Player.GetSlopeSpeedMultiplier(
                    _direction,
                    Player.Config.SlopeBoostMultiplier,
                    Player.Config.UphillSlideMultiplier
                );
                Player.Rb.linearVelocity = (Player.SlopeTangent * _direction) * (speed * mult);
                return;
            }

            Vector2 vel = Player.Rb.linearVelocity;
            vel.x = _direction * speed;
            Player.Rb.linearVelocity = vel;
            Player.ClampFallSpeed();
        }
    }
}
