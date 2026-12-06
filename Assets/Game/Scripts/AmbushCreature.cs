using System.Collections;
using System.Collections.Generic;
using Game.Scripts.Entities;
using UnityEngine;

namespace Game.Scripts
{
    public class AmbushCreature : Creature
    {
        [SerializeField] private float minPause = 0.8f;
        [SerializeField] private float maxPause = 2.5f;

        protected override IEnumerator AttackRoutine(List<Vector3> path)
        {
            // The same points, in reverse order (for going back)
            List<Vector3> backwards = new List<Vector3>(path);   // a copy
            backwards.Reverse();
            
            transform.position = path[0];  // Start at the beginning of the path

            for (int pass = 0; pass < settings.NumberOfRushes; pass++)
            {
                StartNewRush();
                
                List<Vector3> route = (pass % 2 == 0) ? path : backwards;

                yield return StartCoroutine(MoveAlong(route));
                
                if (pass < settings.NumberOfRushes - 1)
                    yield return new WaitForSeconds(Random.Range(minPause, maxPause));
            }

            Finish();
        }
    }
}