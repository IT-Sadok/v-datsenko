using ConsoleLibrary.Core.Logger;
using ConsoleLibrary.Core.Repositories;
using ConsoleLibrary.Core.Services;
using ConsoleLibrary.Core.Storages;
using ConsoleLibrary.UI;
using Microsoft.Extensions.DependencyInjection;

namespace ConsoleLibrary;

class Program
{
    static async Task Main(string[] args)
    {
        var services = new ServiceCollection();
        RegisterDependencies(services);
        
        var serviceProvider = services.BuildServiceProvider();

        var application = serviceProvider.GetRequiredService<LibraryApplication>();
        await application.RunAsync();
    }
    
    static void RegisterDependencies(ServiceCollection services)
    {
        services.AddSingleton<IBookStorage, JsonFileBookStorage>();
        services.AddSingleton<IBookRepository, JsonBookRepository>();
        services.AddSingleton<LibraryService>();
        services.AddSingleton<ILogger, FileLogger>();
        services.AddSingleton<Menu>();
        services.AddSingleton<LibraryApplication>();
    }
}