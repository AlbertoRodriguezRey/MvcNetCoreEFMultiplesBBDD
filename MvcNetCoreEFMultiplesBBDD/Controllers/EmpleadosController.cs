using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MvcNetCoreEFMultiplesBBDD.Models;
using MvcNetCoreEFMultiplesBBDD.Repositories;

namespace MvcNetCoreEFMultiplesBBDD.Controllers
{
    public class EmpleadosController : Controller
    {
        private IRepositoryEmpleados repo;
        private readonly ILogger<EmpleadosController> logger;

        public EmpleadosController(IRepositoryEmpleados repo, ILogger<EmpleadosController> logger)
        {
            this.repo = repo;
            this.logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            List<EmpleadoView> empleados = await
                this.repo.GetEmpleadosVistaAsync();
            return View(empleados);
        }

        public async Task<IActionResult> Details(int id)
        {
            EmpleadoView empleado = await
                this.repo.GetDetallesEmpleadoAsync(id);
            return View(empleado);
        }

        public async Task<IActionResult> Create()
        {
            var departamentos = await this.repo.GetDepartamentosAsync();
            ViewBag.Departamentos = new SelectList(departamentos, "Nombre", "Nombre");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmpleadoCreateModel empleado)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    logger.LogWarning("ModelState inválido: {Errors}", 
                        string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
                    
                    var departamentos = await this.repo.GetDepartamentosAsync();
                    ViewBag.Departamentos = new SelectList(departamentos, "Nombre", "Nombre");
                    return View(empleado);
                }

                logger.LogInformation("Insertando empleado: {Apellido}, {Oficio}, {Salario}, {Departamento}", 
                    empleado.Apellido, empleado.Oficio, empleado.Salario, empleado.Departamento);

                int idEmpleado = await this.repo.InsertEmpleadoAsync(
                    empleado.Apellido,
                    empleado.Oficio,
                    empleado.Salario,
                    empleado.Departamento);

                logger.LogInformation("Empleado insertado con ID: {IdEmpleado}", idEmpleado);

                return RedirectToAction(nameof(Details), new { id = idEmpleado });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al insertar empleado");
                ModelState.AddModelError("", $"Error al insertar: {ex.Message}");
                
                var departamentos = await this.repo.GetDepartamentosAsync();
                ViewBag.Departamentos = new SelectList(departamentos, "Nombre", "Nombre");
                return View(empleado);
            }
        }
    }
}
