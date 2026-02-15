namespace AppGestorTecnologia.Models;

public sealed class LoginResponse
{
	public bool Ok { get; set; }

	public string? Message { get; set; }

	public string? Token { get; set; }

	public ApiUser? User { get; set; }
}
