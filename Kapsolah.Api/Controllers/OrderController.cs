using AutoMapper;
using Kapsolah.Api.Dtos;
using Kapsolah.Api.Dtos.Order;
using Kapsolah.Api.Errors;
using Kapsolah.Core.IService;
using  Kapsolah.Core.Model.Order_Aggregate;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Kapsolah.Core.Model.Order_Aggregate;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Kapsolah.Api.Controllers
{
    [Authorize]
    public class OrderController : BaseApiController
    {
        #region Fildes
        private readonly IOrderService _orderService;
        private readonly IMapper _mapper;
        #endregion

        #region Ctor
        public OrderController(IOrderService orderService, IMapper mapper)
        {
            _orderService = orderService;
            _mapper = mapper;
        }
        #endregion

        #region Methods
        
        [ProducesResponseType(typeof(OrderToReturnDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [HttpPost]
        public async Task<ActionResult<OrderToReturnDto>> CreateOrder(OrderDto model)
        {
            var buyerEmail = User.FindFirstValue(ClaimTypes.Email);
            var address = _mapper.Map<AddressDto, Address>(model.ShippingAddress);
            var order = await _orderService.CreateOrderAsync(buyerEmail, model.BasketId, model.DeliveryMethod, address);

            if (order == null) return BadRequest(new ApiResponse(400));
            var result = _mapper.Map<Order, OrderToReturnDto>(order);

            return Ok(result);
        }
        
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<OrderToReturnDto>>> GetOrdersForUser()
        {
            var buyerEmail = User.FindFirstValue(ClaimTypes.Email);
            var orders = await _orderService.GetOrdersForUserAsync(buyerEmail);
            var result = _mapper.Map<IReadOnlyList<Order>, IReadOnlyList<OrderToReturnDto>>(orders);
            return Ok(result);

        }

        [ProducesResponseType(typeof(OrderToReturnDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [HttpGet("{orderId}")]
        public async Task<ActionResult<OrderToReturnDto>> GetOrderByIdForUser(int orderId)
        {
            var buyerEmail = User.FindFirstValue(ClaimTypes.Email);
            var order = await _orderService.GetOrderByIdForUserAsync(orderId, buyerEmail);
            var result = _mapper.Map<Order, OrderToReturnDto>(order);
            return Ok(order);
        }

        [HttpGet("deliveryMethods")]
        public async Task<ActionResult<IReadOnlyList<DeliveryMethod>>> GetDeliveryMethods() => 
            Ok(await _orderService.GetDeliveryMethodsAsync());
       
        #endregion
    }
}
