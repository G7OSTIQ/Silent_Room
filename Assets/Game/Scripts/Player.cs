using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Scripts
{
    [RequireComponent(typeof(PlayerInput))]
    [RequireComponent(typeof(PlayerMovement))]
    [RequireComponent(typeof(PlayerInteraction))]
    [RequireComponent(typeof(PlayerHealth))]
    public class Player : MonoBehaviour
    {
        
        // A reference to the components attached
        private PlayerMovement movement;
        private PlayerInteraction interaction;
        private PlayerHealth health;
       

        private void Awake()
        {
            movement = GetComponent<PlayerMovement>();
            interaction = GetComponent<PlayerInteraction>();
            health = GetComponent<PlayerHealth>();
            
        }
        
        private void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        // Take input from Player Input and pass it on to the other scripts

        // Received by the PlayerInput component
        // when WASD is pressed
        private void OnMove(InputValue value)
        {
            var input = value.Get<Vector2>();
            movement.Move(input);
        }
        
        private void OnLook(InputValue value)
        {
            Vector2 input = value.Get<Vector2>();
            movement.Look(input);
        }

        private void OnInteract(InputValue value)
        {
            Debug.Log("E was pressed");
            interaction.Interact();
        }

        private void OnUnlock(InputValue value)
        {
            Debug.Log("Unlock input"); 
            interaction.Unlock();
        }
        
        private void OnUseKit(InputValue value)
        {
            health.TryUseSurvivalKit();
        }
    }
}