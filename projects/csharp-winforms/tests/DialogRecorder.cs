using System.Collections.Generic;
using System.Windows.Forms;

// Only compiled into the separate test build. Capture messages without blocking the runner.
internal static class MessageBox
{
    public static readonly List<string> Messages = new List<string>();

    public static void Show(string text, params object[] options)
    {
        Messages.Add(text);
    }

    public static void Show(IWin32Window owner, string text, params object[] options)
    {
        Messages.Add(text);
    }
}
