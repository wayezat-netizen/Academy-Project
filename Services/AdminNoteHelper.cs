namespace ZamZamAcademy.Services;

public static class AdminNoteHelper
{
    public static string GetValue(string? notes, string key, string fallback)
    {
        var prefix = $"[{key}:";
        var line = (notes ?? "")
            .Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .FirstOrDefault(l => l.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) && l.EndsWith("]"));

        return line is null ? fallback : line[prefix.Length..^1].Trim();
    }

    public static string SetValue(string? notes, string key, string? value)
    {
        var prefix = $"[{key}:";
        var lines = (notes ?? "")
            .Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Where(l => !l.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (!string.IsNullOrWhiteSpace(value))
            lines.Insert(0, $"[{key}: {value.Trim()}]");

        return string.Join("\n", lines);
    }
}
