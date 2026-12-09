using UnityEngine;

namespace Game.Scripts
{
    public class FurnitureSpawner :  MonoBehaviour
    {
        [SerializeField] private Transform[] spawnPoints; // going to use the same 
        [SerializeField] private GameObject wardrobePrefab;
        [SerializeField] private GameObject cabinetPrefab;
        [SerializeField, Range(0f, 1f)] private float wardrobeChance = 0.25f;
        [SerializeField, Range(0f, 1f)] private float cabinetChance = 0.5f;
        [SerializeField] private bool alwaysOneWardrobe = true; // always spawn at least one wardrobe, so player can hide else die beach
        [SerializeField] private Vector3 gizmoSize = new Vector3(1.2f, 2f, 0.8f);
        
        public void SpawnFurniture()
        {
            if (spawnPoints.Length == 0) // if there is no spawning points then do nothing
                return;
            
            int wardrobeIndex = -1;  // pick 1 random point that will definitely get a wardrobe
            if (alwaysOneWardrobe)
                wardrobeIndex = Random.Range(0, spawnPoints.Length);

            for (int i = 0; i < spawnPoints.Length; i++)
            {
                Transform point = spawnPoints[i];
                
                if (i == wardrobeIndex)
                {
                    Spawn(wardrobePrefab, point);
                    continue;   // skip the rest and go to the next point
                }
                
                float roll = Random.value;

                if (roll < wardrobeChance)
                    Spawn(wardrobePrefab, point);
                else if (roll < wardrobeChance + cabinetChance)
                    Spawn(cabinetPrefab, point);
            }
        }

        // Creates the furniture at the point, and make them facing the same way,
        private void Spawn(GameObject prefab, Transform point)
        {
            Instantiate(prefab, point.position, point.rotation, transform);
        }
        
        // using the same tech similar to the creature to know where stuff needs to spawn
        private void OnDrawGizmos()
        {
            if (spawnPoints == null)
                return;
        
            // down here AI helped me do the spawner location
            Gizmos.color = Color.yellow;
            foreach (Transform point in spawnPoints)
            {
                if (point == null)
                    continue;

                Gizmos.matrix = point.localToWorldMatrix;

                // Box sitting on the floor (raised by half its height), centred on the spot
                Gizmos.DrawWireCube(new Vector3(0f, gizmoSize.y / 2f, 0f), gizmoSize);

                // A line showing which way the furniture will face
                Gizmos.DrawLine(Vector3.zero, Vector3.forward * 1f);
            }

            // Reset, so other gizmos aren't affected
            Gizmos.matrix = Matrix4x4.identity;
        }
    }
    
}