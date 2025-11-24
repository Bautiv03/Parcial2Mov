internal interface IPasswordHasher
{
    void Verify(string v1, string v2);
}