using Microsoft.AspNetCore.Mvc;
using PracticaFinal.Models;
using PracticaFinal.Repositories;

namespace PracticaFinal.Controllers
{
    public class PlantillaController : Controller
    {

        RepositoryPlantilla repo;

        public PlantillaController()
        {
            this.repo = new RepositoryPlantilla();
        }
        public IActionResult Index()
        {
            List<Plantilla> plantillas = this.repo.GetPlantillas();
            return View(plantillas);
        }

        public IActionResult Details(int EmpleadoNo)
        {
            Plantilla plantilla = this.repo.GetPlantillaData(EmpleadoNo);
            return View(plantilla);
        }

        public IActionResult Eliminar(int EmpleadoNo)
        {
            this.repo.EliminarPlantilla(EmpleadoNo);
            return RedirectToAction("index");
        }

        public IActionResult Editar(int EmpleadoNo)
        {
            Plantilla plantilla = this.repo.GetPlantillaData(EmpleadoNo);
            return View(plantilla);
        }

        [HttpPost]
        public IActionResult Editar(Plantilla plantilla)
        {
            this.repo.Upsert(plantilla.EmpleadoNo, plantilla.HospitalCod,
                plantilla.SalaCod, plantilla.Apellido, plantilla.Funcion, plantilla.T, plantilla.Salario);
            return RedirectToAction("index");
        }

        public IActionResult Insertar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Insertar(Plantilla plantilla)
        {
            this.repo.Upsert(plantilla.EmpleadoNo, plantilla.HospitalCod,
                plantilla.SalaCod, plantilla.Apellido, plantilla.Funcion, plantilla.T, plantilla.Salario);
            return RedirectToAction("index");
        }

        public IActionResult Buscador()
        {
            List<string> funciones = this.repo.GetFunciones();
            ViewBag.FUNCIONES = funciones;
            return View();
        }

        [HttpPost]

        public IActionResult Buscador(string funcion)
        {
            List<string> funciones = this.repo.GetFunciones();
            ViewBag.FUNCIONES = funciones;
            DatosPLantilla datos = this.repo.GetDatosPLantilla(funcion);
            return View(datos);
        }

    }
}
