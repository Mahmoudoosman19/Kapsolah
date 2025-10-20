using AutoMapper;
using Kapsolah.Api.Dtos.Order;
using Kapsolah.Core.Model.Order_Aggregate;

namespace Kapsolah.Api.Dtos.Helpers
{
    public class OrderItemPictureUrlResolver : IValueResolver<OrderItem, OrderItemDto, string>
    {
        private readonly IConfiguration _configuration;
        public OrderItemPictureUrlResolver(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public string Resolve(OrderItem source, OrderItemDto destination, string destMember, ResolutionContext context)
        {
            if (!string.IsNullOrEmpty(source.Product.PictureUrl)) return $"{_configuration["ApiBaseUrl"]}/{source.Product.PictureUrl}";
            return string.Empty;
        }
    }
}
