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

        public IActionResult Index(string codigoLibro)
        {
           
            if (string.IsNullOrWhiteSpace(codigoLibro))
            {
                return View(new List<Libro>());
            }

           
            var libro = context.Libros.Where(l => l.CodigoLibro == codigoLibro).ToList();
            return View(libro);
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


        public IActionResult Editar(int id)
        {
            var libro = context.Libros.Find(id);

            if (libro == null)
                return NotFound();

            return View(libro);
        }

        [HttpPost]
        public IActionResult Editar(Libro libro)
        {
            var libroExistente = context.Libros.Find(libro.IdLibro);

            if (libroExistente == null)
                return NotFound();

            libroExistente.Titulo = libro.Titulo;
            libroExistente.AnioPublicacion = libro.AnioPublicacion;
            libroExistente.Stock = libro.Stock;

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