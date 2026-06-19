using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using TiendaAvanzada.Models.DTOs;
using TiendaAvanzada.Models.Entities;
using TiendaAvanzada.Repositories.Interfaces;
using TiendaAvanzada.Services.Interfaces;

namespace TiendaAvanzada.Services;

public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _repository;
    private readonly string _jwtKey;
    private readonly string _jwtIssuer;
    private readonly string _jwtAudience;
    private readonly int _expirationHours;

    public AuthService(IUsuarioRepository repository, IConfiguration configuration)
    {
        _repository = repository;
        _jwtKey = configuration["Jwt:Key"]!;
        _jwtIssuer = configuration["Jwt:Issuer"]!;
        _jwtAudience = configuration["Jwt:Audience"]!;
        _expirationHours = int.Parse(configuration["Jwt:ExpirationHours"]!);
    }

    public AuthResponseDTO Registro(RegistroDTO dto)
    {
        // Verificar que el email no exista
        if (_repository.ExisteEmail(dto.Email))
            throw new Exception("El email ya está registrado");

        // Encriptar contraseña
        string passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

        // Crear usuario
        var usuario = new Usuario
        {
            Nombre = dto.Nombre,
            Email = dto.Email,
            PasswordHash = passwordHash,
            Rol = "Cliente"
        };

        var creado = _repository.Agregar(usuario);

        // Generar token
        string token = GenerarToken(creado);

        return new AuthResponseDTO
        {
            Token = token,
            Nombre = creado.Nombre,
            Email = creado.Email,
            Rol = creado.Rol
        };
    }

    public AuthResponseDTO Login(LoginDTO dto)
    {
        // Buscar usuario por email
        var usuario = _repository.ObtenerPorEmail(dto.Email);
        if (usuario == null)
            throw new Exception("Email o contraseña incorrectos");

        // Verificar contraseña
        bool passwordValida = BCrypt.Net.BCrypt.Verify(dto.Password, usuario.PasswordHash);
        if (!passwordValida)
            throw new Exception("Email o contraseña incorrectos");

        // Generar token
        string token = GenerarToken(usuario);

        return new AuthResponseDTO
        {
            Token = token,
            Nombre = usuario.Nombre,
            Email = usuario.Email,
            Rol = usuario.Rol
        };
    }

    private string GenerarToken(Usuario usuario)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Email, usuario.Email),
            new Claim(ClaimTypes.Role, usuario.Rol)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtIssuer,
            audience: _jwtAudience,
            claims: claims,
            expires: DateTime.Now.AddHours(_expirationHours),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}