using PowershellPromt.Formatters;
using PowershellPromt.Resolvers;
using System.Management.Automation;
using System.Text;

namespace PowershellPromt;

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