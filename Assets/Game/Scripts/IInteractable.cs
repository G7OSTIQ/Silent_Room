namespace Game.Scripts
{
    public interface IInteractable
    {
        string PromptText { get; }//The ui text will show on the screen, like "open drawer/Icon"
        
        void Interact();//What happends when the player presses E on an interable object 
    }
}