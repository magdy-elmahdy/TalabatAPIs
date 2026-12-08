using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities.Order_Aggregate;

namespace Talabat.Repository._Data.Cofig.Order_Config
{
    internal class OrderConfigurations : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            //بعمل mapping لل كومبوزيت اتربيوت كده 
            builder.OwnsOne(o => o.ShippingAddress , ShippingAddress => ShippingAddress.WithOwner());
            builder.Property(o => o.Status)
                .HasConversion(
                //كده بخزنه الداتا بيز علي هيئه استرنج
                    (item) => item.ToString(),
                    //كده عشان ارجع علي هيئه OrderStatus
                    (item) =>(OrderStatus) Enum.Parse(typeof(OrderStatus), item)
                );
            builder.HasOne(o => o.DeliveryMethod)
                .WithMany(item=>item.Orders)
                .HasForeignKey(o => o.DeliveryMethodId)
                .OnDelete(DeleteBehavior.SetNull);
            builder.Property(o => o.SubTotal)
                .HasColumnType("decimal(12,2)");
            builder.HasMany(o => o.Items)
                .WithOne()
                .HasForeignKey(oi => oi.OrderId);
                
            //مستني  OrderId في جدول المني
        }
    }
}
