using Game.Scripts.Managers;
using Game.Scripts.States;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Scripts.UI.Screen_UI
{
    
    //Code is similair to the Gameover screen
    [RequireComponent(typeof(PanelRenderer))]
    public class TitleUI : MonoBehaviour
    {
        private PanelRenderer panelRenderer;
        private VisualElement rootElement;   // the whole title screen
        private TitleState titleState;
        private static bool skipTitle;
        private bool shouldBeVisible; // issue with ui where does not appear at at start so we need to see if the ui was ready or not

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
            rootElement = root.Q<VisualElement>("TitleRoot");
            
            Button playButton = root.Q<Button>("PlayButton");
            playButton.clicked += OnPlayClicked;

            // Hidden until TitleState shows it
            //Hide();
            UpdateVisibility();
        }

        private void OnPlayClicked()
        {
            GameManager.Instance.StartGame();
        }
        
        public void Show()
        {
            shouldBeVisible = true;
            UpdateVisibility();
            /*
            if (rootElement == null)
                return;

            rootElement.style.display = DisplayStyle.Flex;   
            */
        }

        // Called by TitleState when leaving the title screen
        public void Hide()
        {
            shouldBeVisible = false;
            UpdateVisibility();
            /*
            if (rootElement == null)
                return;

            rootElement.style.display = DisplayStyle.None; 
            */
        }
        
        private void UpdateVisibility()
        {
            if (rootElement == null) // if UI is not ready onuiReload will cal it again when it is ready.
                return;

            rootElement.style.display = shouldBeVisible ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}
