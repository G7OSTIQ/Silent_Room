using UnityEngine;

namespace Game.Scripts.States
{
    public class TitleState : BaseGameState
    {
        public TitleState(GameContext context) : base(context) { }

        public override void Enter()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            Context.PlayerMovement.SetCanMove(false);
            Context.PlayerMovement.SetCanLook(false);

            Context.TitleScreen.Show();
        }

        public override void Exit()
        {
            Context.TitleScreen.Hide();
        }
    }
}