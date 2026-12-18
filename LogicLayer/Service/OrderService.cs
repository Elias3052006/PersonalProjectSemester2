using LogicLayer.Interfaces;
using LogicLayer.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LogicLayer.Domain;

namespace LogicLayer.Service
{
    public class OrderService
    {
        private readonly IProductRepository _productRepository;
        private readonly IUserRepository _userRepository;
        private readonly IOrderRepository _orderRepository;
        public OrderService(IProductRepository productRepository, IUserRepository userRepository, IOrderRepository orderRepository)
        {
            _productRepository = productRepository;
            _userRepository = userRepository;
            _orderRepository = orderRepository;
        }

        public void CreateOrder(CreateOrderRequest request)
        {
            if (request.Items.Count == 0)
            {
                throw new ArgumentException("Een bestelling heeft minstens een product nodig");
            }

            User buyer = _userRepository.GetById(request.BuyerId);
            Order order = new Order(buyer);

            foreach (OrderItemRequest item in request.Items)
            {
                Product product = _productRepository.GetById(item.ProductId);

                order.AddLine(product, item.Quantity);
                product.DecreaseStock(item.Quantity);
            }

            _orderRepository.Add(order);
        }

    }
}
