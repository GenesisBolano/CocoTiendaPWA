using Microsoft.EntityFrameworkCore;
using CocoTienda.Models;

namespace CocoTienda.BD
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext (DbContextOptions<ApplicationDbContext> options): base(options) 
        
        { 
        } 

        public DbSet<Productos> Productos { get; set; }

        public DbSet<Categoria> Categorias { get; set; }

        public DbSet<Usuario> Usuarios { get; set; } 
    }
}
