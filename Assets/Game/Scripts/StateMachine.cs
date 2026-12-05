namespace Game.Scripts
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
    }
}