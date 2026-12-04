using Game.Scripts.Interactables;
using UnityEngine;

namespace Game.Scripts
{
    public class item_delete : MonoBehaviour, IInteractable
    {
        public string PromptText { get; }
        public bool CanInteract { get; }

        public void Interact()
        {
            Destroy(gameObject);
        }
    }
}