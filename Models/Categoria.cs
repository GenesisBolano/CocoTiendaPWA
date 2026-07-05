namespace CocoTienda.Models
{
    public class Categoria
    {

        public int Id { get; set; }
        public string Nombre { get; set; }

        public ICollection<Productos> Productos { get; set; }

    }
}
