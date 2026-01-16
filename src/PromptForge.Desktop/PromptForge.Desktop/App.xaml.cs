
using System;
using System.IO;
using System.Windows;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using PromptForge.Infrastructure;
using PromptForge.Infrastructure.Repositories;
using PromptForge.Infrastructure.Embeddings;
using PromptForge.Infrastructure.Services;
using PromptForge.Core;

namespace PromptForge.Desktop;

public partial class App : Application
{
	public static ServiceProvider ServiceProvider { get; private set; } = null!;
	private IServiceScope? _appScope;

	protected override void OnStartup(StartupEventArgs e)
	{
		try
		{
			var services = new ServiceCollection();

			// Logging
			services.AddLogging(config =>
			{
				config.AddConsole();
				config.AddDebug();
			});

			// DbContext (SQLite, local file)
			services.AddDbContext<PromptForgeDbContext>(options =>
				options.UseSqlite("Data Source=promptforge.db"));

			// Repositories
			services.AddScoped<OptionRepository>();
			services.AddScoped<PromptRepository>();
			services.AddScoped<TemplateRepository>();
			services.AddScoped<EmbeddingRepository>();

			// Services
			services.AddSingleton<IEmbeddingService, DefaultEmbeddingService>();
			services.AddScoped<IOptionSuggestionService, OptionSuggestionService>();
			services.AddSingleton<IOllamaClient, OllamaClient>();

			// ViewModels and Views
			services.AddScoped<OptionsLibraryViewModel>();
			services.AddScoped<PromptEditorViewModel>();
			services.AddScoped<LivePreviewViewModel>();
			services.AddScoped<MainWindowViewModel>();
			services.AddTransient<MainWindow>();

			// Build ServiceProvider
			ServiceProvider = services.BuildServiceProvider();

			// Run DB initialization with diagnostics
			using (var scope = ServiceProvider.CreateScope())
			{
				var logger = scope.ServiceProvider.GetRequiredService<ILogger<App>>();
				logger.LogInformation("PromptForge starting. CWD={Cwd}", Environment.CurrentDirectory);

				var db = scope.ServiceProvider.GetRequiredService<PromptForgeDbContext>();
				var cs = db.Database.GetDbConnection().ConnectionString;
				var builder = new SqliteConnectionStringBuilder(cs);
				var dataSource = builder.DataSource;
				var dbPath = Path.IsPathRooted(dataSource) ? dataSource : Path.GetFullPath(Path.Combine(Environment.CurrentDirectory, dataSource));
				logger.LogInformation("SQLite database path: {DbPath}", dbPath);

				logger.LogInformation("Running DbInitializer...");
				DbInitializer.Initialize(db);
				DbInitializer.LogDiagnostics(db, logger);
				logger.LogInformation("DbInitializer complete.");
			}

			// Create and show MainWindow via DI
			_appScope = ServiceProvider.CreateScope();
			MainWindow = _appScope.ServiceProvider.GetRequiredService<MainWindow>();
			MainWindow.Show();

			// Don't call base.OnStartup() when using manual window creation
		}
		catch (Exception ex)
		{
			MessageBox.Show($"Error during startup:\n\n{ex.Message}\n\nStack trace:\n{ex.StackTrace}", 
				"Startup Error", MessageBoxButton.OK, MessageBoxImage.Error);
			Shutdown(1);
		}
	}

	protected override void OnExit(ExitEventArgs e)
	{
		_appScope?.Dispose();
		ServiceProvider.Dispose();
		base.OnExit(e);
	}
}

