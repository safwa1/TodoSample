using RoomSharp.Attributes;

namespace TodoSample.Data.Models;

[Entity(TableName = "todos")]
public sealed record Todo
{
    [PrimaryKey(AutoGenerate = true)]
    public long Id { get; set; }

    public required string Title { get; set; }
    
    public string? Description { get; set; }
}