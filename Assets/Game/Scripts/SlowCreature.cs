using System;
using System.Collections;
using System.Collections.Generic;
using Game.Scripts.Entities;
using UnityEngine;

namespace Game.Scripts
{
    public class SlowCreature : Creature
    {
        [SerializeField, Min(0.1f)] private float takingdmg = 1.5f;

        private float takeNextDmgTimel; //when can it attack the player again

        protected override IEnumerator AttackRoutine(List<Vector3> path)
        {
           transform.position =  path[0];
           yield return StartCoroutine(MoveAlong(path));
           Finish();
        }

        protected override void OnTriggerEnter(Collider other) //this is here because this mob will kill the player so this mob will not do a single hit
        {
            
        }

        private void OnTriggerStay(Collider other)
        {
            if (Time.time < takeNextDmgTimel) //If not time to hit player then wait
                return;
            if (TryDamage(other,HitDamage)) //try hurting the player if it worked it has to wait until it can hit again
            {
                takeNextDmgTimel = Time.time + takingdmg;
            }
        }
    }
}