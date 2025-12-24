using Microsoft.Extensions.Logging;
using RoomSharp.Abstraction;
using RoomSharp.Attributes;
using RoomSharp.Core;
using TodoSample.Data.Daos;

namespace TodoSample.Data.Database;

[Database(Version = 1, Entities = [typeof(TodoDatabase)])]
public abstract class TodoDatabase(
    IDatabaseProvider provider,
    ILogger logger
) : RoomDatabase(provider, logger)
{
    public abstract ITodoDao TodoDao { get; }
}