using System;
using Core;
using Core.GameStateController;
using Core.GameStateController.Utilities;
using Inventory.Interfaces;
using Shop.Data;
using Shop.Interfaces;
using UnityEngine;
using Wallet.Interfaces;

namespace Shop
{
    public class ShopController : MonoBehaviour, IShopController
    {
        private IInventoryController _inventoryController;
        private GameStateController _stateController;
        private IWalletController _walletController;
        
        public event Action<ShopConfig> OnShopOpened;
        public event Action OnShopClosed;
        public event Action<ShopItemEntry> OnPurchaseSuccess;
        public event Action<ShopItemEntry, string> OnPurchaseFailed;
        
        public ShopConfig CurrentShopConfig { get; private set; }
        
        public void Construct(
            IInventoryController inventoryController,
            IWalletController walletController,
            GameStateController stateController)
        {
            _inventoryController = inventoryController;
            _walletController = walletController;
            _stateController = stateController;
        }

        public void OpenShop(ShopConfig config)
        {
            CurrentShopConfig = config;
            OnShopOpened?.Invoke(config);
            _stateController.SetState(GameState.Shop);
        }

        public void CloseShop()
        {
            CurrentShopConfig = null;
            OnShopClosed?.Invoke();
            _stateController.SetState(GameState.Gameplay);
        }

        public void Buy(ShopItemEntry entry)
        {
            if (_walletController.GetAmount(entry.currency) < entry.price)
            {
                OnPurchaseFailed?.Invoke(entry, "Not enough money.");
                return;
            }
            
            if (!_inventoryController.CanAdd(entry.item))
            {
                OnPurchaseFailed?.Invoke(entry, "No space in inventory.");
                return;
            }
            
            _walletController.Spend(entry.currency, entry.price);
            _inventoryController.AddItem(entry.item);
            
            OnPurchaseSuccess?.Invoke(entry);
        }
    }
}