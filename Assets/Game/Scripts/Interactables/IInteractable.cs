namespace Game.Scripts.Interactables
{
    public interface IInteractable
    {
        string PromptText { get; }//The ui text will show on the screen, like "open drawer/Icon"
        
        bool CanInteract { get; } //Used for locked doors if the player can interact with it right now?
        
        void Interact();//What happends when the player presses E on an interable object 
    }
}