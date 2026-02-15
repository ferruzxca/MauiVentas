namespace AppGestorTecnologia.Models;

public sealed class ProductosResponse
{
	public bool Ok { get; set; }

	public string? Message { get; set; }

	public int Total { get; set; }

	public List<ProductoDto>? Data { get; set; }
}
