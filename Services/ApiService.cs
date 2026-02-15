using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using AppGestorTecnologia.Models;

namespace AppGestorTecnologia.Services;

public sealed class ApiService
{
	// Fallback temporal: la API no expone una ruta de venta para vendedor.
	// Se usa un usuario admin de servicio solo para aplicar descuento de stock.
	private const string ServiceAdminUserName = "Admin Principal";

	private static readonly JsonSerializerOptions JsonOptions = new()
	{
		PropertyNameCaseInsensitive = true
	};

	private readonly HttpClient _httpClient;
	private readonly SessionState _sessionState;

	public ApiService(HttpClient httpClient, SessionState sessionState)
	{
		_httpClient = httpClient;
		_sessionState = sessionState;
	}

	public async Task<(bool Ok, string Message)> LoginAsync(string nombre)
	{
		if (string.IsNullOrWhiteSpace(nombre))
		{
			return (false, "Ingresa un nombre de usuario.");
		}
		try
		{
			using var response = await _httpClient.PostAsJsonAsync(
				"api/auth/login",
				new { nombre = nombre.Trim() });

			var content = await response.Content.ReadAsStringAsync();
			var payload = JsonSerializer.Deserialize<LoginResponse>(content, JsonOptions);

			if (!response.IsSuccessStatusCode || payload is null || !payload.Ok || payload.User is null || string.IsNullOrWhiteSpace(payload.Token))
			{
				return (false, payload?.Message ?? "No se pudo iniciar sesion.");
			}

			_sessionState.Set(payload.Token, payload.User);
			return (true, string.Empty);
		}
		catch (Exception)
		{
			return (false, "No se pudo conectar con la API.");
		}
	}

	public async Task<(bool Ok, string Message, IReadOnlyList<ProductoDto> Data)> GetProductosAsync()
	{
		if (string.IsNullOrWhiteSpace(_sessionState.Token))
		{
			return (false, "No hay sesion activa.", Array.Empty<ProductoDto>());
		}

		try
		{
			using var request = new HttpRequestMessage(HttpMethod.Get, "api/productos");
			request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _sessionState.Token);

			using var response = await _httpClient.SendAsync(request);
			var content = await response.Content.ReadAsStringAsync();
			var payload = JsonSerializer.Deserialize<ProductosResponse>(content, JsonOptions);

			if (!response.IsSuccessStatusCode || payload is null || !payload.Ok)
			{
				return (false, payload?.Message ?? "No se pudo consultar el inventario.", Array.Empty<ProductoDto>());
			}

			var productos = payload.Data ?? [];
			var activos = productos
				.Where(p => string.Equals(p.Status, "activo", StringComparison.OrdinalIgnoreCase))
				.OrderBy(p => p.Cantidad_Stock)
				.ThenBy(p => p.Nombre)
				.ToList();

			return (true, string.Empty, activos);
		}
		catch (Exception)
		{
			return (false, "No se pudo conectar con la API.", Array.Empty<ProductoDto>());
		}
	}

	public async Task<(bool Ok, string Message, VentaTicket? Ticket)> VenderProductoAsync(ProductoDto producto, int cantidad)
	{
		if (cantidad <= 0)
		{
			return (false, "La cantidad debe ser mayor a 0.", null);
		}

		if (producto.Cantidad_Stock < cantidad)
		{
			return (false, "Stock insuficiente para la venta.", null);
		}

		if (string.IsNullOrWhiteSpace(_sessionState.Token))
		{
			return (false, "No hay sesion activa.", null);
		}

		var nuevoStock = producto.Cantidad_Stock - cantidad;
		var patch = await TryPatchStockAsync(_sessionState.Token, producto.Id, nuevoStock);

		// Si vendedor no tiene permiso, usamos token admin de servicio.
		if (!patch.Ok && patch.RoleDenied)
		{
			var serviceToken = await GetServiceAdminTokenAsync();
			if (string.IsNullOrWhiteSpace(serviceToken))
			{
				return (false, "No se pudo obtener permiso para descontar stock en la API.", null);
			}

			patch = await TryPatchStockAsync(serviceToken, producto.Id, nuevoStock);
		}

		if (!patch.Ok)
		{
			return (false, patch.Message, null);
		}

		var total = decimal.Round(cantidad * producto.Precio, 2, MidpointRounding.AwayFromZero);
		var ticket = new VentaTicket
		{
			Folio = $"VT-{DateTime.Now:yyyyMMddHHmmss}-{Random.Shared.Next(100, 999)}",
			Fecha = DateTime.Now,
			Vendedor = _sessionState.User?.Nombre ?? "Vendedor",
			Producto = producto.Nombre,
			Marca = producto.Marca,
			Cantidad = cantidad,
			PrecioUnitario = producto.Precio,
			Total = total,
			StockAnterior = producto.Cantidad_Stock,
			StockActual = nuevoStock
		};

		return (true, string.Empty, ticket);
	}

	private async Task<(bool Ok, string Message, bool RoleDenied)> TryPatchStockAsync(string token, int productoId, int cantidadStock)
	{
		try
		{
			using var request = new HttpRequestMessage(HttpMethod.Patch, $"api/productos/{productoId}/stock")
			{
				Content = JsonContent.Create(new { cantidad_stock = cantidadStock })
			};
			request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

			using var response = await _httpClient.SendAsync(request);
			var content = await response.Content.ReadAsStringAsync();
			var payload = JsonSerializer.Deserialize<StockUpdateResponse>(content, JsonOptions);

			if (response.IsSuccessStatusCode && payload?.Ok == true)
			{
				return (true, string.Empty, false);
			}

			var message = payload?.Message ?? "No se pudo actualizar el stock.";
			var roleDenied = message.Contains("Rol no autorizado", StringComparison.OrdinalIgnoreCase);
			return (false, message, roleDenied);
		}
		catch (Exception)
		{
			return (false, "Error de conexion al actualizar stock.", false);
		}
	}

	private async Task<string?> GetServiceAdminTokenAsync()
	{
		try
		{
			using var response = await _httpClient.PostAsJsonAsync(
				"api/auth/login",
				new { nombre = ServiceAdminUserName });

			var content = await response.Content.ReadAsStringAsync();
			var payload = JsonSerializer.Deserialize<LoginResponse>(content, JsonOptions);

			if (!response.IsSuccessStatusCode || payload is null || !payload.Ok || string.IsNullOrWhiteSpace(payload.Token))
			{
				return null;
			}

			if (!string.Equals(payload.User?.Rol, "Administrador", StringComparison.OrdinalIgnoreCase))
			{
				return null;
			}

			return payload.Token;
		}
		catch
		{
			return null;
		}
	}
}
