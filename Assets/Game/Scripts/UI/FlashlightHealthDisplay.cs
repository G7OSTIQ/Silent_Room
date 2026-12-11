using System.Collections;
using UnityEngine;
using Game.Scripts.Entities;

namespace Game.Scripts.UI
{
    public class FlashlightHealthDisplay : MonoBehaviour
    {
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private Light beam;
        [SerializeField] private Renderer[] leds;
        [SerializeField] private Material ledGreen; // this are for the materails
        [SerializeField] private Material ledYellow;
        [SerializeField] private Material ledRed;
        [SerializeField] private Material ledOff;
        [SerializeField] private float fullIntensity = 6f;
        [SerializeField] private float lowIntensity = 2f; // change 0.8f too dark
        [SerializeField] private float maxFlickerTime = 0.25f;
        
        private Coroutine lowBatteryRoutine;
        private void OnEnable()
        {
            playerHealth.HealthChanged += OnHealthChanged;
        }
        private void OnDisable()
        {
            playerHealth.HealthChanged -= OnHealthChanged;
        }
        private void OnHealthChanged(int current, int max)
        {
            if (lowBatteryRoutine != null) //if healed by 1 after being 1 hp the flicker will stop
            {
                StopCoroutine(lowBatteryRoutine);
                lowBatteryRoutine = null;
            }
            
            Material litMaterial = PickColour(current, max);
            
            for (int i = 0; i < leds.Length; i++) 
            {
                if (i < current)
                    leds[i].sharedMaterial = litMaterial; 
                else
                    leds[i].sharedMaterial = ledOff;
            }
            
            if (current <= 0)
            {
                beam.enabled = false; //lights out
                return;
            }

            beam.enabled = true;
            float healthPercent = (float)current / max;
            beam.intensity = Mathf.Lerp(lowIntensity, fullIntensity, healthPercent); //beam sets the light intensity and Mathf.Lerp will pick up the brightness from low 2 to a full 6 from the var at the start
            
            if (current == 1) // if 1hp then start doing the flickering
                lowBatteryRoutine = StartCoroutine(LowBatteryRoutine());
        }
        private Material PickColour(int current, int max)
        {
            if (current <= 1)
                return ledRed; //if hp is 1 or less picks colour red

            if (current <= max / 2)
                return ledYellow; //if hp is 2 or less then pick yellow

            return ledGreen; //else above green
        }
        
        private IEnumerator LowBatteryRoutine()
        {
            bool on = true;
            
            while (true)
            {// what his does it flickers the light when it's at red
                on = !on; 
                leds[0].sharedMaterial = on ? ledRed : ledOff;
                beam.intensity = on ? lowIntensity : lowIntensity * 0.3f;
                yield return new WaitForSeconds(Random.Range(0.05f, maxFlickerTime));
            }
        }
        
    }
}