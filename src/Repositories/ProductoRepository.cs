using Microsoft.EntityFrameworkCore;
using TiendaAvanzada.Data;
using TiendaAvanzada.Models.Entities;
using TiendaAvanzada.Repositories.Interfaces;

namespace TiendaAvanzada.Repositories;

public class ProductoRepository : IProductoRepository
{
    private readonly AppDbContext _context;

    public ProductoRepository(AppDbContext context)
    {
        _context = context;
    }

    public List<Producto> ObtenerTodos()
    {
        return _context.Productos
            .Include(p => p.Categoria)
            .ToList();
    }

    public Producto? ObtenerPorId(int id)
    {
        return _context.Productos
            .Include(p => p.Categoria)
            .FirstOrDefault(p => p.Id == id);
    }

    public List<Producto> ObtenerPorCategoria(int categoriaId)
    {
        return _context.Productos
            .Include(p => p.Categoria)
            .Where(p => p.CategoriaId == categoriaId)
            .ToList();
    }

    public Producto Agregar(Producto producto)
    {
        _context.Productos.Add(producto);
        _context.SaveChanges();
        return producto;
    }

    public Producto Actualizar(Producto producto)
    {
        _context.Productos.Update(producto);
        _context.SaveChanges();
        return producto;
    }

    public void Eliminar(Producto producto)
    {
        _context.Productos.Remove(producto);
        _context.SaveChanges();
    }
}