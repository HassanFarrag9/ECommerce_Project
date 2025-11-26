using DomianLayer.Models.ProductModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomianLayer.Models.OrderModule
{
    public class OrderItem:BaseEntity<int>
    {
        public ProductItemOrderd product { get; set; } = null!;
        public decimal price { get; set; }
        public int Quantity {  get; set; }
    }
}
