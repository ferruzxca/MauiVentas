using System.Collections.ObjectModel;
using System.Globalization;
using AppGestorTecnologia.Models;
using AppGestorTecnologia.Services;
using Microsoft.Extensions.DependencyInjection;

namespace AppGestorTecnologia.Pages;

public partial class ProductosPage : ContentPage
{
	private readonly ApiService _apiService;
	private readonly SessionState _sessionState;
	private readonly IServiceProvider _services;
	private readonly ObservableCollection<ProductoDto> _productos = [];
	private bool _loaded;
	private bool _animated;
	private ProductoDto? _selectedProducto;
	private int _ventasDelDia;
	private decimal _totalVendido;

	public ProductosPage(ApiService apiService, SessionState sessionState, IServiceProvider services)
	{
		InitializeComponent();
		_apiService = apiService;
		_sessionState = sessionState;
		_services = services;
		ProductosCollection.ItemsSource = _productos;
		ResetSeleccion();
		UpdateResumen();
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();

		UsuarioLabel.Text = $"Usuario: {_sessionState.User?.Nombre} ({_sessionState.User?.Rol})";

		if (!_animated)
		{
			_animated = true;
			await Task.WhenAll(
				AnimateCard(HeaderCard, 420),
				AnimateCard(SellCard, 520));
		}

		if (_loaded)
		{
			return;
		}

		_loaded = true;
		await LoadProductosAsync();
	}

	private async void OnActualizarClicked(object? sender, EventArgs e)
	{
		await LoadProductosAsync();
	}

	private async void OnListRefreshing(object? sender, EventArgs e)
	{
		await LoadProductosAsync();
		if (sender is RefreshView refreshView)
		{
			refreshView.IsRefreshing = false;
		}
	}

	private void OnProductoSelected(object? sender, SelectionChangedEventArgs e)
	{
		_selectedProducto = e.CurrentSelection.FirstOrDefault() as ProductoDto;
		ApplySelection();
	}

	private void OnCantidadChanged(object? sender, ValueChangedEventArgs e)
	{
		CantidadValueLabel.Text = ((int)e.NewValue).ToString();
		UpdateTotalPreview();
	}

	private async void OnVenderClicked(object? sender, EventArgs e)
	{
		MensajeLabel.Text = string.Empty;
		if (_selectedProducto is null)
		{
			MensajeLabel.Text = "Selecciona un producto para vender.";
			return;
		}

		var cantidad = (int)CantidadStepper.Value;
		if (cantidad <= 0)
		{
			MensajeLabel.Text = "La cantidad debe ser mayor a cero.";
			return;
		}

		VenderButton.IsEnabled = false;
		VenderButton.Text = "Procesando venta...";

		var (ok, message, ticket) = await _apiService.VenderProductoAsync(_selectedProducto, cantidad);
		if (!ok || ticket is null)
		{
			MensajeLabel.TextColor = Color.FromArgb("#FFAAC1");
			MensajeLabel.Text = message;
			VenderButton.Text = "Vender y generar ticket";
			ApplySelection();
			return;
		}

		_ventasDelDia += cantidad;
		_totalVendido += ticket.Total;
		UpdateResumen();

		MensajeLabel.TextColor = Color.FromArgb("#93F5C4");
		MensajeLabel.Text = $"Venta registrada. Folio {ticket.Folio}.";

		await LoadProductosAsync();
		await Navigation.PushAsync(new TicketPage(ticket));
		VenderButton.Text = "Vender y generar ticket";
		ApplySelection();
	}

	private void OnCerrarSesionClicked(object? sender, EventArgs e)
	{
		_sessionState.Clear();
		var loginPage = _services.GetRequiredService<LoginPage>();
		Application.Current!.Windows[0].Page = new NavigationPage(loginPage);
	}

	private async Task LoadProductosAsync()
	{
		var (ok, message, data) = await _apiService.GetProductosAsync();
		if (!ok)
		{
			MensajeLabel.TextColor = Color.FromArgb("#FFAAC1");
			MensajeLabel.Text = message;
			return;
		}

		_productos.Clear();
		foreach (var item in data)
		{
			_productos.Add(item);
		}

		ProductosCollection.SelectedItem = null;
		_selectedProducto = null;
		ResetSeleccion();
	}

	private void UpdateResumen()
	{
		var mx = CultureInfo.GetCultureInfo("es-MX");
		VentasHoyLabel.Text = _ventasDelDia.ToString();
		TotalHoyLabel.Text = _totalVendido.ToString("C", mx);
	}

	private void ApplySelection()
	{
		if (_selectedProducto is null)
		{
			ResetSeleccion();
			return;
		}

		ProductoSeleccionadoLabel.Text = $"{_selectedProducto.Nombre} - {_selectedProducto.Marca}";
		StockSeleccionadoLabel.Text = $"Stock disponible: {_selectedProducto.Cantidad_Stock}";
		CantidadStepper.Maximum = Math.Max(1, _selectedProducto.Cantidad_Stock);
		CantidadStepper.Value = Math.Min(CantidadStepper.Value, CantidadStepper.Maximum);
		CantidadValueLabel.Text = ((int)CantidadStepper.Value).ToString();

		var canSell = _selectedProducto.Cantidad_Stock > 0;
		VenderButton.IsEnabled = canSell;
		if (!canSell)
		{
			StockSeleccionadoLabel.Text = "Sin stock disponible para vender.";
		}

		UpdateTotalPreview();
	}

	private void UpdateTotalPreview()
	{
		if (_selectedProducto is null)
		{
			TotalVentaLabel.Text = "$0.00";
			return;
		}

		var cantidad = (int)CantidadStepper.Value;
		var total = decimal.Round(cantidad * _selectedProducto.Precio, 2, MidpointRounding.AwayFromZero);
		TotalVentaLabel.Text = total.ToString("C", CultureInfo.GetCultureInfo("es-MX"));
	}

	private void ResetSeleccion()
	{
		ProductoSeleccionadoLabel.Text = "Selecciona un producto de la lista.";
		StockSeleccionadoLabel.Text = "Stock disponible: -";
		CantidadStepper.Maximum = 1;
		CantidadStepper.Value = 1;
		CantidadValueLabel.Text = "1";
		TotalVentaLabel.Text = "$0.00";
		VenderButton.IsEnabled = false;
	}

	private static Task AnimateCard(VisualElement element, uint duration) =>
		Task.WhenAll(
			element.FadeToAsync(1, duration, Easing.CubicOut),
			element.TranslateToAsync(0, 0, duration, Easing.CubicOut));
}
