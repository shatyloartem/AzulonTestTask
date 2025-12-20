using Player.Interfaces;
using Shop.Data;
using Shop.Interfaces;
using UnityEngine;

namespace Shop
{
    public class ShopBuilding : MonoBehaviour, IInteractable
    {
        [SerializeField] private ShopConfig shopConfig;

        private IShopController _shopController;
        
        public void Construct(IShopController shopController)
        {
            _shopController = shopController;
        }
        
        public void Interact()
        {
            _shopController.OpenShop(shopConfig);
        }
    }
}
