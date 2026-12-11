using System;
using Game.Scripts.Entities;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Scripts
{
    [RequireComponent(typeof(PlayerInput))]
    [RequireComponent(typeof(PlayerMovement))]
    [RequireComponent(typeof(PlayerInteraction))]
    [RequireComponent(typeof(PlayerHealth))]
    [RequireComponent(typeof(PlayerHiding))]
    public class Player : MonoBehaviour
    {
        
        // A reference to the components attached
        private PlayerMovement movement;
        private PlayerInteraction interaction;
        private PlayerHealth health;
        private PlayerHiding hiding;
       

        private void Awake()
        {
            movement = GetComponent<PlayerMovement>();
            interaction = GetComponent<PlayerInteraction>();
            health = GetComponent<PlayerHealth>();
            hiding = GetComponent<PlayerHiding>();
            
        }
        
        /* don't need this anymore as the state is taking care of it
        private void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        */

        // Take input from Player Input and pass it on to the other scripts

        // Received by the PlayerInput component
        // when WASD is pressed
        private void OnMove(InputValue value)
        {
            /*
            var input = value.Get<Vector2>();
            movement.Move(input); */
            
            Vector2 input = value.Get<Vector2>();
            if (hiding.IsHiding && input.y > 0.5f)// if player presses forward key meaning W they move out
                hiding.Leave();

            movement.Move(input);
        }
        
        private void OnLook(InputValue value)
        {
            Vector2 input = value.Get<Vector2>();
            movement.Look(input);
        }

        private void OnInteract(InputValue value)
        {
            // for testing Debug.Log("E was pressed");
            interaction.Interact();
        }

        private void OnUnlock(InputValue value)
        {
            // for testing Debug.Log("Unlock input"); 
            interaction.Unlock();
        }
        
        private void OnUseKit(InputValue value)
        {
            health.TryUseSurvivalKit();
        }
    }
}