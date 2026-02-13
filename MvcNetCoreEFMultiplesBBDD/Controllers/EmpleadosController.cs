using Microsoft.AspNetCore.Mvc;
using MvcNetCoreEFMultiplesBBDD.Models;
using MvcNetCoreEFMultiplesBBDD.Repositories;

namespace MvcNetCoreEFMultiplesBBDD.Controllers
{
    public class EmpleadosController : Controller
    {
        private RepositoryEmpleado repo;
        public EmpleadosController(RepositoryEmpleado repo)
        {
            this.repo = repo;
        }
        public async Task<IActionResult> Index()
        {
            List<VistaEmpleado> empleados = await this.repo.GetVistaEmpleadosAsync();
            return View(empleados);
        }
        public async Task<IActionResult> Details(int id)
        {
            VistaEmpleado empleado = await this.repo.FindEnfermoAsync(id);
            return View(empleado);
        }
    }
}
