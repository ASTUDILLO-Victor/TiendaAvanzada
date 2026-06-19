using TiendaAvanzada.Data;
using TiendaAvanzada.Models.Entities;
using TiendaAvanzada.Repositories.Interfaces;

namespace TiendaAvanzada.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly AppDbContext _context;

    public UsuarioRepository(AppDbContext context)
    {
        _context = context;
    }

    public Usuario? ObtenerPorEmail(string email)
    {
        return _context.Usuarios.FirstOrDefault(u => u.Email == email);
    }

    public bool ExisteEmail(string email)
    {
        return _context.Usuarios.Any(u => u.Email == email);
    }

    public Usuario Agregar(Usuario usuario)
    {
        _context.Usuarios.Add(usuario);
        _context.SaveChanges();
        return usuario;
    }
}