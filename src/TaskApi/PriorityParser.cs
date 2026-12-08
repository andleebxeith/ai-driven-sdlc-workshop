namespace TaskApi;

public static class PriorityParser
{
    // null  -> default (Medium).
    // Anything else must be exactly Low, Medium or High (case-insensitive).
    // Numeric strings such as "1" or "5" are rejected on purpose:
    // Enum.TryParse would accept them.
    public static bool TryParse(string? value, out TaskPriority priority)
    {
        priority = TaskPriority.Medium;
        if (value is null) return true;

        var name = Enum.GetNames<TaskPriority>().FirstOrDefault(n =>
            string.Equals(n, value.Trim(), StringComparison.OrdinalIgnoreCase));
        if (name is null) return false;

        priority = Enum.Parse<TaskPriority>(name);
        return true;
    }
}
