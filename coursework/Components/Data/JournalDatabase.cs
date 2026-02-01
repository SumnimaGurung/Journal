using SQLite;
using coursework.Models;

namespace coursework.Data;

public class JournalDatabase
{
    private readonly SQLiteConnection _database;

    public JournalDatabase(string dbPath)
    {
        _database = new SQLiteConnection(dbPath);
        _database.CreateTable<JournalEntry>();
    }

    // ---------------------------
    // ENTRY CRUD
    // ---------------------------

    public JournalEntry? GetTodayEntry()
    {
        return _database
            .Table<JournalEntry>()
            .FirstOrDefault(e => e.EntryDate == DateTime.Today);
    }

    public void SaveEntry(JournalEntry entry)
    {
        var existing = GetTodayEntry();

        if (existing != null)
        {
            existing.Title = entry.Title;
            existing.Content = entry.Content;
            existing.PrimaryMood = entry.PrimaryMood;
            existing.SecondaryMood1 = entry.SecondaryMood1;
            existing.SecondaryMood2 = entry.SecondaryMood2;
            existing.Category = entry.Category;
            existing.Tags = entry.Tags;
            existing.UpdatedAt = DateTime.Now;

            _database.Update(existing);
        }
        else
        {
            entry.EntryDate = DateTime.Today;
            entry.CreatedAt = DateTime.Now;
            entry.UpdatedAt = DateTime.Now;

            _database.Insert(entry);
        }
    }

    public void DeleteEntry(JournalEntry entry)
    {
        _database.Delete(entry);
    }

    // ---------------------------
    // HOME & DASHBOARD
    // ---------------------------

    public List<JournalEntry> GetRecentEntries(int count)
    {
        return _database
            .Table<JournalEntry>()
            .OrderByDescending(e => e.EntryDate)
            .Take(count)
            .ToList();
    }

    public int GetTotalEntryCount()
    {
        return _database
            .Table<JournalEntry>()
            .Count();
    }

    // ---------------------------
    // CALENDAR
    // ---------------------------

    public List<DateTime> GetAllEntryDates()
    {
        return _database
            .Table<JournalEntry>()
            .Select(e => e.EntryDate)
            .ToList();
    }

    // ---------------------------
    // ANALYTICS
    // ---------------------------

    public List<JournalEntry> GetAllEntries()
    {
        return _database
            .Table<JournalEntry>()
            .OrderByDescending(e => e.EntryDate)
            .ToList();
    }

    public string GetMostFrequentMood()
    {
        var result = _database
            .Table<JournalEntry>()
            .GroupBy(e => e.PrimaryMood)
            .Select(g => new
            {
                Mood = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(x => x.Count)
            .FirstOrDefault();

        return result?.Mood ?? "-";
    }

    public int GetCurrentStreak()
    {
        var dates = _database
            .Table<JournalEntry>()
            .OrderByDescending(e => e.EntryDate)
            .Select(e => e.EntryDate)
            .ToList();

        int streak = 0;
        DateTime expectedDate = DateTime.Today;

        foreach (var date in dates)
        {
            if (date == expectedDate)
            {
                streak++;
                expectedDate = expectedDate.AddDays(-1);
            }
            else
            {
                break;
            }
        }

        return streak;
    }
}