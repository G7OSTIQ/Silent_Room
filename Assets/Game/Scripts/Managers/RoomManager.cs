using System;
using System.Collections.Generic;
using Game.Scripts.Interactables;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Game.Scripts.Managers
{
    public class RoomManager : MonoBehaviour
    {
        [SerializeField] private Room startRoom;
        [SerializeField] private List<Room> roomPrefabs = new List<Room>();
        [SerializeField] private int maxRooms = 6; // the number of rooms that can spawn
        private Room currentRoom; //The room that the player is in right now
        private readonly Queue<Room> activeRooms = new Queue<Room>();
        public int RoomCount { get; private set; } // for the score
        [SerializeField] private float lockedDoorChance = 0.3f;// 0 never 1 means always
        public event Action RoomSpawned;
        public event Action<int> RoomCountChanged;
        public Room CurrentRoom => currentRoom;
        private int currentTurn = 0; // need this because there was a room loop issue

        private void Start() //currect room will be in the scene
        {
            currentRoom = startRoom;
            activeRooms.Enqueue(startRoom);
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
            Room prefab = PickRoomPrefab(); //only pick the room that won't loop around
            Room newRoom = Instantiate(prefab, currentRoom.ExitPoint.position, currentRoom.ExitPoint.rotation);
            //When new room spawn and player is in this room the new room is now the current room.
            bool lockExit = Random.value < lockedDoorChance;
            newRoom.Setup(lockExit);
            currentRoom = newRoom;
            ListenToExitDoor(currentRoom);
            activeRooms.Enqueue(newRoom);// add the room to the back of the line

            RoomCount++;
            RoomCountChanged?.Invoke(RoomCount);
            
            RoomSpawned?.Invoke();
            RemoveOldRooms();
        }

        private void RemoveOldRooms()
        {

            if (activeRooms.Count <= maxRooms) return;
            
            Room oldroom = activeRooms.Dequeue();
            Destroy(oldroom.gameObject);
            Room RoomAhead = activeRooms.Peek();
            RoomAhead.ExitDoor.Seal();


            /*
            while (activeRooms.Count > maxRooms)
            {

                Room oldestRoom = activeRooms.Dequeue(); //takes the oldest room out of the front of the line
                Room nextRoom = activeRooms.Peek();
                Door doorBetween = oldestRoom.ExitDoor;
                doorBetween.transform.SetParent(nextRoom.transform);

                doorBetween.Seal();
                Destroy(oldestRoom.gameObject); a small bug where the room that got deleted will have an opening because of the front wall not being there
            }
            */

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

        private Room PickRoomPrefab() // Pick a random room that won't make the rooms face backwards as the loop issue
        {
            List<Room> allowedRooms = new List<Room>();

            foreach (Room prefab in roomPrefabs)
            {
                int newTurn = currentTurn + prefab.Turn;
                if (newTurn >= -1 && newTurn <= 1)
                    allowedRooms.Add(prefab);
            }
            
            if(allowedRooms.Count == 0)
                allowedRooms = roomPrefabs;
            
            Room chosenRoom = allowedRooms[Random.Range(0, allowedRooms.Count)];
            currentTurn += chosenRoom.Turn;
            return chosenRoom;
        }
        
        public List<Vector3> GetCreaturePath(int roomsBehindPlayer, float height)
        {
            Room[] rooms = activeRooms.ToArray();
            
            int playerRoomIndex = rooms.Length - 2;
            int startIndex = Mathf.Max(0, playerRoomIndex - roomsBehindPlayer);

            List<Vector3> path = new List<Vector3>();
            Vector3 up = Vector3.up * height;
            
            path.Add(rooms[startIndex].transform.position + up);
            for (int i = startIndex; i < rooms.Length; i++)
            {
                // path.Add(rooms[i].ExitPoint.position + up);
                path.AddRange(rooms[i].GetPathWithoutStart());
            }

            return path;
        }
    }
}