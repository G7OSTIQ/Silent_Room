using Game.Scripts.Entities;
using Game.Scripts.Interactables;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Scripts.UI
{
    
    [RequireComponent(typeof(PanelRenderer))]
    public class UIPrompt : MonoBehaviour
    {
        [SerializeField] private PlayerInteraction playerInteraction;
        private PanelRenderer panelRenderer;
        private Label UiLabel;
        private IInteractable currentTarget; // What is the player looking right now
        private VisualElement lockIcon;

        private void Awake()
        {
            panelRenderer = GetComponent<PanelRenderer>();
            
            panelRenderer.RegisterUIReloadCallback(OnUIReload);
        }

        //When player is near an object it will detect and updates the player interaction
        private void OnEnable()
        {
            playerInteraction.TargetChanged += OnTargetChanged;
        }
        
        private void OnDisable()
        {
            playerInteraction.TargetChanged -= OnTargetChanged;
        }

        private void OnDestroy()
        {
            panelRenderer.UnregisterUIReloadCallback(OnUIReload);
        }


        private void OnUIReload(PanelRenderer panel, VisualElement root, int version) // remember the white are var here
        {
            UiLabel = root.Q<Label>("PromptLabel"); //calls the promptlabel from the uss code
            lockIcon = root.Q<VisualElement>("LockIcon");

            //Hides when the player isn't looking at anything
            Hide();
        }

        private void OnTargetChanged(IInteractable target) //Calls the bell when the player is looking at something new (or nothing)
        {
            currentTarget = target; 
            
            if (target != null)
                Show();
            else
            {
                Hide();
            }
            
        }

        private void Show()
        {
            if(UiLabel == null)
                return;
            
            UiLabel.style.display = DisplayStyle.Flex; // make is show
        }
        
        private void Hide()
        {
            if(UiLabel == null)
                return;
            
            if (lockIcon != null)
                lockIcon.style.display = DisplayStyle.None;
            
            UiLabel.style.display = DisplayStyle.None; // make is hide
        }

        private void Update()
        {
            if(currentTarget == null || UiLabel == null)
                return;

           UiLabel.text = currentTarget.PromptText;
            
            if(lockIcon != null)
            {
                bool showLock = currentTarget is ILockable lockable && lockable.IsLocked;
                lockIcon.style.display = showLock ? DisplayStyle.Flex : DisplayStyle.None;
            }
        }
        
        
        
    }
}