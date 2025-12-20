using UnityEngine;
using Wallet.Enums;

namespace Shop.Data
{
    [CreateAssetMenu(menuName = "Shop/Shop Config")]
    public class ShopConfig : ScriptableObject
    {
        public string shopId;
        public string displayName;

        public ShopItemEntry[] items;
        public CurrencyType[] currenciesToShow;
    }
}