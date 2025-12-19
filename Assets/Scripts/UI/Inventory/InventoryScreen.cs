using System;
using Inventory;
using UnityEngine;

namespace UI.Inventory
{
    public class InventoryScreen : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Transform contentParent;
        [SerializeField] private InventorySlot slotPrefab;
        
        private InventoryController _inventoryController;

        private InventorySlot[] _slots;
        
        private bool _isInitialized;
        private bool _isOpeningPending;
        
        public void Construct(InventoryController inventoryController)
        {
            _inventoryController = inventoryController;
            
            InitializeSlots();

            if (_isOpeningPending)
            {
                _inventoryController.OnInventoryChanged += UpdateSlots;
                UpdateSlots();
            }
            
            _isInitialized = true;
        }

        private void OnEnable()
        {
            if (!_isInitialized)
            {
                _isOpeningPending = true;
                return;
            }
            
            _inventoryController.OnInventoryChanged += UpdateSlots;   
            UpdateSlots();
        }

        private void OnDisable()
        {
            _inventoryController.OnInventoryChanged -= UpdateSlots;
        }

        private void InitializeSlots()
        {
            _slots = new InventorySlot[_inventoryController.MaxSlots];
            
            for (int i = 0; i < _inventoryController.MaxSlots; i++) 
                _slots[i] = Instantiate(slotPrefab, contentParent);
        }

        private void UpdateSlots()
        {
            int stacksCount = _inventoryController.Stacks.Count;
            for (int i = 0; i < _slots.Length; i++)
            {
                if(i < stacksCount)
                    _slots[i].SetStack(_inventoryController.Stacks[i]);
                else
                    _slots[i].ClearSlot();
            }

            _isOpeningPending = false;
        }
    }
}