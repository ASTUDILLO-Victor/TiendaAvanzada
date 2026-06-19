using TiendaAvanzada.Models.DTOs;
using TiendaAvanzada.Models.Entities;
using TiendaAvanzada.Repositories.Interfaces;
using TiendaAvanzada.Services.Interfaces;

namespace TiendaAvanzada.Services;

public class ProductoService : IProductoService
{
    private readonly IProductoRepository _repository;
    private readonly ICategoriaRepository _categoriaRepository;

    public ProductoService(IProductoRepository repository, ICategoriaRepository categoriaRepository)
    {
        _repository = repository;
        _categoriaRepository = categoriaRepository;
    }

    public List<ProductoResponseDTO> ObtenerTodos()
    {
        return _repository.ObtenerTodos()
            .Select(p => new ProductoResponseDTO
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Precio = p.Precio,
                Stock = p.Stock,
                CategoriaNombre = p.Categoria?.Nombre ?? "Sin categoría"
            }).ToList();
    }

    public ProductoResponseDTO? ObtenerPorId(int id)
    {
        var producto = _repository.ObtenerPorId(id);
        if (producto == null) return null;

        return new ProductoResponseDTO
        {
            Id = producto.Id,
            Nombre = producto.Nombre,
            Precio = producto.Precio,
            Stock = producto.Stock,
            CategoriaNombre = producto.Categoria?.Nombre ?? "Sin categoría"
        };
    }

    public List<ProductoResponseDTO> ObtenerPorCategoria(int categoriaId)
    {
        return _repository.ObtenerPorCategoria(categoriaId)
            .Select(p => new ProductoResponseDTO
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Precio = p.Precio,
                Stock = p.Stock,
                CategoriaNombre = p.Categoria?.Nombre ?? "Sin categoría"
            }).ToList();
    }

    public ProductoResponseDTO Agregar(ProductoCreateDTO dto)
    {
        if (dto.Precio <= 0)
            throw new Exception("El precio debe ser mayor a 0");

        if (dto.Stock < 0)
            throw new Exception("El stock no puede ser negativo");

        var categoria = _categoriaRepository.ObtenerPorId(dto.CategoriaId);
        if (categoria == null)
            throw new Exception($"No existe categoría con Id {dto.CategoriaId}");

        var producto = new Producto
        {
            Nombre = dto.Nombre,
            Precio = dto.Precio,
            Stock = dto.Stock,
            CategoriaId = dto.CategoriaId
        };

        var creado = _repository.Agregar(producto);

        return new ProductoResponseDTO
        {
            Id = creado.Id,
            Nombre = creado.Nombre,
            Precio = creado.Precio,
            Stock = creado.Stock,
            CategoriaNombre = categoria.Nombre
        };
    }

    public ProductoResponseDTO? Actualizar(int id, ProductoCreateDTO dto)
    {
        var producto = _repository.ObtenerPorId(id);
        if (producto == null) return null;

        var categoria = _categoriaRepository.ObtenerPorId(dto.CategoriaId);
        if (categoria == null)
            throw new Exception($"No existe categoría con Id {dto.CategoriaId}");

        producto.Nombre = dto.Nombre;
        producto.Precio = dto.Precio;
        producto.Stock = dto.Stock;
        producto.CategoriaId = dto.CategoriaId;

        var actualizado = _repository.Actualizar(producto);

        return new ProductoResponseDTO
        {
            Id = actualizado.Id,
            Nombre = actualizado.Nombre,
            Precio = actualizado.Precio,
            Stock = actualizado.Stock,
            CategoriaNombre = categoria.Nombre
        };
    }

    public bool Eliminar(int id)
    {
        var producto = _repository.ObtenerPorId(id);
        if (producto == null) return false;

        _repository.Eliminar(producto);
        return true;
    }
}