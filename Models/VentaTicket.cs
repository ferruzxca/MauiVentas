namespace AppGestorTecnologia.Models;

public sealed class VentaTicket
{
	public string Folio { get; set; } = string.Empty;

	public DateTime Fecha { get; set; }

	public string Vendedor { get; set; } = string.Empty;

	public string Producto { get; set; } = string.Empty;

	public string Marca { get; set; } = string.Empty;

	public int Cantidad { get; set; }

	public decimal PrecioUnitario { get; set; }

	public decimal Total { get; set; }

	public int StockAnterior { get; set; }

	public int StockActual { get; set; }
}
