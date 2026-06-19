using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiendaAvanzada.Models.DTOs;
using TiendaAvanzada.Services.Interfaces;

namespace TiendaAvanzada.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    private readonly IProductoService _service;

    public ProductosController(IProductoService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous] // ← cualquiera puede ver productos
    public IActionResult GetTodos()
    {
        return Ok(_service.ObtenerTodos());
    }

    [HttpGet("{id}")]
    [AllowAnonymous] // ← cualquiera puede ver un producto
    public IActionResult GetPorId(int id)
    {
        var producto = _service.ObtenerPorId(id);
        if (producto == null)
            return NotFound($"No existe producto con Id {id}");
        return Ok(producto);
    }

    [HttpGet("categoria/{categoriaId}")]
    [AllowAnonymous]
    public IActionResult GetPorCategoria(int categoriaId)
    {
        var productos = _service.ObtenerPorCategoria(categoriaId);
        if (productos.Count == 0)
            return NotFound($"No hay productos en la categoría {categoriaId}");
        return Ok(productos);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")] // ← solo Admins
    public IActionResult Agregar([FromBody] ProductoCreateDTO dto)
    {
        try
        {
            var creado = _service.Agregar(dto);
            return Created($"/api/productos/{creado.Id}", creado);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")] // ← solo Admins
    public IActionResult Actualizar(int id, [FromBody] ProductoCreateDTO dto)
    {
        try
        {
            var actualizado = _service.Actualizar(id, dto);
            if (actualizado == null)
                return NotFound($"No existe producto con Id {id}");
            return Ok(actualizado);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")] // ← solo Admins
    public IActionResult Eliminar(int id)
    {
        bool eliminado = _service.Eliminar(id);
        if (!eliminado)
            return NotFound($"No existe producto con Id {id}");
        return Ok("Producto eliminado");
    }
}