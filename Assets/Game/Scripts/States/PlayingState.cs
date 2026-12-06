using UnityEngine;

namespace Game.Scripts.States
{
    public class PlayingState : BaseGameState
    {

        public PlayingState(GameContext context) : base(context)
        {
        }

        public override void Enter()
        {
            Cursor.lockState = CursorLockMode.Locked; // locks in the middle of the screen
            Cursor.visible = false; // Hides the cursor
            Context.PlayerMovement.SetCanMove(true);
            Context.PlayerMovement.SetCanLook(true);

            Debug.Log("State: Playing"); // TEST
        }
    }
}