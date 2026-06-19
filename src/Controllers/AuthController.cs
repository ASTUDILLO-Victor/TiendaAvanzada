using Microsoft.AspNetCore.Mvc;
using TiendaAvanzada.Models.DTOs;
using TiendaAvanzada.Services.Interfaces;

namespace TiendaAvanzada.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _service;

    public AuthController(IAuthService service)
    {
        _service = service;
    }

    [HttpPost("registro")]
    public IActionResult Registro([FromBody] RegistroDTO dto)
    {
        try
        {
            var resultado = _service.Registro(dto);
            return Ok(resultado);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginDTO dto)
    {
        try
        {
            var resultado = _service.Login(dto);
            return Ok(resultado);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}