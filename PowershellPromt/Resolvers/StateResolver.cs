using System;
using System.Collections.Generic;
using System.Linq;
using System.Management.Automation;
using System.Management.Automation.Host;
using System.Text;
using System.Threading.Tasks;

namespace PowershellPromt.Resolvers;


public record PromptState
{
    public required string UserName { get; set; }
    public required string MachineName { get; set; }
    public required PathInfo? CurrentPath { get; set; }
    public string RawPath => CurrentPath?.Path ?? Environment.CurrentDirectory;
    public required int ConsoleRowSize { get; set; }
    public required int ConsoleWidthSize { get; set; }
    public required DateTime CurentDate { get; set; }
}

public static class StateResolver
{
    public static PromptState GetState(PSCmdlet pSCmdlet)
    {
        return new PromptState
        {
            UserName = Environment.UserName,
            MachineName = Environment.MachineName,
            CurrentPath = pSCmdlet.SessionState?.Path?.CurrentLocation,
            ConsoleRowSize = pSCmdlet.Host?.UI?.RawUI?.CursorPosition.Y ?? Console.CursorTop,
            ConsoleWidthSize = pSCmdlet.Host?.UI?.RawUI?.WindowSize.Width ?? Console.WindowWidth,
            CurentDate = DateTime.Now
        };
    }
}
