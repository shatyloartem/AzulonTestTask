namespace Items
{
    public class ItemStack
    {
        public ItemData Data { get; }
        public int Amount { get; private set; }

        public ItemStack(ItemData data, int amount = 1)
        {
            Data = data;
            Amount = amount;
        }

        internal void Add(int count)
        {
            Amount += count;
        }

        internal void Remove(int count)
        {
            Amount -= count;
        }
    }
}