using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiendaAvanzada.Models.DTOs;
using TiendaAvanzada.Services.Interfaces;

namespace TiendaAvanzada.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // ← todos los endpoints requieren token
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaService _service;

    public CategoriasController(ICategoriaService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetTodos()
    {
        return Ok(_service.ObtenerTodos());
    }

    [HttpGet("{id}")]
    public IActionResult GetPorId(int id)
    {
        var categoria = _service.ObtenerPorId(id);
        if (categoria == null)
            return NotFound($"No existe categoría con Id {id}");
        return Ok(categoria);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")] // ← solo Admins pueden crear
    public IActionResult Agregar([FromBody] CategoriaCreateDTO dto)
    {
        try
        {
            var creada = _service.Agregar(dto);
            return Created($"/api/categorias/{creada.Id}", creada);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")] // ← solo Admins pueden actualizar
    public IActionResult Actualizar(int id, [FromBody] CategoriaCreateDTO dto)
    {
        try
        {
            var actualizada = _service.Actualizar(id, dto);
            if (actualizada == null)
                return NotFound($"No existe categoría con Id {id}");
            return Ok(actualizada);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")] // ← solo Admins pueden eliminar
    public IActionResult Eliminar(int id)
    {
        try
        {
            bool eliminado = _service.Eliminar(id);
            if (!eliminado)
                return NotFound($"No existe categoría con Id {id}");
            return Ok("Categoría eliminada");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}