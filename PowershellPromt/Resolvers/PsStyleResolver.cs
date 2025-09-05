using System.Management.Automation;
using System.Management.Automation.Host;
using System.Management.Automation.Runspaces;
using System.Text.Json;

namespace PowershellPromt.Resolvers;

public record PsStyles
{
    public required string White { get; set; }
    public required string Yellow { get; set; }
    public required string Red { get; set; }
    public required string Green { get; set; }
    public required string Reset { get; set; }

}
public static class PsStyleResolver
{
    public static PsStyles GetPSStyle(PSHost pSHost)
    {
        // Try to resolve from $PSStyle in a child runspace that uses the current PSHost.
        try
        {
            using var runspace = RunspaceFactory.CreateRunspace(pSHost);
            runspace.Open();

            using var ps = PowerShell.Create(runspace);

            // Build everything in one go and return as JSON (fast, one round-trip).
            ps.AddScript(@"
                if ($PSStyle -ne $null) {
                    [pscustomobject]@{
                        White  = $PSStyle.Foreground.White
                        Yellow = $PSStyle.Foreground.Yellow
                        Red    = $PSStyle.Foreground.Red
                        Green  = $PSStyle.Foreground.Green
                        Reset  = $PSStyle.Reset
                    } | ConvertTo-Json -Compress
                } else {
                    $null
                }
            ");

            var results = ps.Invoke();
            if (ps.HadErrors) throw new InvalidOperationException("PowerShell reported errors resolving $PSStyle.");

            var json = results.Count > 0 ? results[0]?.BaseObject as string : null;
            if (!string.IsNullOrWhiteSpace(json))
            {
                var parsed = JsonSerializer.Deserialize<PsStyles>(json);
                if (parsed is not null) return parsed;
            }
        }
        catch
        {
            // Swallow and fall back to ANSI below.
        }

        // Fallback: hardcoded ANSI sequences (match what $PSStyle emits under the hood).
        return new PsStyles
        {
            White = "\u001b[37m",
            Yellow = "\u001b[33m",
            Red = "\u001b[31m",
            Green = "\u001b[32m",
            Reset = "\u001b[0m"
        };
    }
}
