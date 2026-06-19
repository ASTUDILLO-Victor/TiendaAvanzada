using TiendaAvanzada.Models.Entities;

namespace TiendaAvanzada.Repositories.Interfaces;

public interface IUsuarioRepository
{
    Usuario? ObtenerPorEmail(string email);
    bool ExisteEmail(string email);
    Usuario Agregar(Usuario usuario);
}