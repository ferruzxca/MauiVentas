using AppGestorTecnologia.Services;
using Microsoft.Extensions.DependencyInjection;

namespace AppGestorTecnologia.Pages;

public partial class LoginPage : ContentPage
{
	private readonly ApiService _apiService;
	private readonly SessionState _sessionState;
	private readonly IServiceProvider _services;
	private bool _hasAnimated;

	public LoginPage(ApiService apiService, SessionState sessionState, IServiceProvider services)
	{
		InitializeComponent();
		_apiService = apiService;
		_sessionState = sessionState;
		_services = services;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		if (_hasAnimated)
		{
			return;
		}

		_hasAnimated = true;
		await Task.WhenAll(
			AnimateCard(HeroCard, 420),
			AnimateCard(LoginCard, 520));
	}

	private async void OnIngresarClicked(object? sender, EventArgs e)
	{
		MensajeLabel.Text = string.Empty;
		SetLoadingState(true);

		var (ok, message) = await _apiService.LoginAsync(NombreEntry.Text ?? string.Empty);
		if (!ok)
		{
			MensajeLabel.Text = message;
			SetLoadingState(false);
			return;
		}

		if (!_sessionState.IsVendedor)
		{
			MensajeLabel.Text = "Acceso denegado. Esta app movil solo permite rol Vendedor.";
			_sessionState.Clear();
			SetLoadingState(false);
			return;
		}

		var productosPage = _services.GetRequiredService<ProductosPage>();
		Application.Current!.Windows[0].Page = new NavigationPage(productosPage);
	}

	private void SetLoadingState(bool isLoading)
	{
		IngresarButton.IsEnabled = !isLoading;
		NombreEntry.IsEnabled = !isLoading;
		LoadingIndicator.IsVisible = isLoading;
		LoadingIndicator.IsRunning = isLoading;
	}

	private static Task AnimateCard(VisualElement element, uint duration) =>
		Task.WhenAll(
			element.FadeToAsync(1, duration, Easing.CubicOut),
			element.TranslateToAsync(0, 0, duration, Easing.CubicOut));
}
