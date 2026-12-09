using Game.Scripts.Content;
using Game.Scripts.Interactables;
using Game.Scripts.Managers;
using UnityEngine;

namespace Game.Scripts
{
    public class TestingInteractable: MonoBehaviour, IInteractable
    {
        [SerializeField] private ItemType itemToGive = ItemType.Key;
        public string PromptUi => "Pick up" + itemToGive; //Shows which items will the drawer give, like key or survivial kit
        public bool CanInteract => true;

        public string PromptText { get; }

        public void Interact()
        {
            GameManager.Instance.Inventory.TryAdd(itemToGive, 1);
            
            Debug.Log("Picked up: " + itemToGive + " | Total: " + GameManager.Instance.Inventory.Items[itemToGive]);
        }
    }
}