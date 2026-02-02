using Microsoft.AspNetCore.Mvc;
using MvcCoreLinqToSql.Models;
using MvcCoreLinqToSql.Repositories;

namespace MvcCoreLinqToSql.Controllers
{
    public class EnfermosController : Controller
    {

        RepositoryEnfermos repo;

        public EnfermosController()
        {
            this.repo = new RepositoryEnfermos();
        }
        public IActionResult Index()
        {
            List<Enfermo> enfermos = this.repo.GetEnfermos();
            return View(enfermos);
        }

        public IActionResult Details(string id)
        {
            Enfermo enfermo = this.repo.GetEnfermoDetails(id);
            return View(enfermo);
        }

        public IActionResult Eliminar(string id)
        {
            this.repo.EliminarEnfermo(id);
            return RedirectToAction("Index");
        }

    
    }
}
