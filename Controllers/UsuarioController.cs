using CocoTienda.BD;
using CocoTienda.Models;
using Microsoft.AspNetCore.Mvc;

namespace CocoTienda.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly ApplicationDbContext _Dbcontext;
        public UsuarioController(ApplicationDbContext Dbcontext)
        {
            _Dbcontext = Dbcontext;
        }

        private bool EsAdmin() => HttpContext.Session.GetString("UsuarioLogueado") != null;

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(string NombreUsuario, string Contrasena)
        {
            var usuario = _Dbcontext.Usuarios
                .FirstOrDefault(u => u.NombreUsuario == NombreUsuario
                                  && u.Contrasena == Contrasena);

            if (usuario == null)
            {
                ViewBag.Error = "Usuario o contraseña incorrectos";
                return View();
            }

            HttpContext.Session.SetString("UsuarioLogueado", usuario.NombreUsuario);
            return RedirectToAction("Administrar", "Productos");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Usuario");
        }

        public IActionResult Administrar()
        {
            if (!EsAdmin()) return RedirectToAction("Index", "Usuario");
            List<Usuario> lista = _Dbcontext.Usuarios.ToList();
            return View(lista);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            if (!EsAdmin()) return RedirectToAction("Index", "Usuario");
            return View();
        }

        [HttpPost]
        public IActionResult Crear(Usuario modeloUsuario)
        {
            if (!EsAdmin()) return RedirectToAction("Index", "Usuario");
            if (ModelState.IsValid)
            {
                _Dbcontext.Usuarios.Add(modeloUsuario);
                _Dbcontext.SaveChanges();
                return RedirectToAction("Administrar");
            }
            return View(modeloUsuario);
        }

        [HttpGet]
        public IActionResult Editar(int Id)
        {
            if (!EsAdmin()) return RedirectToAction("Index", "Usuario");
            Usuario u = _Dbcontext.Usuarios.Find(Id);
            return View(u);
        }

        [HttpPost]
        public IActionResult Editar(Usuario modeloUsuario)
        {
            if (!EsAdmin()) return RedirectToAction("Index", "Usuario");
            if (ModelState.IsValid)
            {
                _Dbcontext.Usuarios.Update(modeloUsuario);
                _Dbcontext.SaveChanges();
                return RedirectToAction("Administrar");
            }
            return View(modeloUsuario);
        }

        [HttpGet]
        public IActionResult Eliminar(int Id)
        {
            if (!EsAdmin()) return RedirectToAction("Index", "Usuario");
            Usuario u = _Dbcontext.Usuarios.Find(Id);
            return View(u);
        }

        [HttpPost, ActionName("Eliminar")]
        public IActionResult EliminarConfirmado(int Id)
        {
            if (!EsAdmin()) return RedirectToAction("Index", "Usuario");
            Usuario u = _Dbcontext.Usuarios.Find(Id);
            if (u != null)
            {
                _Dbcontext.Usuarios.Remove(u);
                _Dbcontext.SaveChanges();
            }
            return RedirectToAction("Administrar");
        }
    }
}