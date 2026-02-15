using System.Globalization;
using System.Runtime.Versioning;
using AppGestorTecnologia.Models;
#if ANDROID
using Android.Content;
using Android.OS;
using Android.Provider;
#endif

namespace AppGestorTecnologia.Services;

public static class TicketPdfService
{
	public static async Task<string> SaveAsync(VentaTicket ticket)
	{
		var folder = Path.Combine(FileSystem.AppDataDirectory, "tickets");
		Directory.CreateDirectory(folder);

		var fileName = $"ticket-{ticket.Folio}.pdf";
		var lines = BuildLines(ticket);
		var bytes = SimplePdfDocumentBuilder.BuildSinglePageTicket(lines);

#if ANDROID
		if (OperatingSystem.IsAndroidVersionAtLeast(29))
		{
			return await SaveInDownloadsOnAndroidAsync(fileName, bytes);
		}
#endif
		var filePath = Path.Combine(folder, fileName);
		await File.WriteAllBytesAsync(filePath, bytes);
		return filePath;
	}

	private static List<string> BuildLines(VentaTicket ticket)
	{
		var culture = CultureInfo.GetCultureInfo("es-MX");

		return
		[
			"GESTOR TECNOLOGIA - TICKET DE VENTA",
			"-----------------------------------------",
			$"Folio: {ticket.Folio}",
			$"Fecha: {ticket.Fecha:yyyy-MM-dd HH:mm:ss}",
			$"Vendedor: {ticket.Vendedor}",
			"-----------------------------------------",
			$"Producto: {ticket.Producto}",
			$"Marca: {ticket.Marca}",
			$"Cantidad: {ticket.Cantidad}",
			$"Precio unitario: {ticket.PrecioUnitario.ToString("C", culture)}",
			$"Total venta: {ticket.Total.ToString("C", culture)}",
			$"Stock antes: {ticket.StockAnterior}",
			$"Stock actual: {ticket.StockActual}",
			"-----------------------------------------",
			"Gracias por tu compra."
		];
	}

#if ANDROID
	[SupportedOSPlatform("android29.0")]
	private static async Task<string> SaveInDownloadsOnAndroidAsync(string fileName, byte[] bytes)
	{
		var resolver = Android.App.Application.Context.ContentResolver
			?? throw new InvalidOperationException("No se pudo obtener ContentResolver.");

		using var values = new ContentValues();
		values.Put(MediaStore.IMediaColumns.DisplayName, fileName);
		values.Put(MediaStore.IMediaColumns.MimeType, "application/pdf");
		values.Put(MediaStore.IMediaColumns.RelativePath, $"{Android.OS.Environment.DirectoryDownloads}/GestorTecnologia");
		values.Put(MediaStore.IMediaColumns.IsPending, 1);

		var uri = resolver.Insert(MediaStore.Downloads.ExternalContentUri, values)
			?? throw new InvalidOperationException("No se pudo crear archivo PDF en Descargas.");

		await using (var stream = resolver.OpenOutputStream(uri)
		                     ?? throw new InvalidOperationException("No se pudo abrir stream de salida para PDF."))
		{
			await stream.WriteAsync(bytes, 0, bytes.Length);
			await stream.FlushAsync();
		}

		values.Clear();
		values.Put(MediaStore.IMediaColumns.IsPending, 0);
		resolver.Update(uri, values, null, null);

		return uri.ToString() ?? fileName;
	}
#endif
}
