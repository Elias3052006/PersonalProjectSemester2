using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Request
{
    public class OrderItemRequest
    {
        public int ProductId { get; }
        public int Quantity { get; }

        public OrderItemRequest(int productId, int quantity)
        {
            ProductId = productId;
            Quantity = quantity;
        }
    }
}
