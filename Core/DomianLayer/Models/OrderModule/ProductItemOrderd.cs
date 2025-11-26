using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomianLayer.Models.OrderModule
{
    public class ProductItemOrderd
    {
        public int ProductId {  get; set; }
        public string ProductName { get; set; } = default!;
        public string ProdcutUrl { get; set; } = default!;

    }
}
