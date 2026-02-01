namespace coursework.Services;

public class SettingsService
{
    // Appearance
    public string Theme { get; set; } = "Light";

    // Security
    public bool PinEnabled { get; set; } = false;

    // Profile
    public string DisplayName { get; set; } = "User";

    // Categories
    public List<string> Categories { get; set; } = new()
    {
        "Happy",
        "Sad",
        "Work",
        "Study"
    };
}