using coursework.Data;
using coursework.Models;

namespace coursework.Services;

public class JournalService
{
    private readonly JournalDatabase _database;

    public JournalService(JournalDatabase database)
    {
        _database = database;
    }

    // ===== Feature 1: Today’s Entry =====
    public JournalEntry? GetTodayEntry()
        => _database.GetTodayEntry();

    public void SaveTodayEntry(JournalEntry entry)
    {
        _database.SaveEntry(entry);
    }

    // ===== Recent Entries (Home) =====
    public List<JournalEntry> GetRecentEntries(int count)
    {
        return _database.GetAllEntries()
                        .OrderByDescending(e => e.EntryDate)
                        .Take(count)
                        .ToList();
    }

    // ===== All Entries =====
    public List<JournalEntry> GetAllEntries()
        => _database.GetAllEntries();

    public List<DateTime> GetAllEntryDates()
        => _database.GetAllEntryDates();

    // ===== Feature 10: Analytics =====
    public int GetTotalEntryCount()
    {
        return _database.GetAllEntries().Count;
    }

    public int GetCurrentStreak()
    {
        var dates = _database.GetAllEntries()
                             .Select(e => e.EntryDate.Date)
                             .Distinct()
                             .OrderByDescending(d => d)
                             .ToList();

        int streak = 0;
        DateTime currentDay = DateTime.Today;

        foreach (var date in dates)
        {
            if (date == currentDay)
            {
                streak++;
                currentDay = currentDay.AddDays(-1);
            }
            else
            {
                break;
            }
        }

        return streak;
    }

    public string GetMostFrequentMood()
    {
        return _database.GetAllEntries()
                        .Where(e => !string.IsNullOrEmpty(e.PrimaryMood))
                        .GroupBy(e => e.PrimaryMood)
                        .OrderByDescending(g => g.Count())
                        .Select(g => g.Key)
                        .FirstOrDefault() ?? "-";
    }
}