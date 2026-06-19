using Microsoft.EntityFrameworkCore;
using TiendaAvanzada.Data;
using TiendaAvanzada.Models.Entities;
using TiendaAvanzada.Repositories.Interfaces;

namespace TiendaAvanzada.Repositories;

public class CategoriaRepository : ICategoriaRepository
{
    private readonly AppDbContext _context;

    public CategoriaRepository(AppDbContext context)
    {
        _context = context;
    }

    public List<Categoria> ObtenerTodos()
    {
        return _context.Categorias
            .Include(c => c.Productos)
            .ToList();
    }

    public Categoria? ObtenerPorId(int id)
    {
        return _context.Categorias
            .Include(c => c.Productos)
            .FirstOrDefault(c => c.Id == id);
    }

    public Categoria Agregar(Categoria categoria)
    {
        _context.Categorias.Add(categoria);
        _context.SaveChanges();
        return categoria;
    }

    public Categoria Actualizar(Categoria categoria)
    {
        _context.Categorias.Update(categoria);
        _context.SaveChanges();
        return categoria;
    }

    public void Eliminar(Categoria categoria)
    {
        _context.Categorias.Remove(categoria);
        _context.SaveChanges();
    }
}