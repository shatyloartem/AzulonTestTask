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
        [SerializeField] private GameStateController.GameStateController gameStateController;
        [SerializeField] private WalletController walletController;

        [SerializeField] private PlayerController playerController;
        [SerializeField] private ScreensController screensController;
        [SerializeField] private ShopController shopController;
        
        [SerializeField] private InventoryScreen inventoryScreen;
        [SerializeField] private ShopScreen shopScreen;

        [SerializeField] private Factory bakery;
        [SerializeField] private Factory mill;
        [SerializeField] private Factory field;
        [SerializeField] private ShopBuilding shopBuilding;
        
        private void Awake()
        {
            inventoryController.Construct(gameStateController);
            screensController.Construct(gameStateController);
            shopController.Construct(inventoryController, walletController, gameStateController);
            playerController.Construct(gameStateController);
            
            inventoryScreen.Construct(inventoryController);
            shopScreen.Construct(shopController, walletController);
            
            bakery.Construct(inventoryController);
            mill.Construct(inventoryController);
            field.Construct(inventoryController);
            shopBuilding.Construct(shopController);
        }
    }
}