namespace MeltPizza.Entity;

public class CrearProductoDto
{
    public string Nombre { get; set; } = null!;
    public string Categoria { get; set; } = null!;
    public decimal Precio { get; set; }
}

public class EditarProductoDto
{
    public string Nombre { get; set; } = null!;
    public string Categoria { get; set; } = null!;
    public decimal Precio { get; set; }
    public bool? Activo { get; set; }
}

public class ProductoResponseDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public string Categoria { get; set; } = null!;
    public decimal Precio { get; set; }
    public bool Activo { get; set; }
}