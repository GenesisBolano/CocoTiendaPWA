using System.ComponentModel.DataAnnotations;

namespace CocoTienda.Models
{
    public class Usuario
    {

        public int Id { get; set; }

        [Required(ErrorMessage = "El usuario es obligatorio")]
        [Display(Name= "Usuario")]
        public string NombreUsuario { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        public string Contrasena { get; set; }

        

    }
}
