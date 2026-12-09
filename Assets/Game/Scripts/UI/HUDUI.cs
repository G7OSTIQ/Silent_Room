using UnityEngine;
using UnityEngine.UIElements;
using Game.Scripts.Content;
using Game.Scripts.Managers;

namespace Game.Scripts.UI
{
    
    [RequireComponent(typeof(PanelRenderer))]
    public class HUDUI : MonoBehaviour //IInventory
    {
        [SerializeField] private RoomManager roomManager;
        private PanelRenderer panelRenderer;
        private Label roomLabel;  
        private VisualElement keySlot; //key icon
        private VisualElement BatterySlot; // battery icon
        private Label keyCountLabel;  
        private Label BatteryCountLabel;
        //private Label itemsLabel; // For HUD that will display the items
        private int currentRoomCount;  // remember the last count 

        private void Awake()
        {
            panelRenderer = GetComponent<PanelRenderer>();
            panelRenderer.RegisterUIReloadCallback(OnUIReload);
        }
        
        private void Start()
        {
            GameManager.Instance.Inventory.Changed += UpdateItemsLabel; // inventory will be in gamemanager and will be ready when game starts
            UpdateItemsLabel();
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
            if (GameManager.Instance != null)
                GameManager.Instance.Inventory.Changed -= UpdateItemsLabel;
        }
        private void OnUIReload(PanelRenderer panel, VisualElement root, int version)
        {
            roomLabel = root.Q<Label>("RoomLabel"); //When UI is read find the labels by it's name and show them
            //itemsLabel = root.Q<Label>("ItemsLabel");
            keySlot = root.Q<VisualElement>("KeySlot");
            BatterySlot = root.Q<VisualElement>("BatterySlot");
            keyCountLabel = root.Q<Label>("KeyCount");
            BatteryCountLabel = root.Q<Label>("BatteryCount");
            UpdateRoomLabel();
            UpdateItemsLabel();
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
        
        private void UpdateItemsLabel()
        {
            /*if (keyCountLabel == null || GameManager.Instance == null) // if ui is not ready recheck from onuireload instead.
                return;*/
            
            if (keySlot == null || BatterySlot == null || keyCountLabel == null || BatteryCountLabel == null)
                return;
            
            if (GameManager.Instance == null)
                return;

            IInventory inventory = GameManager.Instance.Inventory;
            inventory.Items.TryGetValue(ItemType.Key, out int keys);
            inventory.Items.TryGetValue(ItemType.SurivivalKit, out int battery);
            
            keyCountLabel.text = keys.ToString();
            BatteryCountLabel.text = battery.ToString();
            keySlot.style.opacity = keys > 0 ? 1f : 0.35f; // fades out if player does not have any
            BatterySlot.style.opacity = battery > 0 ? 1f : 0.35f;
        }
    }
}