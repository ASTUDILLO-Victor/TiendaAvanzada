using TiendaAvanzada.Models.DTOs;

namespace TiendaAvanzada.Services.Interfaces;

public interface IProductoService
{
    List<ProductoResponseDTO> ObtenerTodos();
    ProductoResponseDTO? ObtenerPorId(int id);
    List<ProductoResponseDTO> ObtenerPorCategoria(int categoriaId);
    ProductoResponseDTO Agregar(ProductoCreateDTO dto);
    ProductoResponseDTO? Actualizar(int id, ProductoCreateDTO dto);
    bool Eliminar(int id);
}