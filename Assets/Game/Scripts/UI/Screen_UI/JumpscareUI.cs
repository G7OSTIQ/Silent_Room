using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Scripts.UI.Screen_UI
{
    public class JumpscareUI : MonoBehaviour
    {
        [SerializeField] private float growTime = 1.2f; // how long the face will grow
        [SerializeField] private float holdTime = 0.4f; // The time it holds until itb get's more bigger
        [SerializeField] private float startScale = 0.2f; //  staring scale
        [SerializeField] private float endScale = 1.8f; // The final scale of the jumpscare
        [SerializeField] private float maxShake = 20f; //

        private PanelRenderer panelRenderer;
        private VisualElement rootElement; //the UXML Doc full image black
        private VisualElement face; //  the images face

        private void Awake()
        {
            panelRenderer = GetComponent<PanelRenderer>();
            panelRenderer.RegisterUIReloadCallback(OnUIReload);
        }

        private void OnDestroy()
        {
            panelRenderer.UnregisterUIReloadCallback(OnUIReload);
        }

        private void OnUIReload(PanelRenderer panel, VisualElement root, int version)
        {
            // When ui is done loadinig, find the elements name from the UI tool and hide everything
            rootElement = root.Q<VisualElement>("JumpscareRoot");
            face = root.Q<VisualElement>("CreatureFace");
            Hide();
        }

        public void Play(Action onFinished)
        {
            StartCoroutine(JumpscareRoutine(onFinished));
        }

        private IEnumerator JumpscareRoutine(Action onFinished)
        {
            if (rootElement == null ||
                face == null) // if the ui is not ready, skip the jumpscare however still play the game over screen
            {
                onFinished?.Invoke();
                yield break;
            }

            rootElement.style.display = DisplayStyle.Flex;

            float timePassed = 0f;

            while (timePassed < growTime)
            {
                timePassed += Time.deltaTime;
                float progress = timePassed / growTime;

                float size = Mathf.Lerp(startScale, endScale, progress * progress);
                face.style.scale = new Scale(new Vector3(size, size, 1f));


                float shake = maxShake * progress; // Shake more and more as it gets closer
                face.style.translate = new Translate(
                    UnityEngine.Random.Range(-shake, shake),
                    UnityEngine.Random.Range(-shake, shake));

                yield return null; 
            }
            
            yield return new WaitForSeconds(holdTime); // wait for a while
            
            Hide(); // once done hide it and the gameoverstate takes over
            onFinished?.Invoke();
        }
        
        private void Hide()
        {
            if (rootElement == null || face == null)
                return;

            rootElement.style.display = DisplayStyle.None;
            face.style.scale = new Scale(new Vector3(startScale, startScale, 1f));
            face.style.translate = new Translate(0, 0);
        }
    }
}


    
