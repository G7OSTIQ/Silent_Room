using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Game.Scripts
{
    public class RoomManager : MonoBehaviour
    {
        [SerializeField] private Room startRoom;
        [SerializeField] private List<Room> roomPrefabs = new List<Room>();
        [SerializeField] private int maxRooms = 6; // the number of rooms that can spawn
        private Room currentRoom; //The room that the player is in right now
        private readonly Queue<Room> activeRooms = new Queue<Room>();
        public int RoomCount { get; private set; } // for the score
        [SerializeField] private float lockedDoorChance = 1f;// 0 never 1 means always
        public event Action<int> RoomCountChanged;

        private void Start() //currect room will be in the scene
        {
            currentRoom = startRoom;
            startRoom.Setup(false);// never make the first door locked for now
            
            RoomCount = 1; //player starts in room 1
            RoomCountChanged?.Invoke(RoomCount);
            
            ListenToExitDoor(currentRoom);
        }

        private void ListenToExitDoor(Room room)
        {
            room.ExitDoor.Opened += OnExitDoorOpened;
            
        }

        private void OnExitDoorOpened()
        {
            currentRoom.ExitDoor.Opened -= OnExitDoorOpened;
            SpawnNextRoom();
        }

        private void SpawnNextRoom()
        {
            int index = Random.Range(0, roomPrefabs.Count);
            Room prefab = roomPrefabs[index];
            Room newRoom = Instantiate(prefab, currentRoom.ExitPoint.position, currentRoom.ExitPoint.rotation);
            //When new room spawn and player is in this room the new room is now the current room.
            bool lockExit = Random.value < lockedDoorChance;
            newRoom.Setup(lockExit);
            currentRoom = newRoom;
            ListenToExitDoor(currentRoom);
            activeRooms.Enqueue(newRoom);// add the room to the back of the line

            RoomCount++;
            RoomCountChanged?.Invoke(RoomCount);
            Debug.Log("Spawned: " + newRoom.name);

            RemoveOldRooms();
        }

        private void RemoveOldRooms()
        {

            while (activeRooms.Count > maxRooms)
            {
                
                Room oldestRoom = activeRooms.Dequeue(); //takes the oldest room out of the front of the line
                Room nextRoom = activeRooms.Peek();
                Door doorBetween = oldestRoom.ExitDoor;
                doorBetween.transform.SetParent(nextRoom.transform);
                
                doorBetween.Seal();
                Destroy(oldestRoom.gameObject);
            }
            
            /*
            while (activeRooms.Count > maxRooms)
            {
                Room oldestRooms = activeRooms.Dequeue(); //takes the oldest room out of the front of the line
                Destroy(oldestRooms.gameObject); //then deletes it 
            }
            
            Room newOldestRoom = activeRooms.Peek();
            newOldestRoom.ExitDoor.Seal();
            */
        }
    }
}