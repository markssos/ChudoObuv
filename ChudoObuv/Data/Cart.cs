using System.Collections.Generic;
using System.Linq;
using ChudoObuv.Models;

namespace ChudoObuv.Data
{
    public static class Cart
    {
        public static List<CartItem> Items { get; } = new List<CartItem>();
        public static decimal Total => Items.Sum(i => i.Sum);
        public static decimal TotalDiscount => Items.Sum(i => (i.BasePrice - i.UnitPrice) * i.Quantity);

        public static void Clear()
        {
            Items.Clear();
        }
    }
}
