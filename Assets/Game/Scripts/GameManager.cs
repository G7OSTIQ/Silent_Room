using Game.Scripts.Content;
using UnityEngine;
using UnityEngine.SceneManagement;
using Game.Scripts;
using Game.Scripts.States;

namespace Game.Scripts
{
    public class GameManager : MonoBehaviour
    {
        private static GameManager instance; //belongs to the class itself, not to one object. so every script will share this same one variable.
        public static GameManager Instance => instance;
        public IInventory Inventory { get; } = new Inventory(); //Reads the player's inventory so no one can replace it with a new one.
        [SerializeField] private GameContext context;
        private readonly StateMachine stateMachine = new StateMachine(); // the state machine and the states will switch between.
        private PlayingState playingState;
        private GameOverState gameOverState;
        private TitleState titleState;
        private static bool skipTitle; //Used if plalyer presses play again it will skip the title screen

        private void Awake()
        {
            if (instance != null)
            {
                DestroyImmediate(gameObject);
                return;
            }//if gamemanager already exists, it will delete the dublicated one

            instance = this;
        }

        private void Start()
        {
            titleState = new TitleState(context);
            playingState = new PlayingState(context);
            gameOverState = new GameOverState(context);
            context.PlayerHealth.Died += OnplayerDied; 
            stateMachine.ChangeState(playingState);

            if (skipTitle)
            {
                skipTitle = false;
                stateMachine.ChangeState(playingState); //doesn't not show tite ui
            }
            else
            {
                stateMachine.ChangeState(titleState);
            }
        }

        private void Update()
        {
            stateMachine.Update();
        }

        private void OnplayerDied()
        {
            stateMachine.ChangeState(gameOverState);
        }
        
        private void OnDestroy()
        {
            if (context.PlayerHealth != null)
                context.PlayerHealth.Died -= OnplayerDied;
            
            if (instance == this)// clear the singleton when this Gamemanager is destroyed
                instance = null;
        }
        
        public void StartGame() //called by the play button from theb title screen
        {
            stateMachine.ChangeState(playingState);
        }
        
        public void RestartGame()
        {
            skipTitle = true;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        
        
    }
}