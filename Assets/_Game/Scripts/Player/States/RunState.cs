using UnityEngine;

namespace Rulebreaker.Player.States
{
    public class RunState : PlayerState
    {
        public RunState(PlayerController player) : base(player) { }

        public override void LogicUpdate()
        {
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

            if (Mathf.Abs(Player.MoveInput.x) <= 0.01f)
            {
                Player.ChangeState(Player.IdleState);
                return;
            }

            Player.UpdateFacing(Player.MoveInput.x);
        }

        public override void PhysicsUpdate()
        {
            float targetSpeed = Player.MoveInput.x * Player.Config.MoveSpeed;
            Player.ApplyHorizontalVelocity(targetSpeed, Player.Config.GroundAcceleration);
        }
    }
}
