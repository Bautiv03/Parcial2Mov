using MyApp.Repositories;
using MyApp.Models;

namespace MyApp.Services;

public class AuthenticationService
{
    private readonly IUserRepository _repo;
    private readonly IPasswordHasher _hasher;

    public AuthenticationService(IUserRepository repo, IPasswordHasher hasher)
    {
        _repo = repo;
        _hasher = hasher;
    }

    public async Task<User?> AuthenticateAsync(string email, string password)
    {
        var user = await _repo.GetByEmailAsync(email);

        if (user == null)
            return null;

        if (!_hasher.Verify(password, user.PasswordHash))
            return null;

        return user;
    }
}
