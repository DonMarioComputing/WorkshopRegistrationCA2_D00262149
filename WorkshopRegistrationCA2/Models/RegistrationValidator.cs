using System.Globalization;
using System.Text.RegularExpressions;

namespace WorkshopRegistrationCA2.Models;

//validation is separate from the page so it can be unit tested
public static class RegistrationValidator
{
    public const int MinimumAge = 16;
    public const int MaximumAge = 110;
    public const int MinimumNameLength = 2;
    public const int MaximumNameLength = 40;

    //one source of workshop options for both, form and validation
    public static IReadOnlyList<string> Workshops { get; } = Array.AsReadOnly(new[]
    {
        "Web Development", "C# Fundamentals", "Database Basics",
        "Cloud Foundation", "Database Administration", "Algorithms"
    });

    public static List<string> Validate(string? firstName, string? ageText, string? workshop)
    {
        var errors = new List<string>();
        string name = firstName?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(name))
            errors.Add("Please enter your first name.");
        else if (name.Length < MinimumNameLength ||
                 name.Length > MaximumNameLength)
        {
            errors.Add($"Your first name must be between " +
                $"{MinimumNameLength} and {MaximumNameLength} characters.");
        }

        // Use a regular expression to reject numbers and invalid special characters
        //(Reference: https://learn.microsoft.com/en-us/dotnet/api/system.text.regularexpressions.regex.ismatch?view=net-11.0)
        else if (!Regex.IsMatch(name, @"^[\p{L}][\p{L} '\-]*$"))
            errors.Add("Use letters, spaces, apostrophes or hyphens in your name.");

        if (string.IsNullOrWhiteSpace(ageText))
            errors.Add("Please enter your age.");
        else if (!int.TryParse(ageText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int age)
                 || age < MinimumAge || age > MaximumAge)
            errors.Add("Age must be a whole number between 16 and 110.");

        if (string.IsNullOrWhiteSpace(workshop))
            errors.Add("Please choose a workshop.");
        else if (!Workshops.Contains(workshop))
            errors.Add("Please select one of the available workshops.");

        return errors;
    }
}
