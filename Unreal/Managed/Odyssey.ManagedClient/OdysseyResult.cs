namespace Odyssey.ManagedClient;

public sealed record OdysseyResult(int ExitCode, string Output, string Error, bool Truncated)
{
    public bool Success => ExitCode == 0;
    public string DisplayText => Output + (string.IsNullOrEmpty(Error) ? "" : "\n" + Error)
        + (Truncated ? "\nOutput was truncated. Use a filter or a smaller result limit." : "");
}
