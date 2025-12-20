using System;
using Shop.Data;

namespace Shop.Interfaces
{
    public interface IShopController
    {
        public event Action<ShopConfig> OnShopOpened;
        public event Action OnShopClosed;
        public event Action<ShopItemEntry> OnPurchaseSuccess;
        public event Action<ShopItemEntry, string> OnPurchaseFailed;

        public ShopConfig CurrentShopConfig { get; }
        
        public void OpenShop(ShopConfig config);
        public void CloseShop();
        public void Buy(ShopItemEntry entry);
    }
}
