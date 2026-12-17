using ChudoObuv.Models;
using Microsoft.Data.SqlClient;

namespace ChudoObuv.Data;

public static class UserRepository
{
    private const string SelectUserSql =
        @"SELECT u.user_id, u.last_name, u.first_name, u.middle_name, u.login, r.role_name
          FROM users u
          JOIN roles r ON r.role_id = u.role_id";

    public static UserAccount FindByLogin(string login)
    {
        using SqlConnection connection = Database.OpenConnection();
        using SqlCommand command = new SqlCommand(SelectUserSql + " WHERE u.login = @login", connection);
        command.Parameters.AddWithValue("@login", login);

        using SqlDataReader reader = command.ExecuteReader();
        return reader.Read() ? ReadUser(reader) : null;
    }

    public static List<UserAccount> GetAll()
    {
        List<UserAccount> users = new List<UserAccount>();
        using SqlConnection connection = Database.OpenConnection();
        using SqlCommand command = new SqlCommand(
            SelectUserSql + " ORDER BY u.last_name, u.first_name, u.middle_name",
            connection);

        using SqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            users.Add(ReadUser(reader));
        }

        return users;
    }

    private static UserAccount ReadUser(SqlDataReader reader)
    {
        return new UserAccount
        {
            UserId = (int)reader["user_id"],
            LastName = (string)reader["last_name"],
            FirstName = (string)reader["first_name"],
            MiddleName = reader["middle_name"] as string ?? string.Empty,
            Login = (string)reader["login"],
            Role = ParseRole((string)reader["role_name"])
        };
    }

    private static UserRole ParseRole(string roleName)
    {
        switch (roleName)
        {
            case "Администратор":
                return UserRole.Administrator;
            case "Менеджер":
                return UserRole.Manager;
            default:
                return UserRole.AuthorizedUser;
        }
    }
}
