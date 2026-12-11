using System;
using System.IO;

namespace KaminokoKeyViewer
{
    public static class FilesUtility
    {
        public static string GetAssetBundlePath(string targetFileName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(targetFileName)) return null;

                string modRoot = Path.GetFullPath(Main.ModPath);
                string fullPath = Path.GetFullPath(Path.Combine(modRoot, targetFileName));
                string rootWithSeparator = modRoot.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                    + Path.DirectorySeparatorChar;

                if (!fullPath.StartsWith(rootWithSeparator, StringComparison.OrdinalIgnoreCase))
                {
                    Main.Logger.Log("Refusing to load a file outside the mod folder: " + targetFileName);
                    return null;
                }

                if (!File.Exists(fullPath))
                {
                    Main.Logger.Log("File not found: " + fullPath);
                    return null;
                }

                return fullPath;
            }
            catch (Exception ex)
            {
                Main.Logger.Log("Error: " + ex.Message);
                return null;
            }
        }
    }
}
