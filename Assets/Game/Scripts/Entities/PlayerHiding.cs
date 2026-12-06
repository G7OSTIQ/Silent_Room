using UnityEngine;

namespace Game.Scripts.Entities
{
    [RequireComponent(typeof(PlayerMovement))]
    [RequireComponent(typeof(CharacterController))]
    public class PlayerHiding : MonoBehaviour
    {
        public bool IsHiding { get; private set; }

        private PlayerMovement movement;
        private CharacterController controller;
        private HidingSpot currentSpot;
        
        private void Awake()
        {
            movement = GetComponent<PlayerMovement>();
            controller = GetComponent<CharacterController>();
        }
        
        public void Hide(HidingSpot spot)
        {
            if (IsHiding)
                return;

            IsHiding = true;
            currentSpot = spot;
            
            movement.SetCanMove(false); // player can't move when hiding
            
            MoveTo(spot.HidePoint);// place player in hiding spot
        }
        
        public void Leave()
        {
            if (!IsHiding)
                return;
            
            MoveTo(currentSpot.ExitPoint); //place player outside hiding spot

            movement.SetCanMove(true);
            IsHiding = false;
            currentSpot = null;
        }
        
        private void MoveTo(Transform target)
        {
            controller.enabled = false;

            transform.position = target.position;
            transform.rotation = Quaternion.Euler(0f, target.eulerAngles.y, 0f);

            controller.enabled = true;
        }
        
        
    }
}