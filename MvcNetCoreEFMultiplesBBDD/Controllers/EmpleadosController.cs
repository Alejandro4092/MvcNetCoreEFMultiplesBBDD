using Microsoft.AspNetCore.Mvc;
using MvcNetCoreEFMultiplesBBDD.Models;
using MvcNetCoreEFMultiplesBBDD.Repositories;

namespace MvcNetCoreEFMultiplesBBDD.Controllers
{
    public class EmpleadosController : Controller
    {
        private IRepositoryEmpleados repo;
        public EmpleadosController(IRepositoryEmpleados repo)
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
            VistaEmpleado empleado = await this.repo.GetDetallesEmpleadosAsync(id);
            return View(empleado);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(EmpleadoInsert empleado)
        {
 
                await this.repo.InsertEmpleadoAsync(
                    empleado.Apellido,
                    empleado.Oficio,
                    empleado.Director,
                    empleado.Salario,
                    empleado.Comision,
                    empleado.NombreDepartamento);
                return RedirectToAction("Index");
            }
        }
    }

