using ChudoObuv.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
namespace ChudoObuv.Data
{
    internal class OrderService
    {
        public List<OrderCard> GetOrders()
        {
            using (var db = new ChudoObuvEntities1())
            {

                var orders = db.Orders.Include(o => o.Users).Include(o => o.Order_position).ToList();
                return orders.Select(o => new OrderCard { Id = o.id_order, Date = o.date_order, ClientFIO = o.Users.user_surname + " " + o.Users.user_firstname + " " + o.Users.user_patronymic, Total = o.Order_position.Sum(op => op.price * op.count) }).OrderByDescending(c => c.Date).ToList();
            }
        }
        public List<OrderLine> GetOrderLines(int orderId)
        {
            using (var db = new ChudoObuvEntities1())
            {
                var orderline = db.Order_position.Where(op => op.id_order == orderId);
                return orderline.Select(op => new OrderLine { PositionId = op.id_position, ProductName = op.Warehouse.Goods.name_product, Manufacturer = op.Warehouse.Goods.Manufacturers.manufact_name, Size = op.Warehouse.Sizes.size, Count = op.count, Price = op.price }).ToList();


            }
        }

        public void UpdateOrderDate(int orderId, DateTime newDate)
        {
            using (var db = new ChudoObuvEntities1())
            {

                var order = db.Orders.FirstOrDefault(o => o.id_order == orderId);
                if (order == null) return;
                order.date_order = newDate;
                db.SaveChanges();

                
            }

        }
        public void DeleteOrderPosition(int positionId)
        {
            using (var db = new ChudoObuvEntities1())
            using (var tx = db.Database.BeginTransaction())
            {
                var pos = db.Order_position.FirstOrDefault(p => p.id_position == positionId);
                if (pos == null) return;
                var stock = db.Warehouse.FirstOrDefault(w => w.Good_id == pos.good_id && w.id_size == pos.id_size);
                if (stock != null)
                {
                    stock.count_remainder += pos.count;
                }
                db.Order_position.Remove(pos);
                db.SaveChanges();
                tx.Commit();
            }

        }

        public void DeleteOrder(int orderId)
        {
            using (var db = new ChudoObuvEntities1())
            using (var tx = db.Database.BeginTransaction())
            {
                var order = db.Orders.Include(o => o.Order_position).FirstOrDefault(o => o.id_order == orderId);
                if (order == null) return;
                foreach (var pos in order.Order_position.ToList())
                {
                    var stock = db.Warehouse.FirstOrDefault(w => w.Good_id == pos.good_id && w.id_size == pos.id_size);
                    if (stock != null)
                    {
                        stock.count_remainder += pos.count;
                    }
                    db.Order_position.Remove(pos);
                }
                db.Orders.Remove(order);
                db.SaveChanges();
                tx.Commit();
            }
        }
    }
}
