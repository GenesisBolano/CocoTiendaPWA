using CocoTienda.Models;
using Microsoft.AspNetCore.Mvc;
using CocoTienda.BD;

namespace CocoTienda.Controllers
{
    public class CategoriaController : Controller
    {
        private readonly ApplicationDbContext _Dbcontext;
        public CategoriaController(ApplicationDbContext Dbcontext)
        {
            _Dbcontext = Dbcontext;
        }

        private bool EsAdmin() => HttpContext.Session.GetString("UsuarioLogueado") != null;
        public IActionResult Index()
        {
            List<Categoria> lista = _Dbcontext.Categorias.ToList();
            return View(lista);
        }


        public IActionResult Administrar()
        {
            if (!EsAdmin()) return RedirectToAction("Index", "Usuario");
            List<Categoria> lista = _Dbcontext.Categorias.ToList();
            return View(lista);
        }

        
        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Crear(Categoria modeloCategoria)
        {
            _Dbcontext.Categorias.Add(modeloCategoria);
            _Dbcontext.SaveChanges();
            return RedirectToAction("Administrar", "Categoria");
        }

        [HttpGet]
        public IActionResult Editar(int Id)
        {
            Categoria c = _Dbcontext.Categorias.Find(Id);
            return View(c);
        }

        [HttpPost]
        public IActionResult Editar(Categoria modeloCategoria)
        {
            _Dbcontext.Categorias.Update(modeloCategoria);
            _Dbcontext.SaveChanges();
            return RedirectToAction("Administrar", "Categoria");
        }

        [HttpGet]
        public IActionResult Eliminar(int Id)
        {
            Categoria c = _Dbcontext.Categorias.Find(Id);
            return View(c);
        }

        [HttpPost]
        public IActionResult EliminarConfirmado(int Id)
        {
            Categoria c = _Dbcontext.Categorias.Find(Id);
            if (c != null)
            {
                _Dbcontext.Categorias.Remove(c);
                _Dbcontext.SaveChanges();
            }
            return RedirectToAction("Administrar", "Categoria");
        }
    }
}
