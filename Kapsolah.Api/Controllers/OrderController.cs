using AutoMapper;
using Kapsolah.Api.Dtos;
using Kapsolah.Api.Errors;
using Kapsolah.Core.IService;
using Kapsolah.Core.Model.Order_Aggregate;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Kapsolah.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly IMapper _mapper;

        public OrderController(IOrderService orderService,IMapper mapper)
        {
            _orderService = orderService;
            _mapper = mapper;
        }

        [HttpPost]
        public async Task<ActionResult<Order>> CreateOrder(OrderDto model)
        {
            var address = _mapper.Map<AddressDto,Address>(model.ShippingAddress);
            var order = await _orderService.CreateOrderAsync(model.BuyerEmail, model.BasketId, model.DeliveryMethod,address);

            if (order == null) return BadRequest(new ApiResponse(400));

            return Ok(order);
        }
    }
}
