using System.Data;
using ChudoObuv.Models;
using Microsoft.Data.SqlClient;

namespace ChudoObuv.Data;

public static class OrderRepository
{
    public static List<OrderSummary> GetOrders()
    {
        List<OrderSummary> orders = new List<OrderSummary>();
        using SqlConnection connection = Database.OpenConnection();
        using SqlCommand command = new SqlCommand(
            @"SELECT o.order_id, o.order_date, u.user_id, u.last_name, u.first_name, u.middle_name,
                     ISNULL(SUM(oi.quantity * oi.unit_price), 0) AS total_amount,
                     ISNULL(SUM(oi.quantity), 0) AS total_pairs
              FROM orders o
              JOIN users u ON u.user_id = o.user_id
              LEFT JOIN order_items oi ON oi.order_id = o.order_id
              GROUP BY o.order_id, o.order_date, u.user_id, u.last_name, u.first_name, u.middle_name
              ORDER BY o.order_date DESC, o.order_id DESC",
            connection);

        using SqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            string fullName = $"{reader["last_name"]} {reader["first_name"]} {reader["middle_name"]}".Trim();
            orders.Add(new OrderSummary
            {
                OrderId = (int)reader["order_id"],
                OrderDate = (DateTime)reader["order_date"],
                ClientId = (int)reader["user_id"],
                ClientFullName = fullName,
                TotalAmount = (decimal)reader["total_amount"],
                TotalPairs = (int)reader["total_pairs"]
            });
        }

        return orders;
    }

    public static List<OrderLine> GetOrderLines(int orderId)
    {
        List<OrderLine> lines = new List<OrderLine>();
        using SqlConnection connection = Database.OpenConnection();
        using SqlCommand command = new SqlCommand(
            @"SELECT oi.order_item_id, oi.stock_item_id, oi.quantity, oi.unit_price,
                     p.product_name, m.manufacturer_name, s.size_value
              FROM order_items oi
              JOIN stock_items si ON si.stock_item_id = oi.stock_item_id
              JOIN products p ON p.product_id = si.product_id
              JOIN manufacturers m ON m.manufacturer_id = p.manufacturer_id
              JOIN sizes s ON s.size_id = si.size_id
              WHERE oi.order_id = @orderId
              ORDER BY oi.order_item_id",
            connection);
        command.Parameters.AddWithValue("@orderId", orderId);

        using SqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            lines.Add(new OrderLine
            {
                OrderItemId = (int)reader["order_item_id"],
                StockItemId = (int)reader["stock_item_id"],
                ProductName = (string)reader["product_name"],
                ManufacturerName = (string)reader["manufacturer_name"],
                SizeValue = (decimal)reader["size_value"],
                Quantity = (int)reader["quantity"],
                UnitPrice = (decimal)reader["unit_price"]
            });
        }

        return lines;
    }

    /// <summary>Создает заказ и списывает товар со склада в одной транзакции.</summary>
    public static int CreateOrder(int clientUserId, DateTime orderDate, IEnumerable<CartItem> cartItems)
    {
        using SqlConnection connection = Database.OpenConnection();
        using SqlTransaction transaction = connection.BeginTransaction();
        try
        {
            int orderId;
            using (SqlCommand insertOrder = new SqlCommand(
                "INSERT INTO orders (order_date, user_id) OUTPUT INSERTED.order_id VALUES (@orderDate, @userId)",
                connection,
                transaction))
            {
                insertOrder.Parameters.Add("@orderDate", SqlDbType.Date).Value = orderDate;
                insertOrder.Parameters.AddWithValue("@userId", clientUserId);
                orderId = (int)insertOrder.ExecuteScalar();
            }

            foreach (CartItem item in cartItems)
            {
                ReserveStock(connection, transaction, item);
                InsertOrderItem(connection, transaction, orderId, item);
            }

            transaction.Commit();
            return orderId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public static void UpdateOrderDate(int orderId, DateTime orderDate)
    {
        using SqlConnection connection = Database.OpenConnection();
        using SqlCommand command = new SqlCommand(
            "UPDATE orders SET order_date = @orderDate WHERE order_id = @orderId",
            connection);
        command.Parameters.Add("@orderDate", SqlDbType.Date).Value = orderDate;
        command.Parameters.AddWithValue("@orderId", orderId);
        command.ExecuteNonQuery();
    }

    /// <summary>Удаляет позицию заказа и возвращает товар на склад.</summary>
    public static void DeleteOrderItem(int orderItemId)
    {
        ExecuteInTransaction(
            @"UPDATE si SET si.quantity = si.quantity + oi.quantity
              FROM stock_items si
              JOIN order_items oi ON oi.stock_item_id = si.stock_item_id
              WHERE oi.order_item_id = @id;
              DELETE FROM order_items WHERE order_item_id = @id;",
            orderItemId);
    }

    /// <summary>Удаляет заказ целиком и возвращает товары на склад.</summary>
    public static void DeleteOrder(int orderId)
    {
        ExecuteInTransaction(
            @"UPDATE si SET si.quantity = si.quantity + oi.quantity
              FROM stock_items si
              JOIN order_items oi ON oi.stock_item_id = si.stock_item_id
              WHERE oi.order_id = @id;
              DELETE FROM orders WHERE order_id = @id;",
            orderId);
    }

    private static void ReserveStock(SqlConnection connection, SqlTransaction transaction, CartItem item)
    {
        using SqlCommand command = new SqlCommand(
            @"UPDATE stock_items SET quantity = quantity - @quantity
              WHERE stock_item_id = @stockItemId AND quantity >= @quantity",
            connection,
            transaction);
        command.Parameters.AddWithValue("@quantity", item.Quantity);
        command.Parameters.AddWithValue("@stockItemId", item.StockItemId);

        if (command.ExecuteNonQuery() == 0)
        {
            throw new InsufficientStockException(item.ProductTitle, item.SizeText);
        }
    }

    private static void InsertOrderItem(SqlConnection connection, SqlTransaction transaction, int orderId, CartItem item)
    {
        using SqlCommand command = new SqlCommand(
            @"INSERT INTO order_items (order_id, stock_item_id, quantity, unit_price)
              VALUES (@orderId, @stockItemId, @quantity, @unitPrice)",
            connection,
            transaction);
        command.Parameters.AddWithValue("@orderId", orderId);
        command.Parameters.AddWithValue("@stockItemId", item.StockItemId);
        command.Parameters.AddWithValue("@quantity", item.Quantity);
        SqlParameter unitPrice = command.Parameters.Add("@unitPrice", SqlDbType.Decimal);
        unitPrice.Precision = 10;
        unitPrice.Scale = 2;
        unitPrice.Value = item.UnitPrice;
        command.ExecuteNonQuery();
    }

    private static void ExecuteInTransaction(string sql, int id)
    {
        using SqlConnection connection = Database.OpenConnection();
        using SqlTransaction transaction = connection.BeginTransaction();
        try
        {
            using SqlCommand command = new SqlCommand(sql, connection, transaction);
            command.Parameters.AddWithValue("@id", id);
            command.ExecuteNonQuery();
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
}
