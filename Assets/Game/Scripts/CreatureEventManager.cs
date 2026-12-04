using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Game.Scripts
{
    public class CreatureEventManager : MonoBehaviour
    {
        [SerializeField] private RoomManager roomManager;
        [SerializeField] private Creature creaturePrefab;
        [SerializeField] private float creatureChance = 0.3f;
        [SerializeField] private float warningTime = 3f;
        [SerializeField, Min(1)] private int minRoomsBehind = 3;
        [SerializeField, Min(1)] private int maxRoomsBehind = 4;
        [SerializeField] private int buffer = 4;
        
        [SerializeField] private float flyHeight = 1.5f;

        private int bufferCounter; // counts up until it can spawn
        private bool creatureActive;   // only one creature at a time

        private void Start()
        {
            Random.InitState(900);
        }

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
            {
                Debug.Log("Creature is active");
                return;
            }

            bufferCounter += 1;
            if (bufferCounter < buffer)
            {
                Debug.Log($"Still cannot spawn because buffer is {bufferCounter}/{buffer}");
                return;
            }
                
            // Roll the chance: not this time
            if (Random.value >= creatureChance)
            {
                Debug.Log("Chance value not met.");
                return;
            }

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
            bufferCounter = 0;
            creatureActive = false;
        }
    }
}