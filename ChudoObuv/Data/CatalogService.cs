using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using ChudoObuv.Models;

namespace ChudoObuv.Data
{
    internal class CatalogService
    {
        public List<ProductCard> GetProductCards()
        {
            using (var db = new ChudoObuvEntities1())
            {
                var goods = db.Goods.Include(g=>g.Manufacturers).Include(c=>c.Categories).Include(w=>w.Warehouse).ToList();
                var today = DateTime.Today;
                var monthStart = new DateTime(today.Year, today.Month, 1);
                var prevStart = monthStart.AddMonths(-1);

                var orderedIds = (from op in db.Order_position
                                  join o in db.Orders on op.id_order equals o.id_order
                                  where o.date_order >= prevStart && o.date_order < monthStart
                                  select op.good_id).Distinct().ToList();
                                 
                var cards = new List<ProductCard>();
                foreach(var g in goods)
                {
                    var card = new ProductCard();
                    var discountPercent = orderedIds.Contains(g.good_id) ? 0 : 25;
                    var finalPrice = Math.Round(g.price * (100 - discountPercent) / 100m, 2);
                    var total = g.Warehouse.Sum(w => w.count_remainder);

                    card.Id=g.good_id;
                    card.Name=g.name_product;
                    card.Description = g.description;
                    card.Category = g.Categories.category_name;
                    card.Manufacturer = g.Manufacturers.manufact_name;
                    card.ImagePath = string.IsNullOrEmpty(g.photo) ? "/Resources/picture.png": "/Resources/Images/" + g.photo;
                    card.Consist = g.consist;
                    card.Price = g.price;
                    card.FinalPrice = finalPrice;
                    card.DiscountPercent = discountPercent;
                    card.HasDiscount = discountPercent > 0;
                    card.TotalQuantity = total;
                    card.IsLowStock = total <= 3;
                    card.QuantityText = total > 5 ? "много" : "мало";

                    
                    cards.Add(card);
                }
                return cards;
            }
        }
        public List<SizeOption> GetSizesForProduct(int goodId)
        {
            using (var db = new ChudoObuvEntities1())
            {
              return db.Warehouse.Where(w=>w.Good_id==goodId).Select(w=>new SizeOption { IdSize = w.id_size,Size = w.Sizes.size,Available = w.count_remainder}).OrderBy(s=>s.Size).ToList();
            }
        }
        public CatalogService() { }
    }
}
