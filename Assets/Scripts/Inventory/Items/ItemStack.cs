using System;

namespace Items
{
    public class ItemStack
    {
        public ItemData Data { get; }
        public int Amount { get; private set; }
        
        public event Action OnAmountChanged;

        public ItemStack(ItemData data, int amount = 1)
        {
            Data = data;
            Amount = amount;
        }

        internal void Add(int count)
        {
            Amount += count;
            
            if(Amount > 0)
                OnAmountChanged?.Invoke();
        }

        internal void Remove(int count)
        {
            Amount -= count;

            if(Amount > 0)
                OnAmountChanged?.Invoke();
        }
    }
}