using CRUDBlazor.Data;
using CRUDBlazor.Modelos;
using Microsoft.EntityFrameworkCore;

namespace CRUDBlazor.Repositorio
{
    public class Repositorio : IRepositorio
    {
        private readonly ApplicationDbContext _contexto;

        public Repositorio(ApplicationDbContext contexto)
        {
            _contexto = contexto;
        }


        public async Task<Libro> ActualizarLibro(int LibroId, Libro actualizarLibro)
        {
            var LibroDesdeBd = await _contexto.Libros.FindAsync(LibroId);
            LibroDesdeBd.Titulo = actualizarLibro.Titulo;
            LibroDesdeBd.Descripcion = actualizarLibro.Descripcion;
            LibroDesdeBd.Autor = actualizarLibro.Autor;
            LibroDesdeBd.Paginas = actualizarLibro.Paginas;
            LibroDesdeBd.Precio = actualizarLibro.Precio;

            await _contexto.SaveChangesAsync();
            return LibroDesdeBd;
        }

        public async Task<Libro> CrearLibro(Libro CrearLibro)
        {
           if(CrearLibro !=null)
            {
                CrearLibro.FechaCreacion = DateTime.Now;
                await _contexto.Libros.AddAsync(CrearLibro);
                await _contexto.SaveChangesAsync();
                return CrearLibro;
            }
            else
            {
                return new Libro();
            }
            
        }

        public async Task EliminarLibro(int LibroId)
        {
            var libroDesdeBd = await _contexto.Libros.FindAsync(LibroId);
            _contexto.Remove(libroDesdeBd);
            await _contexto.SaveChangesAsync();
            
        }

        public async Task<Libro> GetLibro(int libroId)
        {
            var libroDesdeBd = await _contexto.Libros.FindAsync(libroId);
            if(libroDesdeBd == null)
            {
                return new Libro();
            }
            return libroDesdeBd;
        }

        public Task<List<Libro>> GetLibros()
        {
            return _contexto.Libros.ToListAsync();
        }
    }
}
