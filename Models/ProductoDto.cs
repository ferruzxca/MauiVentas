namespace AppGestorTecnologia.Models;

public sealed class ProductoDto
{
	public int Id { get; set; }

	public string Nombre { get; set; } = string.Empty;

	public string Marca { get; set; } = string.Empty;

	public string Descripcion { get; set; } = string.Empty;

	public int Cantidad_Stock { get; set; }

	public decimal Precio { get; set; }

	public string Status { get; set; } = string.Empty;
}
