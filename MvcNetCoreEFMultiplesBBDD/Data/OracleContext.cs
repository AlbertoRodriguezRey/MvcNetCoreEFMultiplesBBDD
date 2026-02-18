using Microsoft.EntityFrameworkCore;
using MvcNetCoreEFMultiplesBBDD.Models;

namespace MvcNetCoreEFMultiplesBBDD.Data
{
    public class OracleContext : DbContext
    {
        public OracleContext(DbContextOptions<OracleContext> options)
            : base(options) { }
        public DbSet<EmpleadoView> EmpleadosView { get; set; }
        public DbSet<Departamento> Departamentos { get; set; }
    }
}
