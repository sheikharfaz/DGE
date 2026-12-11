namespace DgeNews.DataAccess.Repositories;

public sealed class UserRecord
{
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
}

public interface IUserRepository
{
    UserRecord? FindByUsername(string username);
}
