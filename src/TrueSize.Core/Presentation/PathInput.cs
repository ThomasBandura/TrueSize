namespace TrueSize.Core.Presentation;

/// <summary>Cleans up a path typed or pasted by the user.</summary>
public static class PathInput
{
    /// <summary>
    /// Removes surrounding blanks and quotes. "C:" becomes "C:\": Windows would otherwise resolve it to the current
    /// directory of that drive.
    /// </summary>
    public static string Normalize(string input)
    {
        string path = input.Trim().Trim('"').Trim();
        return path.Length == 2 && char.IsAsciiLetter(path[0]) && path[1] == ':' ? path + "\\" : path;
    }
}
