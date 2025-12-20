using System;
using Items;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Inventory
{
    public class InventorySlot : MonoBehaviour
    {
        [SerializeField] private Image iconImage;
        [SerializeField] private Text amountText;

        private ItemStack _stack;
        
        public void SetStack(ItemStack stack)
        {
            _stack = stack 
                ?? throw new ArgumentNullException(nameof(stack), "Stack cannot be null.");
            
            stack.OnAmountChanged += UpdateUI;
            UpdateUI();
        }

        public void ClearSlot()
        {
            if(_stack == null)
                return;
            
            _stack.OnAmountChanged -= UpdateUI;
            ClearUI();
        }

        private void UpdateUI()
        {
            iconImage.sprite = _stack.Data.Icon;
            iconImage.gameObject.SetActive(true);

            if (_stack.Amount <= 1)
            {
                amountText.gameObject.SetActive(false);
                return;
            }
            
            amountText.text = _stack.Amount.ToString();
            amountText.gameObject.SetActive(true);
        }

        private void ClearUI()
        {
            iconImage.gameObject.SetActive(false);
            amountText.gameObject.SetActive(false);
        }
    }
}