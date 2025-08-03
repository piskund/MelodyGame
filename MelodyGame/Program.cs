using MelodyGame.Configuration;
using MelodyGame.Presenters;
using MelodyGame.Services;

namespace MelodyGame;

/// <summary>
/// Современная точка входа с DI и конфигурацией
/// </summary>
static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        
        // Создаем Host с DI
        var host = CreateHost();
        
        // Получаем главную форму из DI
        var mainForm = host.Services.GetRequiredService<Form1>();
        
        Application.Run(mainForm);
    }

    private static IHost CreateHost()
    {
        return Host.CreateDefaultBuilder()
            .ConfigureAppConfiguration((context, config) =>
            {
                config.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
            })
            .ConfigureServices((context, services) =>
            {
                // Конфигурация
                services.Configure<AppSettings>(context.Configuration.GetSection("AppSettings"));
                
                // Сервисы
                services.AddSingleton<IAudioService, AudioService>();
                services.AddSingleton<IMusicLibraryService, MusicLibraryService>();
                
                // Презентер и представление
                services.AddSingleton<Form1>();
                services.AddSingleton<MelodyGamePresenter>(provider =>
                {
                    var form = provider.GetRequiredService<Form1>();
                    var audioService = provider.GetRequiredService<IAudioService>();
                    var libraryService = provider.GetRequiredService<IMusicLibraryService>();
                    var logger = provider.GetRequiredService<ILogger<MelodyGamePresenter>>();
                    return new MelodyGamePresenter(form, audioService, libraryService, logger);
                });
                
                // Логирование
                services.AddLogging(builder =>
                {
                    builder.AddConsole();
                    builder.AddDebug();
                });
            })
            .UseConsoleLifetime()
            .Build();
    }
}