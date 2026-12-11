using UnityEngine;

namespace Game.Scripts.Monsters
{
    [CreateAssetMenu(fileName = "CreatureSettings", menuName = "Description_of_Creature_settings", order = 0)]
    public class CreatureSettings : ScriptableObject
    {
        [SerializeField] private float speed = 20f;
        [SerializeField] private int damage = 1;
        [SerializeField] private string creatureName = "Rush";
        [SerializeField] private bool instantKill = false;
        [SerializeField] private int numberOfRushes = 1;
        [SerializeField, Min(0f)] private float warningTime = 3f;
        
        public string CreatureName => creatureName;
        public float Speed => speed;
        public int Damage => damage;
        public bool InstantKill => instantKill;
        public int NumberOfRushes => numberOfRushes;
        public float WarningTime => warningTime;

    }
}