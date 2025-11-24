using Microsoft.EntityFrameworkCore;

internal class MyDbContext
{
    private DbContextOptions options;

    public MyDbContext(DbContextOptions options)
    {
        this.options = options;
    }

    public object Database { get; internal set; }
    public object Users { get; internal set; }

    internal async Task SaveChangesAsync()
    {
        throw new NotImplementedException();
    }
}