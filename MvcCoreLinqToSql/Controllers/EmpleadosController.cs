using Microsoft.AspNetCore.Mvc;
using MvcCoreLinqToSql.Models;
using MvcCoreLinqToSql.Repositories;

namespace MvcCoreLinqToSql.Controllers
{
    public class EmpleadosController : Controller
    {
        RepositoryEmpleados repo;

        public EmpleadosController()
        {
            this.repo = new RepositoryEmpleados();
        }
        public IActionResult Index()
        {
            List<Empleado> empleados = this.repo.GetEmpleados();
            return View(empleados);
        }

        public IActionResult Details(int id)
        {
            Empleado empleado = this.repo.FindEmpleado(id);
            return View(empleado);
        }

        public IActionResult BuscadorEmpleados()
        {
            return View();
        }

        [HttpPost]

        public IActionResult BuscadorEmpleados(string oficio, int salario)
        {
            List<Empleado> empleados = this.repo.GetEmpleadosOficioSalario(oficio, salario);
            if(empleados == null)
            {
                ViewBag.Mensaje = "No Existen Empleados con oficio: + " + oficio + " y/o salario:" + salario ;
                return View();
            }
            else
            {
                return View(empleados);
            }
        }

        public IActionResult DatosEmpleados()
        {
            List<string> oficios = this.repo.GetOficios();
            ViewBag.Oficios = oficios;
            return View();
        }

        [HttpPost]
        public IActionResult DatosEmpleados(string oficio)
        {
            ResumenEmpleados model = this.repo.GetEmpleadosOficio(oficio);
            if(model == null)
            {
                List<string> oficios = this.repo.GetOficios();
                ViewBag.Oficios = oficios;
                ViewBag.Mensaje = "No Hay Datos para el Oficio Indicado";
                return View();
            }
            else
            {
                List<string> oficios = this.repo.GetOficios();
                ViewBag.Oficios = oficios;
                return View(model);
            }
        }


    }
}
