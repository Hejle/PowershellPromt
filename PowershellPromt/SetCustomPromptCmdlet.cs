using PowershellPromt.Formatters;
using PowershellPromt.Resolvers;
using System.Management.Automation;

namespace PowershellPromt;
/// <summary>
/// Import-Module C:\src\PowershellPromt\PowershellPromt\bin\Release\net9.0\PowershellPromt.psd1
/// Set-CustomPrompt
/// </summary>
[Cmdlet(VerbsCommon.Set, "CustomPrompt")]
public class SetCustomPromptCmdlet : PSCmdlet
{
    private readonly PsStyles PsStyles;

    public SetCustomPromptCmdlet()
    {
        PsStyles = PsStyleResolver.GetPSStyle(this.Host);
    }

    protected override void ProcessRecord()
    {
        var state = StateResolver.GetState(this);

        // Use $PSStyle so colors are fast and cross-platform in PS7+
        var script = $@"
        function global:prompt {{
            $line1 = ""{GetFirstLeftLine(state)}""
            $line2 = ""{GetSecondLine(state)}""

            Write-Host $line1
            Write-Host -NoNewline $line2
            return ' '  # keep cursor position
        }}
        ";
        this.InvokeCommand.InvokeScript(script);
    }

    private string GetFirstLeftLine(PromptState state)
    {
        var formattedDir = DirectoryFormatter.FormatDirectoryName(state);
        return $"{PsStyles.White}╭─[{PsStyles.Yellow}{state.UserName}" +
            $"{PsStyles.Red}@" +
            $"{PsStyles.Green}{state.MachineName}" +
            $"{PsStyles.White}]-[" +
            $"{PsStyles.Red}{formattedDir}" +
            $"{PsStyles.White}]" +
            $"{PsStyles.Reset}";
    }

    private string GetSecondLine(PromptState _)
    {
        return $"{PsStyles.White}╰─ " +
            $"{PsStyles.Reset}";
    }
}
