using Items;
using Wallet.Enums;

namespace Shop.Data
{
    [System.Serializable]
    public class ShopItemEntry
    {
        public ItemData item;
        
        public CurrencyType currency;
        public int price;
    }
}