using Inventory;
using UI.Inventory;
using UnityEngine;

namespace Core
{
    public class GameContext : MonoBehaviour
    {
        [SerializeField] private InventoryController inventoryController;

        [SerializeField] private InventoryScreen inventoryScreen;

        private void Awake()
        {
            inventoryScreen.Construct(inventoryController);
        }
    }
}