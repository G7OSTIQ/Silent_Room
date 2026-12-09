using System;
using System.Collections;
using Game.Scripts.Content;
using Game.Scripts.Managers;
using UnityEngine;

namespace Game.Scripts.Interactables
{
    public class Door : MonoBehaviour, IInteractable, ILockable
    {
        [SerializeField] private Transform hinge;
        [SerializeField] private float openDoorAngle = -90f; // this to control how far the door swings open
        [SerializeField] private float openDoorTime = 0.6f; // The time it takes for the door to open
        [SerializeField] private bool isLocked = false;// will be used for locked doors
        public bool IsLocked => isLocked; //is door locked, other scripts can read it but only the door can make the chnage.

        public event Action Opened; //this is needed when the door starts to open
        public bool IsOpen { get; private set; } //Reads if the doors is open
        private bool isMoving; // true while opening the door
        //public bool Islocked => isLocked; 
        private bool forceClosed; //when true the door is closed for good(for deleted rooms)
        private Quaternion closedRotation; //Quaternion are needed for rotations
        private Quaternion openRotation;

        private void Awake()
        {
            closedRotation = hinge.localRotation;
            openRotation = closedRotation * Quaternion.Euler(0f, openDoorAngle, 0f);
        }

        private void OnTriggerEnter(Collider other)
        {
            if(!other.CompareTag("Player"))
                return;
            
            if (isLocked || forceClosed) //the doors will not open by them selfs
                return;

            Open();
        }
        
        private void OnTriggerExit(Collider other)
        {
            if(!other.CompareTag("Player"))
                return;
            
            if (forceClosed) 
                return;
            
            Vector3 playerfromDoor = transform.InverseTransformPoint(other.transform.position);

           /* if (playerfromDoor.z > 0f)
                Seal(); */
        }

        public void Open()
        {
            if (IsOpen || forceClosed) //if it's opeen or already opened do nothing else
                return;

            IsOpen = true;
            Opened?.Invoke();
            StopAllCoroutines();
            StartCoroutine(SwingRoutine(hinge.localRotation, openRotation));
            
            //StartCoroutine(OpenRoutine()); // don't forget to set the metiod for this 
        }

        public void Seal()
        {
            forceClosed = true;
            IsOpen = false;
            
            StopAllCoroutines();
            StartCoroutine(SwingRoutine(hinge.localRotation, closedRotation));
        }

        public void Lock(bool locked)
        {
            if (IsOpen || forceClosed)
                return;

            isLocked = locked;
        }
        
        private IEnumerator SwingRoutine(Quaternion from, Quaternion to)
        {
            float timePassed = 0f;

            while (timePassed < openDoorTime)
            {
                timePassed += Time.deltaTime;
                float t = timePassed / openDoorTime;   // this means 0 = closed and 1 = open honselty I could use a bool

                hinge.localRotation = Quaternion.Slerp(from, to, t);
                yield return null;                    //Slerp is lerp but used for rotations
            }

            hinge.localRotation = to;   // Stops the animation once it's fully opened
        }
        
        /*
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
        */
        
        public bool CanInteract => isLocked; // icon prompt will show if the door is locked

        public string PromptText => GameManager.Instance.Inventory.Contains(ItemType.Key, 1) // If door is locked shows icon else show a different icon or prompt
            ? "Hold E to unlock"
            : "Locked - find a key";

        //Need this after added it to the iinteractable script 
        public void Interact()
        {
            Debug.Log("Door is locked");
        }

        public bool TryUnlock()
        {
            if (!isLocked) //if not unlocked door is still locked
                return false;
            
            if(!GameManager.Instance.Inventory.TryRemove(ItemType.Key, 1)) //if no key on player door will not unlock
                return false;
            
            isLocked = false;
            Debug.Log("Door is unlocked");

            isLocked = false;
            Open();
            return true;
        }
    }
}