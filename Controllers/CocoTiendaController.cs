using CocoTienda.Models;
using Microsoft.AspNetCore.Mvc;
namespace CocoTienda.Controllers


{
    public class CocoTiendaController : Controller
    {
        public IActionResult Inicio()
        {
            return View();
        }

       
        public IActionResult Servicios()
        {
            return View();
        }
   
    }
}
