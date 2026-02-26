using Microsoft.AspNetCore.Mvc;
using BibliotecaMVC.Data;
using BibliotecaMVC.Models;

namespace BibliotecaMVC.Controllers
{
    public class PrestamoController : Controller
    {
        private readonly BibliotecaContext context;

        public PrestamoController(BibliotecaContext context)
        {
            this.context = context;
        }

        public IActionResult Index()
        {
            var lista = context.Prestamos.ToList();
            return View(lista);
        }

        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Crear(Prestamo prestamo)
        {
            prestamo.Estado = "prestado";

            context.Prestamos.Add(prestamo);

            context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Devolver(int id)
        {
            var prestamo = context.Prestamos.Find(id);

            prestamo.Estado = "devuelto";

            prestamo.FechaDevolucionReal = DateTime.Now;

            context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}