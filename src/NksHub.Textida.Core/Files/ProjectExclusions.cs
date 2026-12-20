namespace NksHub.Textida.Core.Files;

/// <summary>Exact paths excluded from a project. No pattern expansion, even for names containing brackets or asterisks.</summary>
public sealed class ProjectExclusions
{
    private readonly HashSet<string> _paths;

    public static ProjectExclusions None { get; } = new([]);

    public ProjectExclusions(IEnumerable<string> paths) =>
        _paths = new(paths, OperatingSystem.IsLinux() ? StringComparer.Ordinal : StringComparer.OrdinalIgnoreCase);

    public bool IsEmpty => _paths.Count == 0;
    public bool Contains(string path) => _paths.Contains(path);

    /// <summary>For a recent or open file, or when starting a walk below an excluded folder.</summary>
    public bool Hides(string? path)
    {
        if (IsEmpty || path is null || !Path.IsPathFullyQualified(path)) return false;
        for (string? p = Path.TrimEndingDirectorySeparator(path); !string.IsNullOrEmpty(p); p = Path.GetDirectoryName(p))
            if (Contains(p)) return true;
        return false;
    }
}
