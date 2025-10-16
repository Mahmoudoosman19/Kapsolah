using Kapsolah.Core.IRepository;
using Kapsolah.Core.IService;
using Kapsolah.Core.Model.Medication;
using Kapsolah.Core.Model.Order_Aggregate;
using Kapsolah.Repository.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kapsolah.Services
{
    public class OrderService : IOrderService
    {

        #region Fildes
        private readonly IBasketRepository _basketRepo;
        private readonly IUnitOfWork _unitOfWork;

        #endregion

        #region CTOR
        public OrderService(IBasketRepository basketRepo,
            IUnitOfWork unitOfWork)
        //IGenericRepository<Medication> medRepo,
        ////IGenericRepository<DeliveryMethod> _deliveryRepo,
        //IGenericRepository<Order> orderRepo)
        {
            _basketRepo = basketRepo;
            _unitOfWork = unitOfWork;

           
        }
        #endregion

        public async Task<Order?> CreateOrderAsync(string buyerEmail, string basketId, int deliveryMethodId, Address addressShiping)
        {
            var basket = await _basketRepo.GetBasketAsync(basketId);       
            var orderItems = new List<OrderItem>();
            
            #region Create Order Items
              if (basket?.BasketItems?.Count() > 0)
            {
                foreach (var item in basket.BasketItems)
                {
                    var med = await _unitOfWork.Repository<Medication>().GetAsync(item.Id);
                    var productItemOredered = new ProductItemOrdered(med.Id, med.Name, med.PictureUrl);
                    var orderItem = new OrderItem(productItemOredered, med.Price, item.Quantity);
                    orderItems.Add(orderItem);
                }
            }
            #endregion

            var subtotal = orderItems.Sum(orderItem => orderItem.Price * orderItem.Quantity);

            var deliveryMethod = await _unitOfWork.Repository<DeliveryMethod>().GetAsync(deliveryMethodId);

            var order = new Order(buyerEmail, addressShiping, deliveryMethod, orderItems, subtotal);
            await _unitOfWork.Repository<Order>().AddAsync(order);

            var result = await _unitOfWork.CompleteAsync();
            if (result <= 0) return null;

            return order;
        }

        public Task<Order?> GetOrderByIdForUserAsync(int orderId, string buyerEmail)
        {
            throw new NotImplementedException();
        }

        public Task<IReadOnlyList<Order>> GetOrdersForUserAsync(string buyerEmail)
        {
            throw new NotImplementedException();
        }
    }
}
