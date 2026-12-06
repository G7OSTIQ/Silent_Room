using Game.Scripts.Entities;
using Game.Scripts.Interactables;
using Unity.VisualScripting;
using UnityEngine;

namespace Game.Scripts
{
    public class HidingSpot : MonoBehaviour, IInteractable   
    {
        [SerializeField] private Transform hidePoint;
        [SerializeField] private Transform exitPoint;
        
        public Transform HidePoint => hidePoint;
        public Transform ExitPoint => exitPoint;
        
        private PlayerHiding player; 

        private void Start()
        {
            player = FindFirstObjectByType<PlayerHiding>();
        }
        
        public bool CanInteract => player != null && !player.IsHiding;
        public string PromptText => "Hide";

        public void Interact()
        {
            player.Hide(this);
        }
        
    }
}