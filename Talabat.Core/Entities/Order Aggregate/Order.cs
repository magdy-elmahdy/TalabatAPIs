using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.Core.Entities.Order_Aggregate
{
    public class Order:BaseEntity
    {
        private Order()
        {
            
        }
        public Order(string buyerEmail, Address shippingAddress, DeliveryMethod? deliveryMethod, ICollection<OrderItem> items, decimal subTotal)
        {
            BuyerEmail = buyerEmail;
            ShippingAddress = shippingAddress;
            DeliveryMethod = deliveryMethod;
            Items = items;
            SubTotal = subTotal;
        }

        public string BuyerEmail { get; set; } = null!;
        public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.UtcNow;
        public OrderStatus Status { get; set; } = OrderStatus.pending;
        public Address ShippingAddress { get; set; } = null!;
        //[ForeignKey("DeliveryMethod")]
        public int? DeliveryMethodId { get; set; }

        public DeliveryMethod? DeliveryMethod { get; set; }
        public ICollection<OrderItem> Items { get; set; } = new HashSet<OrderItem>();
        //سعر الاورد من غير الشحن 
        public decimal SubTotal { get; set; }
        //بترجع بس بقرا منها مش عايز اعملها ست  ومش عايز يعملها مابنج
        //public decimal Total { get { return SubTotal + DeliveryMethod.Cost; } }
        //ممكن اكتبها كده بما انها سطر واحد
        [NotMapped]
        public decimal Total => SubTotal + (DeliveryMethod?.Cost??0);
        public string PaymentIntentId { get; set; } = string.Empty;
    }
}
 