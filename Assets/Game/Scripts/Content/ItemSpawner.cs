using Game.Scripts.Interactables;
using UnityEngine;

namespace Game.Scripts.Content
{
    public class ItemSpawner : MonoBehaviour
    {
        [SerializeField] private float KeyChance = 0.2f; //0 never, 1 always
        [SerializeField] private float survivalKitChance = 0.4f;
        private Drawer[] drawers;
        public bool HasDrawers => drawers.Length > 0; //checks if the room has at least one drawer

        private void Awake()
        {
            drawers = GetComponentsInChildren<Drawer>();
        }

       /*
        private void Start()
        {
            FillDrawers();
        }
        */

        public void FillDrawers(bool needsKey)
        {
            foreach (Drawer drawer in drawers)
            {
                float roll = Random.value;

                if (roll < KeyChance)
                {
                    drawer.SetContents(ItemType.Key);
                }
                else if (roll < KeyChance + survivalKitChance)
                {
                    drawer.SetContents(ItemType.SurivivalKit);
                }
                else
                {
                    drawer.SetEmpty();
                }
            }

            if (needsKey && HasDrawers) //this is need if the door is locked the system needs to add a key
            {
                int index = Random.Range(0, drawers.Length);
                drawers[index].SetContents(ItemType.Key);
            }
            //Debug.Log(name + " filled " + drawers.Length + " drawers");
        
        }
        
        public void RefreshDrawers() // looks for drawers when the room is called after the furniture has spawned.
        {
            drawers = GetComponentsInChildren<Drawer>();
        }
    }
}