using System;

namespace ChudoObuv.Models
{
    public class CartItem
    {
        public int GoodId { get; set; }
        public string Name { get; set; }
        public string ImagePath { get; set; }
        public int SizeId { get; set; }
        public decimal Size { get; set; }
        public int Quantity { get; set; }
        public decimal BasePrice { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Sum => UnitPrice * Quantity;
        public int Available {  get; set; }
    }
}
