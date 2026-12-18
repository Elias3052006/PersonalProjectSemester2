using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LogicLayer.Domain;
using LogicLayer.Interfaces;

namespace LogicLayer.Service
{
    public class CartService
    {
        private readonly IProductRepository _productRepository;

        public CartService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public void AddItem(List<CartItem> cart, int productId, int quantity)
        {
            if (quantity < 1)
            {
                throw new ArgumentException("Aantal moet minstens 1 zijn");
            }

            Product product = _productRepository.GetById(productId);

            if (!product.IsActive)
            {
                throw new ArgumentException("Dit product is niet beschikbaar");
            }

            int index = FindIndex(cart, productId);
            int totalQuantity = quantity;

            if (index != -1)
            {
                totalQuantity = cart[index].Quantity + quantity;
            }

            if (totalQuantity > product.Stock)
            {
                throw new ArgumentException("Er is onvoldoende voorraad van " + product.Title);
            }

            if (index != -1)
            {
                cart[index].Quantity = totalQuantity;
            }
            else
            {
                CartItem newItem = new CartItem();
                newItem.ProductId = productId;
                newItem.Quantity = quantity;
                cart.Add(newItem);
            }
        }

        public void RemoveItem(List<CartItem> cart, int productId)
        {
            int index = FindIndex(cart, productId);

            if (index != -1)
            {
                cart.RemoveAt(index);
            }
        }
        public List<OrderLine> GetLines(List<CartItem> cart)
        {
            List<OrderLine> lines = new List<OrderLine>();

            foreach (CartItem item in cart)
            {
                try
                {
                    Product product = _productRepository.GetById(item.ProductId);
                    lines.Add(new OrderLine(product, item.Quantity));
                }
                catch (KeyNotFoundException)
                {
                    // Het product bestaat niet meer, dus het komt niet in de regels
                }
            }

            return lines;
        }

        private int FindIndex(List<CartItem> cart, int productId)
        {
            for (int i = 0; i < cart.Count; i++)
            {
                if (cart[i].ProductId == productId)
                {
                    return i;
                }
            }

            return -1;
        }
        public decimal GetCartTotal(List<OrderLine> lines)
        {
            decimal total = 0;

            foreach (OrderLine line in lines)
            {
                total = total + line.LineTotal;
            }

            return total;
        }
    }

}
