namespace Game.Scripts.States
{
    public class BaseGameState : IState
    {
        protected readonly GameContext Context; //readonly can't be replaced after created

        public BaseGameState(GameContext context)
        {
            Context = context;
        }
        
        public virtual void Enter() { }
        public virtual void Update() { }
        public virtual void Exit() { }
    }
}