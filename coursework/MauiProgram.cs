using coursework.Services;
using Microsoft.Extensions.Logging;
using coursework.Data;

namespace coursework;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		string dbPath = Path.Combine(
			FileSystem.AppDataDirectory,
			"journal.db3"
				);

		builder.Services.AddSingleton(new JournalDatabase(dbPath));
		builder.Services.AddSingleton<JournalService>();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
			});

			
builder.Services.AddSingleton(
    new coursework.Data.JournalDatabase(dbPath)
);

		builder.Services.AddMauiBlazorWebView();

#if DEBUG
		builder.Services.AddBlazorWebViewDeveloperTools();
		builder.Logging.AddDebug();
#endif

		
		builder.Services.AddSingleton<coursework.Services.JournalService>();
		builder.Services.AddSingleton<SettingsService>();
		return builder.Build();
	}
}
