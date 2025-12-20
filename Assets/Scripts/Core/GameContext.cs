using Environment;
using Inventory;
using Player;
using Shop;
using UI;
using UI.Inventory;
using UI.Shop;
using UnityEngine;
using Wallet;

namespace Core
{
    public class GameContext : MonoBehaviour
    {
        [SerializeField] private InventoryController inventoryController;
        [SerializeField] private GameStateController gameStateController;
        [SerializeField] private WalletController walletController;
        
        [SerializeField] private InventoryScreen inventoryScreen;
        [SerializeField] private ShopScreen shopScreen;
        [SerializeField] private PlayerController playerController;
        [SerializeField] private ScreensController screensController;
        [SerializeField] private ShopController shopController;
        [SerializeField] private Factory bakery;
        [SerializeField] private Factory mill;
        [SerializeField] private Factory field;
        [SerializeField] private ShopBuilding shopBuilding;
        
        private void Awake()
        {
            inventoryController.Construct(gameStateController);
            
            inventoryScreen.Construct(inventoryController);
            shopScreen.Construct(shopController, walletController);
         
            playerController.Construct(gameStateController);
            screensController.Construct(gameStateController);
            shopController.Construct(inventoryController, walletController, gameStateController);
            
            bakery.Construct(inventoryController);
            mill.Construct(inventoryController);
            field.Construct(inventoryController);
            shopBuilding.Construct(shopController);
        }
    }
}