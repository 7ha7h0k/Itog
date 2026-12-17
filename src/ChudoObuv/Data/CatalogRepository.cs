using System.Data;
using ChudoObuv.Models;
using ChudoObuv.Services;
using Microsoft.Data.SqlClient;

namespace ChudoObuv.Data;

public static class CatalogRepository
{
    private const string CatalogSql =
        @"SELECT p.product_id, p.product_name, p.description, p.composition, p.price, p.image_file_name,
                 c.category_name, sc.subcategory_name, m.manufacturer_name,
                 ISNULL((SELECT SUM(si.quantity) FROM stock_items si WHERE si.product_id = p.product_id), 0) AS total_quantity
          FROM products p
          JOIN categories c ON c.category_id = p.category_id
          JOIN subcategories sc ON sc.subcategory_id = p.subcategory_id
          JOIN manufacturers m ON m.manufacturer_id = p.manufacturer_id
          ORDER BY p.product_name";

    private const string OrderedProductsSql =
        @"SELECT DISTINCT si.product_id
          FROM order_items oi
          JOIN orders o ON o.order_id = oi.order_id
          JOIN stock_items si ON si.stock_item_id = oi.stock_item_id
          WHERE o.order_date >= @periodStart AND o.order_date < @periodEnd";

    public static List<CatalogItem> GetCatalog()
    {
        using SqlConnection connection = Database.OpenConnection();
        HashSet<int> orderedProductIds = GetProductsOrderedInPreviousMonth(connection);

        List<CatalogItem> items = new List<CatalogItem>();
        using SqlCommand command = new SqlCommand(CatalogSql, connection);
        using SqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            int productId = (int)reader["product_id"];
            decimal basePrice = (decimal)reader["price"];
            items.Add(new CatalogItem
            {
                ProductId = productId,
                ProductName = (string)reader["product_name"],
                Description = (string)reader["description"],
                Composition = (string)reader["composition"],
                CategoryName = (string)reader["category_name"],
                SubcategoryName = (string)reader["subcategory_name"],
                ManufacturerName = (string)reader["manufacturer_name"],
                ImageFileName = reader["image_file_name"] as string,
                BasePrice = basePrice,
                FinalPrice = DiscountCalculator.CalculatePrice(basePrice, orderedProductIds.Contains(productId)),
                TotalQuantity = (int)reader["total_quantity"]
            });
        }

        return items;
    }

    public static List<string> GetCategoryNames()
    {
        List<string> names = new List<string>();
        using SqlConnection connection = Database.OpenConnection();
        using SqlCommand command = new SqlCommand(
            "SELECT category_name FROM categories ORDER BY category_name",
            connection);

        using SqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            names.Add((string)reader["category_name"]);
        }

        return names;
    }

    public static List<SizeStock> GetSizes(int productId)
    {
        List<SizeStock> sizes = new List<SizeStock>();
        using SqlConnection connection = Database.OpenConnection();
        using SqlCommand command = new SqlCommand(
            @"SELECT si.stock_item_id, s.size_value, si.quantity
              FROM stock_items si
              JOIN sizes s ON s.size_id = si.size_id
              WHERE si.product_id = @productId
              ORDER BY s.size_value",
            connection);
        command.Parameters.AddWithValue("@productId", productId);

        using SqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            sizes.Add(new SizeStock
            {
                StockItemId = (int)reader["stock_item_id"],
                SizeValue = (decimal)reader["size_value"],
                Quantity = (int)reader["quantity"]
            });
        }

        return sizes;
    }

    private static HashSet<int> GetProductsOrderedInPreviousMonth(SqlConnection connection)
    {
        DateTime referenceDate = AppSettings.Current.GetDiscountReferenceDate();
        (DateTime start, DateTime end) = DiscountCalculator.GetPreviousMonthRange(referenceDate);

        HashSet<int> productIds = new HashSet<int>();
        using SqlCommand command = new SqlCommand(OrderedProductsSql, connection);
        command.Parameters.Add("@periodStart", SqlDbType.Date).Value = start;
        command.Parameters.Add("@periodEnd", SqlDbType.Date).Value = end;

        using SqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            productIds.Add((int)reader["product_id"]);
        }

        return productIds;
    }
}
