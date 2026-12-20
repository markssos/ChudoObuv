using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChudoObuv.Models
{
    public class OrderCard
    {
        public int Id { get; set; }
        public  DateTime Date  { get; set; }
        public string ClientFIO {  get; set; }
        public decimal Total { get; set; }
    
    }
}
