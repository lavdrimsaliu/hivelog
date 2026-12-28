using System.Text;

namespace HiveLog.Core.Services;

public static class SafeFile
{
    /// <summary>
    /// Writes to a temporary file first and then swaps it in. If the disk is full or the
    /// computer stops half way, the old file is still complete.
    /// </summary>
    public static void WriteAllText(string path, string content)
    {
        var temporaryPath = path + ".tmp";
        try
        {
            // With byte order mark, so Excel shows letters like Š correctly.
            File.WriteAllText(temporaryPath, content, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
            File.Move(temporaryPath, path, overwrite: true);
        }
        finally
        {
            File.Delete(temporaryPath); // Does nothing when the move succeeded.
        }
    }
}
