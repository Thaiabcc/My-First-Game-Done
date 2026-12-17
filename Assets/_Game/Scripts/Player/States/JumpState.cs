using UnityEngine;

namespace Rulebreaker.Player.States
{
    public class JumpState : PlayerState
    {
        private float _airTime;
        private bool _hasJumped;

        public JumpState(PlayerController player) : base(player) { }

        public override void Enter()
        {
            _airTime = 0f;
            _hasJumped = false;

            if (Player.CanCoyoteJump)
            {
                ExecuteJump();
            }
        }

        public override void LogicUpdate()
        {
            _airTime += Time.unscaledDeltaTime;

            if (Player.HasAttackBuffer && Player.CanAttack)
            {
                Player.ChangeState(Player.AttackState);
                return;
            }

            if (Player.HasSlideBuffer && Player.CanSlideRoll)
            {
                Player.ChangeState(Player.SlideRollState);
                return;
            }

            if (!_hasJumped && Player.CanCoyoteJump)
            {
                ExecuteJump();
            }

            if (Mathf.Abs(Player.MoveInput.x) > 0.01f)
            {
                Player.UpdateFacing(Player.MoveInput.x);
            }

            if (_airTime > 0.05f && Player.IsGrounded && Player.Rb.linearVelocity.y <= 0.1f)
            {
                Player.NotifyLanded();

                if (Player.HasJumpBuffer)
                {
                    ExecuteJump();
                    return;
                }

                Player.ChangeState(Mathf.Abs(Player.MoveInput.x) > 0.01f ? Player.RunState : Player.IdleState);
            }
        }

        public override void PhysicsUpdate()
        {
            float targetSpeed = Player.MoveInput.x * Player.Config.MoveSpeed;
            float rate = Mathf.Abs(Player.MoveInput.x) > 0.01f
                ? Player.Config.AirAcceleration
                : Player.Config.AirDeceleration;

            Player.ApplyHorizontalVelocity(targetSpeed, rate);
            Player.ClampFallSpeed();
        }

        private void ExecuteJump()
        {
            _hasJumped = true;
            _airTime = 0f;
            Player.ConsumeJumpBuffer();

            Vector2 vel = Player.Rb.linearVelocity;
            vel.y = Player.Config.JumpVelocity;
            Player.Rb.linearVelocity = vel;

            Player.ApplyVisualScale(Player.Config.JumpStretchScale);
            Player.NotifyJumped();
        }
    }
}
