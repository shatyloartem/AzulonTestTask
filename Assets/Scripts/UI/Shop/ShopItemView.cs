using System;
using Shop.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Shop
{
    public class ShopItemView : MonoBehaviour
    {
        [SerializeField] private Image iconImage;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI priceText;
        
        private ShopItemEntry _itemEntry;
        private Action<ShopItemEntry> _purchaseItemAction;
        private string _currencySymbol;
        
        public void Initialize(ShopItemEntry entry, string currencySymbol, Action<ShopItemEntry> purchaseItemAction)
        {
            _itemEntry = entry;
            _purchaseItemAction = purchaseItemAction;
            _currencySymbol = currencySymbol;
            
            RefreshView();
        }

        public void Purchase()
        {
            _purchaseItemAction?.Invoke(_itemEntry);
        }

        private void RefreshView()
        {
            iconImage.sprite = _itemEntry.item.Icon;
            nameText.text = _itemEntry.item.name;
            priceText.text = $"{_currencySymbol} {_itemEntry.price.ToString()}";
        }
    }
}