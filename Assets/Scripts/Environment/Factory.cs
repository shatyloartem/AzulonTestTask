using Inventory.Interfaces;
using Items;
using Player.Interfaces;
using UnityEngine;

namespace Environment
{
    public class Factory : MonoBehaviour, IInteractable
    {
        [SerializeField] private bool hasConsumableItem = true;
        [SerializeField] private ItemData consumableItem;
        [SerializeField] private int consumableItemAmount = 1;
    
        [SerializeField] private ItemData resultItem;
        [SerializeField] private int resultItemAmount = 1;

        private IInventoryController _inventoryController;
        
        public void Construct(IInventoryController inventoryController)
        {
            _inventoryController = inventoryController;
        }
        
        public void Interact()
        {
            if (hasConsumableItem && !_inventoryController.Contains(consumableItem, consumableItemAmount)) 
                return;
            
            if(hasConsumableItem)
                _inventoryController.RemoveItem(consumableItem, consumableItemAmount);

            if (_inventoryController.CanAdd(resultItem))
            {
                _inventoryController.AddItem(resultItem, resultItemAmount);   
            }
            else
            {
                Debug.LogWarning("Can't add item, inventory full.");
                // TODO: Handle this. For example, drop on ground.
            }
        }
    }
}
