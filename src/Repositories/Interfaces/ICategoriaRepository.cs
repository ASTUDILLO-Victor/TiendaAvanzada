using TiendaAvanzada.Models.Entities;

namespace TiendaAvanzada.Repositories.Interfaces;

public interface ICategoriaRepository
{
    List<Categoria> ObtenerTodos();
    Categoria? ObtenerPorId(int id);
    Categoria Agregar(Categoria categoria);
    Categoria Actualizar(Categoria categoria);
    void Eliminar(Categoria categoria);
}