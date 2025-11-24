
internal class AuthenticationService
{
    private IUserRepository object1;
    private IPasswordHasher object2;

    public AuthenticationService(IUserRepository object1, IPasswordHasher object2)
    {
        this.object1 = object1;
        this.object2 = object2;
    }

    internal async Task<object?> AuthenticateAsync(string v1, string v2)
    {
        throw new NotImplementedException();
    }
}