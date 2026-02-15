using AppGestorTecnologia.Pages;
using AppGestorTecnologia.Services;
using Microsoft.Extensions.Logging;

namespace AppGestorTecnologia;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		builder.Services.AddSingleton(new HttpClient
		{
			BaseAddress = new Uri("https://apiventas-zq0n.onrender.com/")
		});
		builder.Services.AddSingleton<SessionState>();
		builder.Services.AddSingleton<ApiService>();
		builder.Services.AddTransient<LoginPage>();
		builder.Services.AddTransient<ProductosPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
