using Abp.Zero.EntityFrameworkCore;
using RPGLIB.Authorization.Roles;
using RPGLIB.Authorization.Users;
using RPGLIB.MultiTenancy;
using Microsoft.EntityFrameworkCore;
using RPGLIB.Entities;

namespace RPGLIB.EntityFrameworkCore;

public class RPGLIBDbContext : AbpZeroDbContext<Tenant, Role, User, RPGLIBDbContext>
{
    /* Define a DbSet for each entity of the application */

    public DbSet<FichaDadosBasicos> Fichas { get; set; }

    public RPGLIBDbContext(DbContextOptions<RPGLIBDbContext> options)
        : base(options)
    {
    }
}
