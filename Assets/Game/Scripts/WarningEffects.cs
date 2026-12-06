using System.Collections;
using UnityEngine;

namespace Game.Scripts
{
    public class WarningEffects : MonoBehaviour
    {
        [SerializeField] private Transform cameraTransform;// for shaking camera both two lines
        [SerializeField, Range(0f, 0.2f)] private float shakeStrenght = 0.03f;
        [SerializeField] private float minFlickerTime = 0.05f;
        [SerializeField] private float maxFlickerTime = 0.2f;
        
         public IEnumerator PlayRoutine(float duration)
        {
            
            Light[] lights = FindRoomLights(); // Find the room lights (every light except the sun)

           
            Vector3 cameraStart = cameraTransform.localPosition;  // Remember where the camera normally sits, so we can put it back if camera shakes

            float timePassed = 0f;
            //float nextFlicker = 0f;   // when the lights should change next
            float[] nextFlickerTimes = new float[lights.Length]; // this is needed for the lights will flicker not all the same
            
            while (timePassed < duration)
            {
                timePassed += Time.deltaTime;

                // a tiny random jump every frame for camera glitch.. will remove depends on playtesting
                cameraTransform.localPosition = cameraStart + Random.insideUnitSphere * shakeStrenght;
                
                for (int i = 0; i < lights.Length; i++)
                {
                    if (lights[i] == null)
                        continue;
                    
                    if (timePassed >= nextFlickerTimes[i])
                    {
                        lights[i].enabled = Random.value > 0.5f;  
                        
                        nextFlickerTimes[i] = timePassed + Random.Range(minFlickerTime, maxFlickerTime);
                    }
                }
                
                /*
                // only every now and then, the lights will flicker
                if (timePassed >= nextFlicker)
                {
                    foreach (Light light in lights)
                    {
                        // The light might have been deleted with an old room
                        if (light != null)
                            light.enabled = Random.value > 0.5f;   // 50/50 on or off
                    }

                    // Then pick a random time for the next flicker
                    nextFlicker = timePassed + Random.Range(minFlickerTime, maxFlickerTime);
                }
                */

                yield return null;   // wait for the next frame coz it;s in a while loop
            }

            //put everything back to normal
            cameraTransform.localPosition = cameraStart;

            foreach (Light light in lights)
            {
                if (light != null)
                    light.enabled = true; // place lights back to normal
            }
        }

        
        private Light[] FindRoomLights() // Finds every light in the scene except Directional lights (the sun)
        {
            // Find ALL lights in the scene
            Light[] allLights = FindObjectsByType<Light>(FindObjectsSortMode.None);

            // Count the ones that are NOT directional
            int count = 0;
            foreach (Light light in allLights)
            {
                if (light.type != LightType.Directional) // meaning if not the sun
                    count++;
            }

            // Put them in a new array of the right size
            Light[] roomLights = new Light[count];
            int index = 0;
            foreach (Light light in allLights)
            {
                if (light.type != LightType.Directional)
                {
                    roomLights[index] = light;
                    index++;
                }
            }

            return roomLights;
        }
    }
}