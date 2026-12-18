using DataLayer.DataContext;
using LogicLayer.Domain;
using LogicLayer.Interfaces;
using MySqlConnector;
using System;

namespace DataLayer.Repository
{
    public class OrderRepository : IOrderRepository
    {
        private readonly DatabaseContext _context;

        public OrderRepository(DatabaseContext context)
        {
            _context = context;
        }

        public void Add(Order order)
        {
            ArgumentNullException.ThrowIfNull(order);

            using var connection = _context.CreateConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                const string insertOrder = @"
                    INSERT INTO orders (BuyerId, CreatedAt)
                    VALUES (@BuyerId, @CreatedAt);";

                long orderId;
                using (var orderCommand = new MySqlCommand(insertOrder, connection, transaction))
                {
                    orderCommand.Parameters.AddWithValue("@BuyerId", order.Buyer.Id);
                    orderCommand.Parameters.AddWithValue("@CreatedAt", order.CreatedAt);
                    orderCommand.ExecuteNonQuery();
                    orderId = orderCommand.LastInsertedId;
                }

                const string insertLine = @"
                    INSERT INTO order_line (OrderId, ProductId, Quantity, UnitPrice)
                    VALUES (@OrderId, @ProductId, @Quantity, @UnitPrice);";


                const string updateStock = @"
                    UPDATE product
                    SET Stock = Stock - @Quantity
                    WHERE ProductId = @ProductId AND Stock >= @Quantity;";

                foreach (OrderLine line in order.Lines)
                {
                    using (var lineCommand = new MySqlCommand(insertLine, connection, transaction))
                    {
                        lineCommand.Parameters.AddWithValue("@OrderId", orderId);
                        lineCommand.Parameters.AddWithValue("@ProductId", line.Product.ProductId);
                        lineCommand.Parameters.AddWithValue("@Quantity", line.Quantity);
                        lineCommand.Parameters.AddWithValue("@UnitPrice", line.UnitPrice);
                        lineCommand.ExecuteNonQuery();
                    }

                    using (var stockCommand = new MySqlCommand(updateStock, connection, transaction))
                    {
                        stockCommand.Parameters.AddWithValue("@Quantity", line.Quantity);
                        stockCommand.Parameters.AddWithValue("@ProductId", line.Product.ProductId);
                        int changedRows = stockCommand.ExecuteNonQuery();

                        if (changedRows == 0)
                        {
                            throw new ArgumentException("Er is onvoldoende voorraad van " + line.Product.Title);
                        }
                    }
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}
