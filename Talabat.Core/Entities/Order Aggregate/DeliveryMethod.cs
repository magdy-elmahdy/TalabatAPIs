using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Talabat.Core.Entities.Order_Aggregate
{
    //طريقه التوصيل 
    public class DeliveryMethod :BaseEntity
    {
        public string ShortName { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Cost { get; set; } = 0;
        public string DeliveryTime { get; set; } = null!;
        public List<Order>? Orders { get; set; }
    }
}
