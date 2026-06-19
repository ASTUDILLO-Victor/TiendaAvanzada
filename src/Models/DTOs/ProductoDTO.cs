namespace TiendaAvanzada.Models.DTOs;

public class ProductoCreateDTO
{
    public string Nombre { get; set; } = "";
    public double Precio { get; set; }
    public int Stock { get; set; }
    public int CategoriaId { get; set; }
}

public class ProductoResponseDTO
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public double Precio { get; set; }
    public int Stock { get; set; }
    public string CategoriaNombre { get; set; } = "";
}