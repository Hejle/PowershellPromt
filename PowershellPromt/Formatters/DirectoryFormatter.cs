using PowershellPromt.Resolvers;

namespace PowershellPromt.Formatters;

public static class DirectoryFormatter
{
    public static string FormatDirectoryName(PromptState state)
    {
        try
        {
            var currentDir = state.RawPath;
            var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            if (home == currentDir)
            {
                return "~";
            }
        }
        catch (Exception)
        {
            // ignore
        }
        return state.RawPath;
    }
}
