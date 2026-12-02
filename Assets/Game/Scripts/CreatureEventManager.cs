using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Scripts
{
    public class CreatureEventManager : MonoBehaviour
    {
        [SerializeField] private RoomManager roomManager;
        [SerializeField] private Creature creaturePrefab;
        [SerializeField] private float creatureChance = 0.3f;
        [SerializeField] private float warningTime = 3f;
        [Min(1)] [SerializeField] private int minRoomsBehind = 3;
        [Min(1)] [SerializeField] private int maxRoomsBehind = 4;
        
        [SerializeField] private float flyHeight = 1.5f;

        private bool creatureActive;   // only one creature at a time

        private void OnEnable()
        {
            roomManager.RoomSpawned += OnRoomSpawned;
        }

        private void OnDisable()
        {
            roomManager.RoomSpawned -= OnRoomSpawned;
        }
        private void OnRoomSpawned()
        {
            
            if (creatureActive) // If creature is already coming don't spawn another one
                return;

            // Roll the chance: not this time
            if (Random.value >= creatureChance)
                return;

            StartCoroutine(CreatureRoutine());
        }
        
        private IEnumerator CreatureRoutine()
        {
            creatureActive = true;
            
            Debug.Log("Something is coming..."); // TEST
            yield return new WaitForSeconds(warningTime);
            
            int roomsBehind = Random.Range(minRoomsBehind, maxRoomsBehind + 1);
            
            List<Vector3> path = roomManager.GetCreaturePath(roomsBehind, flyHeight);
            
            Creature creature = Instantiate(creaturePrefab);
            creature.Finished += OnCreatureFinished;
            creature.Begin(path);
        }
        
        private void OnCreatureFinished()
        {
            creatureActive = false;
        }
    }
}