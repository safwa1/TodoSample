using Microsoft.Extensions.Logging;
using RoomSharp.DependencyInjection;
using TodoSample.Data.Daos;
using TodoSample.Data.Database;
using TodoSample.Data.Models;

namespace TodoSample;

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
        
        builder.Services.AddRoomSharpDatabase<TodoDatabaseImpl>(context =>
        {
            var dbDir = FileSystem.AppDataDirectory;
            Directory.CreateDirectory(dbDir);
            var dbPath = Path.Combine(dbDir, "todo.db");

            context.UseSqlite(dbPath);
            context.Builder
                .SetVersion(1)
                .SetEntities(typeof(Todo));
        });

        builder.Services.AddRoomSharpDao<TodoDatabaseImpl, ITodoDao>(db => db.TodoDao);
        builder.Services.AddTransient<TodosViewModel>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
