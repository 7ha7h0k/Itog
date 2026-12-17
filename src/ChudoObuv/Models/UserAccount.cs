namespace ChudoObuv.Models;

public class UserAccount
{
    public int UserId { get; set; }

    public string LastName { get; set; }

    public string FirstName { get; set; }

    public string MiddleName { get; set; }

    public string Login { get; set; }

    public UserRole Role { get; set; }

    public string FullName
    {
        get { return $"{LastName} {FirstName} {MiddleName}".Trim(); }
    }

    public bool IsGuest
    {
        get { return Role == UserRole.Guest; }
    }

    public bool IsStaff
    {
        get { return Role == UserRole.Manager || Role == UserRole.Administrator; }
    }

    public bool IsAdministrator
    {
        get { return Role == UserRole.Administrator; }
    }

    public static UserAccount CreateGuest()
    {
        return new UserAccount { LastName = "Гость", FirstName = string.Empty, MiddleName = string.Empty, Role = UserRole.Guest };
    }
}
