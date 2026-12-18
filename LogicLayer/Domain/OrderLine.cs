using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Domain
{
    public class OrderLine
    {
        private readonly Product _product;
        private readonly int _quantity;
        private readonly decimal _unitPrice;

        public Product Product
        {
            get { return _product; }
        }
        public int Quantity
        {
            get { return _quantity; }
        }
        public decimal UnitPrice
        {
            get { return _unitPrice; }
        }
        public decimal LineTotal
        {
            get { return _unitPrice * _quantity; }
        }

        public OrderLine(Product product, int quantity)
        {
            if (product == null)
            {
                throw new ArgumentException("Product is verplicht");
            }
            if (quantity < 1)
            {
                throw new ArgumentException("Aantal moet minstens 1 zijn");
            }

            _product = product;
            _quantity = quantity;
            _unitPrice = product.Price;
        }


        public OrderLine(Product product, int quantity, decimal unitPrice)
        {
            _product = product;
            _quantity = quantity;
            _unitPrice = unitPrice;
        }
    }
}
