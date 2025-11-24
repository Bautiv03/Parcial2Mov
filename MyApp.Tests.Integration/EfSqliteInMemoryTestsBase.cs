using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

public class EfSqliteInMemoryTestsBase
{
    private DbContextOptions<MyDbContext> CreateOptions(SqliteConnection connection)
    {
        return new DbContextOptionsBuilder<MyDbContext>()
            .UseSqlite(connection)
            .Options;
    }
}