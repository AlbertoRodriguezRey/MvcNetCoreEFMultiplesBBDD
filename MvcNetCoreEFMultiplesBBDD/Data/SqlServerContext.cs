using Microsoft.EntityFrameworkCore;
using MvcNetCoreEFMultiplesBBDD.Models;

namespace MvcNetCoreEFMultiplesBBDD.Data
{
    public class SqlServerContext : DbContext
    {
        public SqlServerContext(DbContextOptions<SqlServerContext> options)
            : base(options) { }
        public DbSet<EmpleadoView> EmpleadosView { get; set; }
        public DbSet<Departamento> Departamentos { get; set; }
    }
}
