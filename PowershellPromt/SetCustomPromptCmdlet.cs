using PowershellPromt.Formatters;
using PowershellPromt.Resolvers;
using System.Management.Automation;
using System.Text;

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

[Cmdlet(VerbsLifecycle.Invoke, "CSharpPrompt")]
public class SetCSharpPromptCmdlet : PSCmdlet
{
    protected override void ProcessRecord()
    {
        var state = StateResolver.GetState(this);
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        WriteFirstLeftLine(state);
        Console.WriteLine();
        WriteSecondLine(state);
        Console.ResetColor();
        WriteObject(" ");
    }

    private void WriteFirstLeftLine(PromptState state)
    {
        var formattedDir = DirectoryFormatter.FormatDirectoryName(state);
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("╭─[");

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write(state.UserName);

        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write("@");

        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write(state.MachineName);

        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("]-[");

        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write(formattedDir);

        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("]");
    }

    private void WriteSecondLine(PromptState _)
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("╰─ ");
    }
}