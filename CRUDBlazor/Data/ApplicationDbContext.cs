using Microsoft.EntityFrameworkCore;
using CRUDBlazor.Modelos;

namespace CRUDBlazor.Data
{
    public class ApplicationDbContext : DbContext
    {   
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        //Colocamos cada uno de los modelos
        public DbSet<Libro> Libros { get; set; }
    }
}
