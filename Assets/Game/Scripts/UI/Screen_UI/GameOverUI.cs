using Game.Scripts.Managers;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Scripts.UI.Screen_UI
{
    [RequireComponent(typeof(PanelRenderer))]
    public class GameOverUI : MonoBehaviour
    {
        private PanelRenderer panelRenderer;
        private VisualElement rootElement;   // the whole div screen
        private Label scoreLabel;
        private Label bestLabel;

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
            rootElement = root.Q<VisualElement>("GameOverRoot");
            scoreLabel = root.Q<Label>("ScoreLabel");
            bestLabel = root.Q<Label>("BestLabel");

            
            Button restartButton = root.Q<Button>("RestartButton");
            restartButton.clicked += OnRestartClicked; // When the button is clicked, run OnRestartClicked
            // Hidden while playing
            Hide();
        }

        private void OnRestartClicked()
        {
            GameManager.Instance.RestartGame();
        }

        // GameoverState is called and then fills in the numbers and show the screen
        public void Show(int score, int best)
        {
            if (rootElement == null)
                return;

            scoreLabel.text = "You reached room " + score;
            bestLabel.text = "Best: " + best;

            rootElement.style.display = DisplayStyle.Flex;   // visible
        }

        public void Hide()
        {
            if (rootElement == null)
                return;

            rootElement.style.display = DisplayStyle.None;   // hide it
        }
    }
}