using Microsoft.AspNetCore.Mvc;
using BibliotecaMVC.Data;
using BibliotecaMVC.Models;

namespace BibliotecaMVC.Controllers
{
    public class LibroController : Controller
    {
        private readonly BibliotecaContext context;

        public LibroController(BibliotecaContext context)
        {
            this.context = context;
        }

        public IActionResult Index()
        {
            var lista = context.Libros.ToList();
            return View(lista);
        }

        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Crear(Libro libro)
        {
            context.Libros.Add(libro);
            context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Eliminar(int id)
        {
            var libro = context.Libros.Find(id);

            context.Libros.Remove(libro);

            context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}