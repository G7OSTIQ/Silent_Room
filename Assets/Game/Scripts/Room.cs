using UnityEngine;

namespace Game.Scripts
{
    public class Room : MonoBehaviour
    {
        [SerializeField] private Transform exitPoint;
        [SerializeField] private Door exitDoor;
        private ItemSpawner itemSpawner;
        
        public Transform ExitPoint => exitPoint;
        public Door ExitDoor => exitDoor;

        private void Awake()
        {
            itemSpawner = GetComponent<ItemSpawner>();
        }

        private void OnDrawGizmos()
        {
            if (exitPoint == null)
                return;

            Gizmos.color = Color.green; //Gizmo will be drawn only in the scene view where it will draw a green ball and arrow where the next room will go
            Gizmos.DrawSphere(exitPoint.position, 0.2f); //from where
            Gizmos.DrawRay(exitPoint.position, exitPoint.forward * 1.5f); //which way
        }

        public void Setup(bool lockExit)
        {
            bool drawerHoldKey = itemSpawner != null && itemSpawner.HasDrawers; //room be locked if key is in drawer

            lockExit = lockExit && drawerHoldKey;
            
            exitDoor.Lock(lockExit);
            
            /*
            if (lockExit && drawerHoldKey)
            {
                exitDoor.Lock();
            }
            else
            {
                lockExit = false;
            }
            */
            
            if(itemSpawner != null)
                itemSpawner.FillDrawers(lockExit);
        }
    }
}