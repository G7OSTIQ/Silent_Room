using Game.Scripts.Entities;
using Game.Scripts.Managers;
using Game.Scripts.UI;
using Game.Scripts.UI.score;

namespace Game.Scripts
{
    [System.Serializable]
    public struct GameContext
    {
        public PlayerMovement PlayerMovement;
        public PlayerHealth PlayerHealth;
        public RoomManager RoomManager;
        public GameOverUI GameOverScreen; // the game over screen
        public HighScoreManager highScoreManager; // reads the high score
        public TitleUI TitleScreen;
        public JumpscareUI Jumpscare; 
    }
}