using UnityEngine;

namespace Game.Scripts
{
    public class Room : MonoBehaviour
    {
        [SerializeField] private Transform exitPoint;
        [SerializeField] private Door exitDoor;
        
        public Transform ExitPoint => exitPoint;
        public Door ExitDoor => exitDoor;

        private void OnDrawGizmos()
        {
            if (exitPoint == null)
                return;

            Gizmos.color = Color.green; //Gizmo will be drawn only in the scene view where it will draw a green ball and arrow where the next room will go
            Gizmos.DrawSphere(exitPoint.position, 0.2f); //from where
            Gizmos.DrawRay(exitPoint.position, exitPoint.forward * 1.5f); //which way
        }
    }
}