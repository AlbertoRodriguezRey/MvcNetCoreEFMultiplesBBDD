using Microsoft.EntityFrameworkCore;
using MvcNetCoreEFMultiplesBBDD.Models;

namespace MvcNetCoreEFMultiplesBBDD.Data
{
    public class MySqlContext : DbContext
    {
        public MySqlContext(DbContextOptions<MySqlContext> options)
            : base(options) { }
        public DbSet<EmpleadoView> EmpleadosView { get; set; }
        public DbSet<Departamento> Departamentos { get; set; }
    }
}
