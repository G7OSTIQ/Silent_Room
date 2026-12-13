using System.Linq;
using System.Reflection.Emit;
using Game.Scripts.Content;
using Game.Scripts.Interactables;
using UnityEngine;

namespace Game.Scripts
{
    public class Room : MonoBehaviour
    {
        [SerializeField] private Transform exitPoint;
        [SerializeField] private Transform[] path;
        [SerializeField] private Door exitDoor;
        [SerializeField] private int turn = 0;
        private Label itemLabel; // For HUD that will display the items
        private ItemSpawner itemSpawner;
        private FurnitureSpawner furnitureSpawner;
        
        public Transform ExitPoint => exitPoint;
        public Door ExitDoor => exitDoor;
        public int Turn => turn;

        private void Awake()
        {
            itemSpawner = GetComponent<ItemSpawner>();
            furnitureSpawner = GetComponent<FurnitureSpawner>();
        }

        private void OnDrawGizmos()
        {
            if (exitPoint == null)
                return;

            Gizmos.color = Color.green; //Gizmo will be drawn only in the scene view where it will draw a green ball and arrow where the next room will go this will be sued for the creature
            Gizmos.DrawSphere(exitPoint.position, 0.2f); //from where
            Gizmos.DrawRay(exitPoint.position, exitPoint.forward * 1.5f); //which way
        }
        
        public Vector3[] GetFullPath() => path
                                                .Select(t => t.position)
                                                .ToArray();
        
        public Vector3[] GetPathWithoutStart() => path
                                                    .TakeLast(path.Length - 1)
                                                    .Select(t => t.position)
                                                    .ToArray();

        public void Setup(bool lockExit)
        {
            if (furnitureSpawner != null)
                furnitureSpawner.SpawnFurniture(); // add a furniture first
            
            //Then
            
            if (itemSpawner != null)
                itemSpawner.RefreshDrawers(); // spawn the items in the drawer 
            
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