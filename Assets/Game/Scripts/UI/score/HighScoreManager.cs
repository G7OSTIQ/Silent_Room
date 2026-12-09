using UnityEngine;
using System;
using Game.Scripts.Entities;
using Game.Scripts.Managers;

namespace Game.Scripts.UI.score
{
    public class HighScoreManager : MonoBehaviour
    {
        [SerializeField] private RoomManager roomManager;
        [SerializeField] private PlayerHealth playerHealth;
        public int HighScore { get; private set; }
        public event Action<int> HighScoreChanged;

        private void Awake()
        {
            SaveuserData data = SaveSystem.Load(); // Load in the saved high score
            HighScore = data.hightScore;
        }

        private void Start()
        {
            HighScoreChanged?.Invoke(HighScore);
            Debug.Log("High score loaded: " + HighScore); 
        }

        private void OnEnable()
        {
            playerHealth.Died += OnPlayerDied;
        }

        private void OnDisable()
        {
            playerHealth.Died -= OnPlayerDied;
        }
        
        private void OnPlayerDied()
        {
            int score = roomManager.RoomCount;

            // if score is lesser then highscore then do save it
            if (score <= HighScore)
            {
                Debug.Log("Score " + score + " didn't beat " + HighScore);
                return;
            }
            
            HighScore = score;

            SaveuserData data = new SaveuserData();
            data.hightScore = HighScore;
            SaveSystem.Save(data);
            HighScoreChanged?.Invoke(HighScore);
            Debug.Log("NEW HIGH SCORE: " + HighScore); 
        }
    }
}
