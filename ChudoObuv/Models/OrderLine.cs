using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChudoObuv.Models
{
    public class OrderLine
    {
        public int PositionId { get; set;}
        public string ProductName {  get; set;}
        public string Manufacturer { get; set;}
        public decimal Size {  get; set;}
        public int Count {  get; set;}
        public decimal Price {  get; set;}
        public decimal Sum => Price * Count;
    }
}
