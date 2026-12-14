using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core;
using Talabat.Core.Entities;
using Talabat.Core.Entities.Order_Aggregate;
using Talabat.Core.Reposotories.Centext;
using Talabat.Core.Services.Contract;
namespace Talabats.Application.OrderService
{
    public class OrderService : IOrderService
    {
        private readonly IBasketRepository _basketRepo;
        private readonly IGenericReposotory<Product> _productRepo;
        private readonly IGenericReposotory<DeliveryMethod> _deliveryMethod;
        private readonly IGenericReposotory<Order> _orderRepo;
        private readonly IUnitOfWork _unitOfWork;

        public OrderService(
            IBasketRepository basketRepo,
            IGenericReposotory<Product> productRepo,
            IGenericReposotory<DeliveryMethod> deliveryMethod,
            IGenericReposotory<Order> orderRepo,
            IUnitOfWork unitOfWork
            )
        {
            _basketRepo = basketRepo;
            _productRepo = productRepo;
            _deliveryMethod = deliveryMethod;
            _orderRepo= orderRepo;
            _unitOfWork = unitOfWork;
        }
        public async Task<Order?> CreateOrderAsync(string buyerEmail, string basketId, int deliveryMethodId, Talabat.Core.Entities.Order_Aggregate.Address shippingAddress)
        {
            var basket = await _basketRepo.GetBasketAsnc(basketId);
            var orderItems = new List<OrderItem>();
       
            if (basket?.Items?.Count > 0)
            {
                foreach (var item in basket.Items)
                {
                    //var product = await _unitOfWork.ProductRepo.getAsync(item.Id);
                    var product = await _unitOfWork.Repository<Product>().getAsync(item.Id);
                    var productItemOrdered = new ProductItemOrdered(item.Id, product.Name, product.PictureUrl);
                    var orderItem = new OrderItem(productItemOrdered, item.Price, item.Quantity);
                    orderItems.Add(orderItem);
                }
            }

            // 3. Calculate SubTotal
            var subTotal = orderItems.Sum(item => item.Price * item.Quantity);

            // 4. get Delivery Method
            var deliveryMetod =await _unitOfWork.Repository<DeliveryMethod>().getAsync(deliveryMethodId);
            //var deliveryMetod =await _storeContext.DeliveryMethods.FindAsync(deliveryMethodId);

            // 5. Create Order

            var order = new Order(buyerEmail, shippingAddress, deliveryMetod, orderItems, subTotal);
            //طريقه تانيه اعمل بيها الاوبجيكت 
            //var order = new Order(
            //    buyerEmail: buyerEmail, shippingAddress: shippingAddress, items: orderItems,
            //    subTotal: subTotal, deliveryMethod: deliveryMetod
            //);

            // 6. Add Order To Database [TODO]
            await _unitOfWork.Repository<Order>().AddAsync(order);
            //حطيت هنا اويت عشان استخرج ال إنت من ال تاسك
            var result =await _unitOfWork.CompeleteAsync();
            //طالما فيه احتمال انه يرجع نل يبقي لازم اخلي ال ميثود ممكن ترجع نل كمان
            if (result <= 0) return null;
            return order;

        }

        public Task<IReadOnlyList<DeliveryMethod>> GetDeliveryMethodsAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Order> GetOrderByIdAsync(string buyerEmaail, int id)
        {
            throw new NotImplementedException();
        }

        public Task<IReadOnlyList<Order>> GetOrdersForUserAsync(string buyerEmail)
        {
            throw new NotImplementedException();
        }
    }
}
