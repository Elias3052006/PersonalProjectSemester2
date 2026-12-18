namespace LogicLayer.Domain
{
    public class Order
    {
        private readonly List<OrderLine> _lines = new List<OrderLine>();
        private readonly User _buyer;
        private readonly DateTime _createdAt;
        private readonly int _orderId;

        public int OrderId
        {
            get { return _orderId; }
        }

        public User Buyer
        {
            get { return _buyer; }
        }

        public DateTime CreatedAt
        {
            get { return _createdAt; }
        }

        public IReadOnlyList<OrderLine> Lines
        {
            get { return _lines; }
        }

        public decimal TotalPrice
        {
            get
            {
                decimal total = 0;

                foreach (OrderLine line in _lines)
                {
                    total = total + line.LineTotal;
                }

                return total;
            }
        }


        public Order(User buyer)
        {
            if (buyer == null)
            {
                throw new ArgumentException("Koper is verplicht");
            }

            _buyer = buyer;
            _createdAt = DateTime.UtcNow;
        }


        public Order(int orderId, User buyer, DateTime createdAt, List<OrderLine> lines)
        {
            _orderId = orderId;
            _buyer = buyer;
            _createdAt = createdAt;
            _lines.AddRange(lines);
        }

        public void AddLine(Product product, int quantity)
        {
            if (product == null)
            {
                throw new ArgumentException("Product is verplicht");
            }
            if (quantity < 1)
            {
                throw new ArgumentException("Aantal moet minstens 1 zijn");
            }
            if (!product.IsActive)
            {
                throw new ArgumentException("Dit product is niet beschikbaar");
            }
            if (quantity > product.Stock)
            {
                throw new ArgumentException("Er is onvoldoende voorraad van " + product.Title);
            }
            if (product.SellerId == _buyer.Id)
            {
                throw new ArgumentException("Je kunt je eigen product niet kopen");
            }

            foreach (OrderLine line in _lines)
            {
                if (line.Product.ProductId == product.ProductId)
                {
                    throw new ArgumentException("Dit product zit al in de bestelling");
                }

                if (line.Product.SellerId != product.SellerId)
                {
                    throw new ArgumentException("Alle producten in een bestelling moeten van dezelfde verkoper zijn");
                }
            }

            OrderLine newLine = new OrderLine(product, quantity);
            _lines.Add(newLine);
        }
    }
}