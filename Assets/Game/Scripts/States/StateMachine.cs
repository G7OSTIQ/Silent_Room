namespace Game.Scripts.States
{
    public class StateMachine
    {
        public IState CurrentState { get; private set; }
        
        public void ChangeState(IState state)
        {
            if (CurrentState == state)
                return;

            CurrentState?.Exit();  
            CurrentState = state;
            CurrentState?.Enter();  
        }
        
        public void Update()
        {
            CurrentState?.Update();
        }
        
       /*
        public void StartGame()
        {
            StateMachine.ChangeState(PlayingState);
        }

        public void RestartGame()
        {
            skipTitle = true;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        */
    }
}