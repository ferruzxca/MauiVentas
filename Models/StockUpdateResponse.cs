namespace AppGestorTecnologia.Models;

public sealed class StockUpdateResponse
{
	public bool Ok { get; set; }

	public string? Message { get; set; }

	public ProductoDto? Data { get; set; }
}
