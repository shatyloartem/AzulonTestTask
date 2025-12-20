using Environment;
using Inventory;
using Player;
using UI;
using UI.Inventory;
using UnityEngine;

namespace Core
{
    public class GameContext : MonoBehaviour
    {
        [SerializeField] private InventoryController inventoryController;
        [SerializeField] private GameStateController gameStateController;
        
        [SerializeField] private InventoryScreen inventoryScreen;
        [SerializeField] private PlayerController playerController;
        [SerializeField] private ScreensController screensController;
        [SerializeField] private Factory bakery;
        [SerializeField] private Factory mill;
        [SerializeField] private Factory field;

        private void Awake()
        {
            inventoryController.Construct(gameStateController);
            
            inventoryScreen.Construct(inventoryController);
         
            playerController.Construct(gameStateController);
            screensController.Construct(gameStateController);
            
            bakery.Construct(inventoryController);
            mill.Construct(inventoryController);
            field.Construct(inventoryController);
        }
    }
}