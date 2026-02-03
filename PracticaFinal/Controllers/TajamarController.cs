using Microsoft.AspNetCore.Mvc;
using PracticaFinal.Models;
using PracticaFinal.Repositories;

namespace PracticaFinal.Controllers
{
    public class TajamarController : Controller
    {
        RepositoryTajamar repo;

        public TajamarController()
        {
            this.repo = new RepositoryTajamar();
        }
           
        public IActionResult Index()
        {
            List<DatosUsuarioTajamarDeportes> alumnos = this.repo.GetAlumnos();
            return View(alumnos);
        }

        public IActionResult Details(string apellidos)
        {
            DatosUsuarioTajamarDeportes data = this.repo.FindUsuario(apellidos);
            return View(data);
        }

    }
}
