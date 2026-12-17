using Microsoft.Data.SqlClient;

namespace ChudoObuv.Data;

public static class Database
{
    private static string _connectionString;

    public static void Initialize(string connectionString)
    {
        _connectionString = connectionString;
    }

    public static SqlConnection OpenConnection()
    {
        SqlConnection connection = new SqlConnection(_connectionString);
        connection.Open();
        return connection;
    }
}
