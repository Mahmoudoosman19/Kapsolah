
using Kapsolah.Core.Model.Order_Aggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using x =  Kapsolah.Core.Model.Order_Aggregate.Order;

namespace Kapsolah.Repository.Data.Configurations.Order
{
    public class OrderConfigurations : IEntityTypeConfiguration<x>
    {
        public void Configure(EntityTypeBuilder<x> builder)
        {
            builder.OwnsOne(o => o.ShippingAddress, x => x.WithOwner());  // one to one relation

            builder.Property(o => o.Status)
                .HasConversion(
                OStatus => OStatus.ToString(),
                OStatus => (OrderStatus)Enum.Parse(typeof(OrderStatus), OStatus)
                );
            //builder.Property(o => o.OrderTrackingStatus)
            //    .HasConversion(
            //    OStatus => OStatus.ToString(),
            //    OStatus => (OrderTracking)Enum.Parse(typeof(OrderTracking), OStatus)
            //    );

            builder.Property(o => o.Subtotal)
                .HasColumnType("decimal(18,2)");

            builder.HasOne(o => o.DeliveryMethod)
                .WithMany()
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
