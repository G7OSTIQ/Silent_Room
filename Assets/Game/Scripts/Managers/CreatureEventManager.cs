using System.Collections;
using System.Collections.Generic;
using Game.Scripts.Entities;
using Game.Scripts.Monsters;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Game.Scripts.Managers
{
    public class CreatureEventManager : MonoBehaviour
    {
        [SerializeField] private RoomManager roomManager;
        [SerializeField] private List<Creature> creaturePrefabs = new List<Creature>();
        [SerializeField] private float creatureChance = 0.3f;
        [SerializeField, Range(0f, 1f)] private float fakeOutChance = 0.2f;
        [SerializeField] private float warningTime = 3f;
        [SerializeField, Min(1)] private int minRoomsBehind = 3;
        [SerializeField, Min(1)] private int maxRoomsBehind = 4;
        [SerializeField] private int buffer = 4;
        [SerializeField] private WarningEffects warningEffects; 
        [SerializeField] private float flyHeight = 1.5f;
        
        private List<Vector3> activePath;
        private int bufferCounter; // counts up until it can spawn
        private bool creatureActive;   // only one creature at a time

        private void Start()
        {
            //Random.InitState(900);
        }

        private void OnEnable()
        {
            roomManager.RoomSpawned += OnRoomSpawned;
        }

        private void OnDisable()
        {
            roomManager.RoomSpawned -= OnRoomSpawned;
        }
       
        /*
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
        */
        
        private void OnRoomSpawned()
        {
            
            /*
            if (creatureActive) // If creature or fake out is already coming don't spawn another one
                return;
            */

            if (creatureActive) //the creature/fake out is on
            {
                if (activePath != null) 
                    ExtendCreaturePath(); // if player opened a new door/room, make creature follow the path still
                return;
            }

            // One more room since the last creature
            bufferCounter++;

            // A random number from 0 to 1 (the number line)
            float roll = Random.value;

            if (roll < creatureChance)
            {
                // CREATURE, but only if enough rooms have passed since the last one
                if (bufferCounter >= buffer)
                    StartCoroutine(CreatureRoutine());
                else
                    Debug.Log($"Creature blocked by buffer {bufferCounter}/{buffer}"); // TEST
            }
            else if (roll < creatureChance + fakeOutChance)
            {
                StartCoroutine(FakeOutRoutine());//warning signs, but nothing comes
            }
            // else: nothing happens this room
        }
        
        private IEnumerator CreatureRoutine()
        {
            creatureActive = true;
            Creature prefab = creaturePrefabs[Random.Range(0, creaturePrefabs.Count)]; // picks which creature is coming
            
           //Debug.Log("Something is coming..."); // TEST
           // yield return new WaitForSeconds(warningTime);
            yield return StartCoroutine(warningEffects.PlayRoutine(prefab.Settings.WarningTime));
            
            int roomsBehind = Random.Range(minRoomsBehind, maxRoomsBehind + 1);
            
            List<Vector3> path = roomManager.GetCreaturePath(roomsBehind, flyHeight);
            
            Creature creature = Instantiate(prefab); // changed to list since it's a list now and chooses which mob is coming
            creature.Finished += OnCreatureFinished;
            activePath = path; //Needs it so it still takes the new room exit paths
            creature.Begin(path);
        }
        
        private IEnumerator FakeOutRoutine()
        {
            creatureActive = true;  // Block other events while the fake warning plays
            //Debug.Log("Fake-out!"); // to TEST

            // Same effects, same length as the real thing, so the player can't tell
            yield return StartCoroutine(warningEffects.PlayRoutine(warningTime));
            creatureActive = false;// if  nothing comes. Back to normal.
        }
        
        private void OnCreatureFinished()
        {
            activePath = null;
            bufferCounter = 0;
            creatureActive = false;
        }

        private void ExtendCreaturePath()
        {
            Room newRoom = roomManager.CurrentRoom;
            activePath.AddRange(newRoom.GetPathWithoutStart());
            Debug.Log("Creature follows into the new room"); // TEST
        }
    }
}