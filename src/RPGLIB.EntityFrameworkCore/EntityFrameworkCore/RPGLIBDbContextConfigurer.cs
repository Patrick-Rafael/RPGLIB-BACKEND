using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace RPGLIB.EntityFrameworkCore;

public static class RPGLIBDbContextConfigurer
{
    public static void Configure(DbContextOptionsBuilder<RPGLIBDbContext> builder, string connectionString)
    {
        builder.UseSqlServer(connectionString);
    }

    public static void Configure(DbContextOptionsBuilder<RPGLIBDbContext> builder, DbConnection connection)
    {
        builder.UseSqlServer(connection);
    }
}
