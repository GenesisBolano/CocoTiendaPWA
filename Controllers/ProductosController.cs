using CocoTienda.BD;
using CocoTienda.Helpers;
using CocoTienda.Models;
using CocoTienda.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CocoTienda.Controllers
{
    public class ProductosController : Controller
    {
        private readonly ApplicationDbContext _Dbcontext;
        private readonly IWebHostEnvironment webHostEnvironment;

        public ProductosController(ApplicationDbContext Dbcontext,
                                   IWebHostEnvironment _webHostEnvironment)
        {
            _Dbcontext = Dbcontext;
            webHostEnvironment = _webHostEnvironment;
        }

        private bool EsAdmin() => HttpContext.Session.GetString("UsuarioLogueado") != null;

        private string UploadFile(ProductosVM modelo)
        {
            string nombreArchivo = null;
            if (modelo.FotoPath != null)
            {
                string uploadDir = Path.Combine(webHostEnvironment.WebRootPath, "img_prod");
                nombreArchivo = Guid.NewGuid().ToString() + "-" + modelo.FotoPath.FileName;
                string rutaArchivo = Path.Combine(uploadDir, nombreArchivo);
                using (var fileStream = new FileStream(rutaArchivo, FileMode.Create))
                {
                    modelo.FotoPath.CopyTo(fileStream);
                }
            }
            return nombreArchivo;
        }

        public IActionResult Productos(int? CategoriaId, string buscar, int pg = 1)
        {
            var lista = _Dbcontext.Productos.AsQueryable();

            if (CategoriaId.HasValue && CategoriaId > 0)
                lista = lista.Where(p => p.CategoriaId == CategoriaId);

            if (!string.IsNullOrEmpty(buscar))
                lista = lista.Where(p => p.Nombre.Contains(buscar));

            const int pageSize = 15;
            if (pg < 1) pg = 1;

            int recsCount = lista.Count();
            var pager = new Pager(recsCount, pg, pageSize);
            int recSkip = (pg - 1) * pageSize;

            var data = lista.Skip(recSkip).Take(pager.PageSize).ToList();

            ViewBag.Categorias = _Dbcontext.Categorias.ToList();
            ViewBag.Pager = pager;

            return View(data);
        }

        public IActionResult Administrar()
        {
            if (!EsAdmin()) return RedirectToAction("Index", "Usuario");
            List<Productos> lista = _Dbcontext.Productos.ToList();
            return View(lista);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            if (!EsAdmin()) return RedirectToAction("Index", "Usuario");
            ViewBag.Categorias = new SelectList(_Dbcontext.Categorias, "Id", "Nombre");
            return View();
        }

        [HttpPost]
        public IActionResult Crear(ProductosVM modeloProducto)
        {
            if (!EsAdmin()) return RedirectToAction("Index", "Usuario");
            string nombreArchivo = UploadFile(modeloProducto);

            Productos producto = new Productos()
            {
                Nombre = modeloProducto.oProductos.Nombre,
                Descripción = modeloProducto.oProductos.Descripción,
                ImagenProducto = nombreArchivo,
                Precio = modeloProducto.oProductos.Precio,
                CategoriaId = modeloProducto.oProductos.CategoriaId
            };

            _Dbcontext.Productos.Add(producto);
            _Dbcontext.SaveChanges();
            return RedirectToAction("Administrar");
        }

        [HttpGet]
        public IActionResult Editar(int Id)
        {
            if (!EsAdmin()) return RedirectToAction("Index", "Usuario");
            Productos? p = _Dbcontext.Productos.Find(Id);
            TempData["urlphoto"] = p.ImagenProducto;
            ViewBag.Categorias = new SelectList(_Dbcontext.Categorias, "Id", "Nombre");
            return View(p);
        }

        [HttpPost]
        public IActionResult Editar(Productos modeloProducto, IFormFile NewFoto)
        {
            if (!EsAdmin()) return RedirectToAction("Index", "Usuario");

            if (NewFoto != null)
            {
                ProductosVM vm = new ProductosVM();
                vm.oProductos = modeloProducto;
                vm.FotoPath = NewFoto;
                string nombreArchivo = UploadFile(vm);
                modeloProducto.ImagenProducto = nombreArchivo;
            }
            else
            {
                modeloProducto.ImagenProducto = TempData["urlphoto"].ToString();
            }

            _Dbcontext.Productos.Update(modeloProducto);
            _Dbcontext.SaveChanges();
            return RedirectToAction("Administrar");
        }

        [HttpGet]
        public IActionResult Eliminar(int Id)
        {
            if (!EsAdmin()) return RedirectToAction("Index", "Usuario");
            Productos? p = _Dbcontext.Productos.Find(Id);
            return View(p);
        }

        [HttpPost]
        public IActionResult EliminarConfirmado(int Id)
        {
            if (!EsAdmin()) return RedirectToAction("Index", "Usuario");
            Productos? p = _Dbcontext.Productos.Find(Id);
            if (p != null)
            {
                _Dbcontext.Productos.Remove(p);
                _Dbcontext.SaveChanges();
            }
            return RedirectToAction("Administrar");
        }
    }
}
