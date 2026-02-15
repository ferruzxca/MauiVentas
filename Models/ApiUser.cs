namespace AppGestorTecnologia.Models;

public sealed class ApiUser
{
	public int Id { get; set; }

	public string Nombre { get; set; } = string.Empty;

	public string Rol { get; set; } = string.Empty;

	public string Status { get; set; } = string.Empty;
}
