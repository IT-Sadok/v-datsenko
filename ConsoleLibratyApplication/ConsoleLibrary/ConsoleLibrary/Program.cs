using ConsoleLibrary.Core.Logger;
using ConsoleLibrary.Core.Repositories;
using ConsoleLibrary.Core.Services;
using ConsoleLibrary.UI;
using Microsoft.Extensions.DependencyInjection;

namespace ConsoleLibrary;

class Program
{
    static void Main(string[] args)
    {
        var services = new ServiceCollection();
        RegisterDependencies(services);
        
        var serviceProvider = services.BuildServiceProvider();

        var application = serviceProvider.GetRequiredService<LibraryApplication>();
        application.Run();
    }
    
    static void RegisterDependencies(ServiceCollection services)
    {
        services.AddSingleton<IBookRepository, InMemoryBookRepository>();
        services.AddSingleton<LibraryService>();
        services.AddSingleton<ILogger, ConsoleLogger>();
        services.AddSingleton<Menu>();
        services.AddSingleton<LibraryApplication>();
    }
}