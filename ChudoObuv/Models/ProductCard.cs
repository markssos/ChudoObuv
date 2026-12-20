using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChudoObuv.Models
{
    public class ProductCard
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public string Manufacturer { get; set; }
        public string ImagePath { get; set; }
        public string Consist { get; set; }
        public decimal Price { get; set; }
        public decimal FinalPrice { get; set; }
        public int DiscountPercent { get; set; }
        public bool HasDiscount { get; set; }
        public int TotalQuantity { get; set; }
        public bool IsLowStock { get; set; }
        public string QuantityText { get; set; }

    }
}
