using UnityEngine;

namespace Game.Scripts.States
{
    public class GameOverState : BaseGameState
    {
        public GameOverState(GameContext gameContext) : base(gameContext)
        {
        }
        
        public override void Enter()
        {
            Cursor.lockState = CursorLockMode.None; // let the player move the cursor
            Cursor.visible = true; // shows the cursor
            Context.PlayerMovement.SetCanMove(false);
            Context.PlayerMovement.SetCanLook(false);
            int score = Context.RoomManager.RoomCount; 
            int best = Mathf.Max(score, Context.highScoreManager.HighScore);
            Context.GameOverScreen.Show(score, best); //show the score and highscore
        }

        public override void Exit()
        {
            Context.GameOverScreen.Hide();
        }
    }
}
