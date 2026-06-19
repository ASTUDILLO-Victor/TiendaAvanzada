using TiendaAvanzada.Models.DTOs;

namespace TiendaAvanzada.Services.Interfaces;

public interface IAuthService
{
    AuthResponseDTO Registro(RegistroDTO dto);
    AuthResponseDTO Login(LoginDTO dto);
}