using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;
using MyApp.Data;
using MyApp.Models;

public class DatabaseTests
{
    private MyDbContext CreateMemoryDb()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<MyDbContext>()
            .UseSqlite(connection)
            .Options;

        var db = new MyDbContext(options);
        db.Database.EnsureCreated();

        return db;
    }

    [Fact]
    public async Task Insert_And_Read_User()
    {
        var db = CreateMemoryDb();

        var user = new User
        {
            Email = "test@example.com",
            PasswordHash = "abc123"
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();

        var found = await db.Users.FirstAsync();

        Assert.Equal("test@example.com", found.Email);
    }
}

