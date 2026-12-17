using UnityEngine;

namespace Rulebreaker.Player.States
{
    public class IdleState : PlayerState
    {
        public IdleState(PlayerController player) : base(player) { }

        public override void Enter()
        {
            Player.SetSlopeFreeze(true);
        }

        public override void Exit()
        {
            Player.SetSlopeFreeze(false);
        }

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

            if (Mathf.Abs(Player.MoveInput.x) > 0.01f)
            {
                Player.ChangeState(Player.RunState);
            }
        }

        public override void PhysicsUpdate()
        {
            Player.ApplyHorizontalVelocity(0f, Player.Config.GroundDeceleration);
        }
    }
}
