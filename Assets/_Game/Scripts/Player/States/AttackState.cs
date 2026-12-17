using UnityEngine;

namespace Rulebreaker.Player.States
{
    public class AttackState : PlayerState
    {
        private float _elapsed;
        private bool _hitboxActive;

        public AttackState(PlayerController player) : base(player) { }

        public override void Enter()
        {
            _elapsed = 0f;
            _hitboxActive = false;

            Player.StartAttack();
            Player.SetAnimatorAttacking(true);
            Player.TriggerAnimatorAttack();
            Player.NotifyAttackPerformed();
        }

        public override void Exit()
        {
            Player.SetAnimatorAttacking(false);

            if (_hitboxActive)
            {
                _hitboxActive = false;
                Player.EndAttackHitbox();
            }
        }

        public override void LogicUpdate()
        {
            _elapsed += Time.unscaledDeltaTime;

            if (!_hitboxActive && _elapsed >= Player.Config.AttackActiveStart && _elapsed < Player.Config.AttackActiveEnd)
            {
                _hitboxActive = true;
                Player.BeginAttackHitbox();
            }
            else if (_hitboxActive && _elapsed >= Player.Config.AttackActiveEnd)
            {
                _hitboxActive = false;
                Player.EndAttackHitbox();
            }

            if (_elapsed >= Player.Config.AttackCancelStart)
            {
                if (Player.HasSlideBuffer && Player.CanSlideRoll)
                {
                    Player.ChangeState(Player.SlideRollState);
                    return;
                }

                if (Player.CanCoyoteJump)
                {
                    Player.ChangeState(Player.JumpState);
                    return;
                }

                if (Player.IsGrounded && Mathf.Abs(Player.MoveInput.x) > 0.05f)
                {
                    Player.UpdateFacing(Player.MoveInput.x);
                    Player.ChangeState(Player.RunState);
                    return;
                }
            }

            if (_elapsed >= Player.Config.AttackDuration)
            {
                if (Mathf.Abs(Player.MoveInput.x) > 0.01f)
                {
                    Player.UpdateFacing(Player.MoveInput.x);
                }

                if (Player.CanCoyoteJump)
                {
                    Player.ChangeState(Player.JumpState);
                    return;
                }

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
            float targetSpeed = Player.MoveInput.x * Player.Config.MoveSpeed;
            float rate = Player.IsGrounded ? Player.Config.GroundAcceleration : Player.Config.AirAcceleration;
            Player.ApplyHorizontalVelocity(targetSpeed, rate);
            Player.ClampFallSpeed();
        }
    }
}
