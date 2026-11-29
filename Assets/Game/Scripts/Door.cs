using System;
using System.Collections;
using UnityEngine;

namespace Game.Scripts
{
    public class Door : MonoBehaviour
    {
        [SerializeField] private Transform hinge;
        [SerializeField] private float openDoorAngle = -90f; // this to control how far the door swings open
        [SerializeField] private float openDoorTime = 0.6f; // The time it takes for the door to open

        public event Action Opened; //this is needed when the door starts to open
        public bool IsOpen { get; private set; } //Reads if the doors is open
        private bool isMoving; // true while opening the door

        private void OnTriggerEnter(Collider other)
        {
            if(!other.CompareTag("Player"))
                return;

            Open();
        }

        public void Open()
        {
            if (IsOpen || isMoving) //if it's opeen or already opened do nothing else
                return;

            StartCoroutine(OpenRoutine()); // don't forget to set the metiod for this 

           
        }
        
        private IEnumerator OpenRoutine()
        {
            isMoving = true;

            Opened?.Invoke(); //Once opened the next room is already ready to appear/load
            Debug.Log("Door opening"); //to test
            
            Quaternion closedRotation = hinge.localRotation; //Quaternion are needed for rotations
            Quaternion openRotation = closedRotation * Quaternion.Euler(0f, openDoorAngle, 0f);
            float timepassed = 0f;

            while (timepassed < openDoorTime)
            {
                timepassed += Time.deltaTime;
                float t = timepassed / openDoorTime; // this means 0 = closed and 1 = open honselty I could use a bool
                
                hinge.localRotation = Quaternion.Slerp(closedRotation, openRotation, t); //Slerp is lerp but used for rotations
                yield return null;
            }
            
            hinge.localRotation = openRotation; // Stops the animation once it's fully opened
            
            IsOpen = true;
            isMoving = false;
        }
    }
}