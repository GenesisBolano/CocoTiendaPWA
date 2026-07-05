using CocoTienda.Models;
using Microsoft.AspNetCore.Http;


namespace CocoTienda.ViewModels
{
    public class ProductosVM
    {
        public Productos oProductos { get; set; }

        public IFormFile FotoPath { get; set; }
    }
}
