using System.Collections.Generic;

namespace Practise_5.Services
{
    public static class GuestCart
    {
        // productId -> quantity
        public static Dictionary<int, int> Items = new Dictionary<int, int>();

        public static void Add(int productId)
        {
            if (Items.ContainsKey(productId))
                Items[productId] = Items[productId] + 1;
            else
                Items[productId] = 1;
        }

        public static void SetQty(int productId, int qty)
        {
            if (qty <= 0)
            {
                if (Items.ContainsKey(productId)) Items.Remove(productId);
                return;
            }

            Items[productId] = qty;
        }

        public static void Remove(int productId)
        {
            if (Items.ContainsKey(productId))
                Items.Remove(productId);
        }

        public static void Clear()
        {
            Items.Clear();
        }
    }
}
