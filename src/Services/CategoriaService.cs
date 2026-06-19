using TiendaAvanzada.Models.DTOs;
using TiendaAvanzada.Models.Entities;
using TiendaAvanzada.Repositories.Interfaces;
using TiendaAvanzada.Services.Interfaces;

namespace TiendaAvanzada.Services;

public class CategoriaService : ICategoriaService
{
    private readonly ICategoriaRepository _repository;

    public CategoriaService(ICategoriaRepository repository)
    {
        _repository = repository;
    }

    public List<CategoriaResponseDTO> ObtenerTodos()
    {
        return _repository.ObtenerTodos()
            .Select(c => new CategoriaResponseDTO
            {
                Id = c.Id,
                Nombre = c.Nombre,
                TotalProductos = c.Productos.Count
            }).ToList();
    }

    public CategoriaResponseDTO? ObtenerPorId(int id)
    {
        var categoria = _repository.ObtenerPorId(id);
        if (categoria == null) return null;

        return new CategoriaResponseDTO
        {
            Id = categoria.Id,
            Nombre = categoria.Nombre,
            TotalProductos = categoria.Productos.Count
        };
    }

    public CategoriaResponseDTO Agregar(CategoriaCreateDTO dto)
    {
        if (string.IsNullOrEmpty(dto.Nombre))
            throw new Exception("El nombre no puede estar vacío");

        var categoria = new Categoria { Nombre = dto.Nombre };
        var creada = _repository.Agregar(categoria);

        return new CategoriaResponseDTO
        {
            Id = creada.Id,
            Nombre = creada.Nombre,
            TotalProductos = 0
        };
    }

    public CategoriaResponseDTO? Actualizar(int id, CategoriaCreateDTO dto)
    {
        var categoria = _repository.ObtenerPorId(id);
        if (categoria == null) return null;

        categoria.Nombre = dto.Nombre;
        var actualizada = _repository.Actualizar(categoria);

        return new CategoriaResponseDTO
        {
            Id = actualizada.Id,
            Nombre = actualizada.Nombre,
            TotalProductos = actualizada.Productos.Count
        };
    }

    public bool Eliminar(int id)
    {
        var categoria = _repository.ObtenerPorId(id);
        if (categoria == null) return false;

        if (categoria.Productos.Count > 0)
            throw new Exception("No se puede eliminar una categoría con productos");

        _repository.Eliminar(categoria);
        return true;
    }
}