
using TiendaAvanzada.Models.Entities;

namespace TiendaAvanzada.Repositories.Interfaces;

public interface IProductoRepository
{
    List<Producto> ObtenerTodos();
    Producto? ObtenerPorId(int id);
    List<Producto> ObtenerPorCategoria(int categoriaId);
    Producto Agregar(Producto producto);
    Producto Actualizar(Producto producto);
    void Eliminar(Producto producto);
}