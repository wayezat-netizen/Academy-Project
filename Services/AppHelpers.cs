namespace ZamZamAcademy.Services;

public static class AppHelpers
{
    public static bool Same(string? value, string expected)
        => string.Equals(value?.Trim(), expected, StringComparison.OrdinalIgnoreCase);

    public static bool Contains(string? value, string term)
        => !string.IsNullOrWhiteSpace(value)
        && value.Contains(term, StringComparison.OrdinalIgnoreCase);

    public static string Display(string? value, string fallback = "Not specified")
        => string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();

    public static bool IsQuranCourse(string? courseType, string? courseName = null)
    {
        if (Same(courseType, AppConstants.Quran)) return true;
        if (Same(courseType, AppConstants.Academic)) return false;

        var text = $"{courseType} {courseName}".ToLowerInvariant();
        return text.Contains("quran")
            || text.Contains("tajweed")
            || text.Contains("hifz")
            || text.Contains("tafseer")
            || text.Contains("qirat")
            || text.Contains("islamic");
    }

    public static bool IsAcademicCourse(string? courseType, string? courseName = null)
        => !IsQuranCourse(courseType, courseName);

    public static string NormalizeCourseType(string? courseType, string? courseName = null)
        => IsQuranCourse(courseType, courseName) ? AppConstants.Quran : AppConstants.Academic;

    public static bool MatchesDateFilter(DateTime date, string filter)
    {
        var local = date.ToLocalTime();
        return filter switch
        {
            "Today" => local.Date == DateTime.Today,
            "Week" => local.Date >= DateTime.Today.AddDays(-7),
            "Month" => local.Month == DateTime.Today.Month && local.Year == DateTime.Today.Year,
            _ => true
        };
    }

    public static string FormatLocal(DateTime date)
        => date.ToLocalTime().ToString("dd MMM yyyy, hh:mm tt");

    public static string TimeAgo(DateTime date)
    {
        var span = DateTime.UtcNow - date.ToUniversalTime();
        if (span.TotalMinutes < 1) return "just now";
        if (span.TotalMinutes < 60) return $"{(int)span.TotalMinutes}m ago";
        if (span.TotalHours < 24) return $"{(int)span.TotalHours}h ago";
        if (span.TotalDays < 30) return $"{(int)span.TotalDays}d ago";
        return date.ToLocalTime().ToString("dd MMM");
    }

    public static string WhatsAppUrl(string? code, string? number, string message)
    {
        var raw = $"{code}{number}"
            .Replace("+", "")
            .Replace(" ", "")
            .Replace("-", "")
            .Replace("(", "")
            .Replace(")", "");

        var text = Uri.EscapeDataString(message);
        return string.IsNullOrWhiteSpace(raw) ? "#" : $"https://wa.me/{raw}?text={text}";
    }
}
