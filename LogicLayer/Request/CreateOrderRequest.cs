using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Request
{
    public class CreateOrderRequest
    {
        public int BuyerId { get; }
        public List<OrderItemRequest> Items { get; }

        public CreateOrderRequest(int buyerId, List<OrderItemRequest> items)
        {
            BuyerId = buyerId;
            Items = items;
        }
    }
}
