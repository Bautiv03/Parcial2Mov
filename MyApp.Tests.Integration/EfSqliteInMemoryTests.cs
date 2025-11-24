using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class EfSqliteInMemoryTests
{
    private DbContextOptions<DbContext> CreateOptions(SqliteConnection connection)
    {
        return new DbContextOptionsBuilder<DbContext>()
            .UseSqlite(connection)
            .Options;
    }

    [Fact]
    public async Task CanInsertAndRetrieveUser()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();

        var options = CreateOptions(connection);

        // INSERTAR
        using (var context = new DbContext(options))
        {
            context.Database.EnsureCreated();
            context.Users.Add(new User { Email = "test@abc.com" });
            await context.SaveChangesAsync();
        }

        // LEER
        using (var context = new DbContext(options))
        {
            var user = await context.Users.FirstOrDefaultAsync(u => u.Email == "test@abc.com");

            Assert.NotNull(user);
            Assert.Equal("test@abc.com", user!.Email);
        }

        connection.Close();
    }
}

