using System.Globalization;
using AppGestorTecnologia.Models;
using AppGestorTecnologia.Services;

namespace AppGestorTecnologia.Pages;

public partial class TicketPage : ContentPage
{
	private readonly VentaTicket _ticket;

	public TicketPage(VentaTicket ticket)
	{
		InitializeComponent();
		_ticket = ticket;
		LoadTicket();
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		TicketCard.Opacity = 0;
		TicketCard.TranslationY = 24;
		await Task.WhenAll(
			TicketCard.FadeToAsync(1, 450, Easing.CubicOut),
			TicketCard.TranslateToAsync(0, 0, 450, Easing.CubicOut));
	}

	private void LoadTicket()
	{
		var mx = CultureInfo.GetCultureInfo("es-MX");

		FolioLabel.Text = $"Folio: {_ticket.Folio}";
		FechaLabel.Text = $"Fecha: {_ticket.Fecha:yyyy-MM-dd HH:mm:ss}";
		VendedorLabel.Text = $"Vendedor: {_ticket.Vendedor}";
		ProductoLabel.Text = _ticket.Producto;
		MarcaValueLabel.Text = _ticket.Marca;
		CantidadValueLabel.Text = _ticket.Cantidad.ToString();
		PrecioValueLabel.Text = _ticket.PrecioUnitario.ToString("C", mx);
		TotalLabel.Text = _ticket.Total.ToString("C", mx);
		StockLabel.Text = $"Stock antes: {_ticket.StockAnterior}  |  Stock actual: {_ticket.StockActual}";
	}

	private async void OnGuardarPdfClicked(object? sender, EventArgs e)
	{
		try
		{
			GuardarPdfButton.IsEnabled = false;
			EstadoLabel.Text = "Generando PDF...";

			await TicketPdfService.SaveAsync(_ticket);
			EstadoLabel.Text = "PDF guardado en Descargas/GestorTecnologia.";
			await DisplayAlertAsync("PDF guardado", "El ticket se guardo en Descargas/GestorTecnologia.", "OK");
		}
		catch (Exception ex)
		{
			EstadoLabel.Text = "No se pudo generar el PDF.";
			await DisplayAlertAsync("Error", ex.Message, "OK");
		}
		finally
		{
			GuardarPdfButton.IsEnabled = true;
		}
	}

	private async void OnNuevaVentaClicked(object? sender, EventArgs e)
	{
		await Navigation.PopAsync();
	}
}
