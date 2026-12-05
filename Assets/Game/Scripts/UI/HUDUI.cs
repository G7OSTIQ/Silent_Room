using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Scripts.UI
{
    
    [RequireComponent(typeof(PanelRenderer))]
    public class HUDUI : MonoBehaviour
    {
        [SerializeField] private RoomManager roomManager;
        private PanelRenderer panelRenderer;
        private Label roomLabel;     
        private int currentRoomCount;  // remember the last count 

        private void Awake()
        {
            panelRenderer = GetComponent<PanelRenderer>();
            panelRenderer.RegisterUIReloadCallback(OnUIReload);
        }
        
        private void OnEnable()
        {
            roomManager.RoomCountChanged += OnRoomCountChanged;
        }
        
        private void OnDisable()
        {
            roomManager.RoomCountChanged -= OnRoomCountChanged;
        }

        private void OnDestroy()
        {
            panelRenderer.UnregisterUIReloadCallback(OnUIReload);
        }
        private void OnUIReload(PanelRenderer panel, VisualElement root, int version)
        {
            roomLabel = root.Q<Label>("RoomLabel");
            UpdateRoomLabel();
        }
        
        private void OnRoomCountChanged(int newCount)
        {
            currentRoomCount = newCount;   // remember the room
            UpdateRoomLabel();             // and show it (if the UI is ready)
        }

        // Displays the room count into the label
        private void UpdateRoomLabel()
        {
            // UI not ready yet? It'll be shown in onuireload instead.
            if (roomLabel == null)
                return;

            roomLabel.text = "Room " + currentRoomCount;
        }
    }
}