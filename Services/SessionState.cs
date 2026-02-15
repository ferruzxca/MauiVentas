using AppGestorTecnologia.Models;

namespace AppGestorTecnologia.Services;

public sealed class SessionState
{
	public string? Token { get; private set; }

	public ApiUser? User { get; private set; }

	public bool IsVendedor =>
		string.Equals(User?.Rol, "Vendedor", StringComparison.OrdinalIgnoreCase);

	public void Set(string token, ApiUser user)
	{
		Token = token;
		User = user;
	}

	public void Clear()
	{
		Token = null;
		User = null;
	}
}
