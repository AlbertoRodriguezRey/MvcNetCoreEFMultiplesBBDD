using Microsoft.EntityFrameworkCore;
using MvcNetCoreEFMultiplesBBDD.Data;
using MvcNetCoreEFMultiplesBBDD.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

//--------------------SQL SERVER-----------------------
//builder.Services.AddTransient<IRepositoryEmpleados, RepositoryEmpleadosSQLServer>();
//string connectionString = builder.Configuration.GetConnectionString("SqlConnection");
//builder.Services.AddDbContext<SqlServerContext>(options => options.UseSqlServer(connectionString));

//-----------------ORACLE-------------
//builder.Services.AddTransient<IRepositoryEmpleados, RepositoryEmpleadosOracle>();
//string connectionString = builder.Configuration.GetConnectionString("OracleConnection");
//builder.Services.AddDbContext<OracleContext>(options => options.UseOracle(connectionString));

//--------------------------MYSQL-------------------------
builder.Services.AddTransient<IRepositoryEmpleados, RepositoryEmpleadosMySql>();
string connectionString =
    builder.Configuration.GetConnectionString("MySqlConnection");
builder.Services.AddDbContext<MySqlContext>
    (options => options.UseMySQL(connectionString));

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
