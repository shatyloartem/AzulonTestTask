using System;
using System.Collections.Generic;
using Items;

namespace Inventory.Interfaces
{
    public interface IInventoryController
    {
        public IReadOnlyList<ItemStack> Stacks { get; }
        public int MaxSlots { get; }
        
        public event Action OnInventoryChanged;
        
        public bool CanAdd(ItemData item);
        public bool CanAddStack();
        public bool Contains(ItemData item);
        public bool Contains(ItemData item, int amount);

        public void AddItem(ItemData item, int count = 1);
        public void AddItemToStack(ItemStack stack, int count = 1);
        public void AddStack(ItemStack stack);
        
        public bool RemoveItem(ItemData item, int count = 1);
        public bool RemoveItemFromStack(ItemStack stack, int count = 1);
        public void RemoveStack(ItemStack stack);
    }
}