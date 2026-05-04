using CRUDBlazor.Modelos;

namespace CRUDBlazor.Repositorio
{
    public interface IRepositorio
    {
        public Task<List<Libro>> GetLibros();
        public Task<Libro> GetLibroById(int LibroId);
        public Task<Libro> CrearLibro(Libro CrearLibro);
        public Task<Libro> ActualizarLibro(int LibroId, Libro actualizarLibro);
        public Task<bool> EliminarLibro(int LibroId);
    }
}
