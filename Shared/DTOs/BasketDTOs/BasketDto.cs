using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.BasketDTOs
{
    public class BasketDto
    {
        public string Id { get; set; }
        public ICollection<BasketItemDto> Items {get; set;}
    }
}
