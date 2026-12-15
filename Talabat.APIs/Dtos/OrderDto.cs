using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Talabat.Core.Entities.Order_Aggregate;

namespace Talabat.APIs.Dtos
{
    public class OrderDto
    {
        [Required]
        public string BuyerEmail { get; set; } = null!;
        [Required]
        public string BasketId { get; set; } = string.Empty;
        [Required]
        public int DeliveryMethodId { get; set; }
        [Required]
        public OrderAddressDto ShippingAddress { get; set; } = null!;
    }
}
