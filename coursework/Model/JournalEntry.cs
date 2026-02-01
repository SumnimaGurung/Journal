using SQLite;

namespace coursework.Models;

public class JournalEntry
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed(Unique = true)]
    public DateTime EntryDate { get; set; } 

    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;

    public string PrimaryMood { get; set; } = string.Empty;
    public string? SecondaryMood1 { get; set; }
    public string? SecondaryMood2 { get; set; }

    public string Category { get; set; } = string.Empty;
    public string Tags { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}