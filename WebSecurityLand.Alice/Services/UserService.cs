using WebSecurityLand.Alice.Models.Users;

namespace WebSecurityLand.Alice.Services;

public class UserService : IUserService
{
    Dictionary<string,User> _users = new();

    public async Task<User?> GetUserAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<User?> GetUserAsync(string name, string password)
    {
        if (_users.TryGetValue(name, out var user))
            return user;

        var newUser = new User(Guid.NewGuid(), name, "sample@example.com");
        _users.Add(name, newUser);

        return newUser;
    }
}

public interface IUserService
{
    public Task<User?> GetUserAsync(Guid id);
    public Task<User?> GetUserAsync(string name, string password);
}