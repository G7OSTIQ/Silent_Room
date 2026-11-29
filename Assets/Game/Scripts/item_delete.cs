using UnityEngine;

namespace Game.Scripts
{
    public class item_delete : MonoBehaviour, IInteractable
    {
        public string PromptText { get; }

        public void Interact()
        {
            Destroy(gameObject);
        }
    }
}