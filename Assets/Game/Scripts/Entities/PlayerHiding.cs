using System.Collections;
using UnityEngine;

namespace Game.Scripts.Entities
{
    [RequireComponent(typeof(PlayerMovement))]
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerHealth))]
    public class PlayerHiding : MonoBehaviour
    {
        public bool IsHiding { get; private set; }

        private PlayerMovement movement;
        private CharacterController controller;
        private HidingSpot currentSpot;
        [SerializeField,Min(1f)] private float PlayermaxHideTime = 10f;
        [SerializeField] private int KickDmg = 2;
        private PlayerHealth health;
        private Coroutine Timerroutine;
        
        private void Awake()
        {
            movement = GetComponent<PlayerMovement>();
            controller = GetComponent<CharacterController>();
            health = GetComponent<PlayerHealth>();
        }
        
        public void Hide(HidingSpot spot)
        {
            if (IsHiding)
                return;

            IsHiding = true;
            currentSpot = spot;
            
            movement.SetCanMove(false); // player can't move when hiding
            
            MoveTo(spot.HidePoint);// place player in hiding spot
            Timerroutine = StartCoroutine(HideTimer());
        }
        
        public void Leave()
        {
            if (!IsHiding)
                return;

            if (Timerroutine != null) //if the player left before the count down then stop the timer.
            {
                StopCoroutine(Timerroutine);
                Timerroutine = null;
            }
            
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

        private IEnumerator HideTimer()
        {
            yield return new WaitForSeconds(PlayermaxHideTime);
            Timerroutine = null; //run out of time get out
            Leave();
            health.TakeDamage(KickDmg); // player takes dmg
        }
        
        
    }
}