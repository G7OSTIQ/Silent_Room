using System.Collections;
using System.Collections.Generic;
using Game.Scripts.Entities;
using UnityEngine;

namespace Game.Scripts

{
    public class RushCreature : Creature
    {
        [SerializeField] private float pauseBetweenRushes = 1f;
        
        protected override IEnumerator AttackRoutine(List<Vector3> path)
        {
            for (int rush = 0; rush < settings.NumberOfRushes; rush++)
            {
                StartNewRush();
                transform.position = path[0];
                yield return StartCoroutine(MoveAlong(path));

                if (rush < settings.NumberOfRushes - 1)
                    yield return new WaitForSeconds(pauseBetweenRushes);
            }

            Finish();
        }
        
        /* Testing for the start for the first creture was rush that goes from starting point to the end point.
        protected override IEnumerator AttackRoutine(List<Vector3> path)
        {
            for (int rush = 0; rush < settings.NumberOfRushes; rush++)
            {
                StartNewRush();
                transform.position = path[0];

                for (int i = 1; i < path.Count; i++)
                {
                    Vector3 target = path[i];

                    // Face the point we're heading to
                    transform.rotation = Quaternion.LookRotation(target - transform.position);

                    while (Vector3.Distance(transform.position, target) > 0.05f)
                    {
                        transform.position =
                            Vector3.MoveTowards(transform.position, target, settings.Speed * Time.deltaTime);
                        yield return null;
                    }
                }

                if (rush < settings.NumberOfRushes - 1)
                    yield return new WaitForSeconds(pauseBetweenRushes);
            }

            Finish();
        }
        */
    }
}