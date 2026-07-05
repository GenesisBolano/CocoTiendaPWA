using CocoTienda.BD;
using CocoTienda.Helpers;
using CocoTienda.Models;
using CocoTienda.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CocoTienda.Controllers
{
    public class CarritoController : Controller
    {
        private readonly ApplicationDbContext _Dbcontext;

        public CarritoController(ApplicationDbContext context)
        {
            _Dbcontext = context;
        }

        private int Exists(List<ItemView> cart, int id)
        {
            for (int i = 0; i < cart.Count; i++)
            {
                if (cart[i].producto.Id.Equals(id))
                    return i;
            }
            return -1;
        }

        private int ContarItems(List<ItemView> items)
        {
            return items.Count();
        }

        [HttpGet]
        public IActionResult Cart(int id)
        {
            var product = _Dbcontext.Productos.Find(id);
            var cart = SessionHelper.GetObjectFromJson<List<ItemView>>(HttpContext.Session, "cart");

            if (cart == null)
            {
                cart = new List<ItemView>();
                cart.Add(new ItemView() { producto = product, Cantidad = 1 });
            }
            else
            {
                int index = Exists(cart, id);
                if (index == -1)
                    cart.Add(new ItemView() { producto = product, Cantidad = 1 });
                else
                    cart[index].Cantidad += 1;
            }

            TempData["Contar"] = ContarItems(cart);
            SessionHelper.SetObjectAsJson(HttpContext.Session, "cart", cart);
            return RedirectToAction("Carrito");
        }

        public IActionResult Carrito()
        {
            var myCart = SessionHelper.GetObjectFromJson<List<ItemView>>(HttpContext.Session, "cart");
            if (myCart == null)
                return RedirectToAction("Productos", "Productos");

            TempData["Contar"] = myCart.Count();
            return View(myCart);
        }

        [HttpGet]
        public IActionResult Quitar(int id)
        {
            var cart = SessionHelper.GetObjectFromJson<List<ItemView>>(HttpContext.Session, "cart");
            int index = Exists(cart, id);
            cart.RemoveAt(index);
            TempData["Contar"] = ContarItems(cart);
            SessionHelper.SetObjectAsJson(HttpContext.Session, "cart", cart);
            return RedirectToAction("Carrito");
        }

        [HttpGet]

        public IActionResult FinalizarCompra()
        {
            HttpContext.Session.Remove("cart");
            return View();
        }
    }
}