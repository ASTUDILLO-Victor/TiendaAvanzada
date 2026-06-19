using TiendaAvanzada.Models.DTOs;

namespace TiendaAvanzada.Services.Interfaces;

public interface ICategoriaService
{
    List<CategoriaResponseDTO> ObtenerTodos();
    CategoriaResponseDTO? ObtenerPorId(int id);
    CategoriaResponseDTO Agregar(CategoriaCreateDTO dto);
    CategoriaResponseDTO? Actualizar(int id, CategoriaCreateDTO dto);
    bool Eliminar(int id);
}
