namespace TiendaAvanzada.Models.DTOs;

// Lo que el usuario manda para registrarse
public class RegistroDTO
{
    public string Nombre { get; set; } = "";
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
}

// Lo que el usuario manda para hacer login
public class LoginDTO
{
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
}

// Lo que la API devuelve después del login
public class AuthResponseDTO
{
    public string Token { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string Email { get; set; } = "";
    public string Rol { get; set; } = "";
}