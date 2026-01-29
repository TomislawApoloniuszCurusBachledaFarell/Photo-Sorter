using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PhotoSorter;

public static class FileUtils
{
    public static bool IsImage(string ext) =>
        new[] { ".jpg", ".jpeg", ".png", ".heic", ".tiff", ".webp" }.Contains(ext);

    public static string CleanFileName(string name)
    {
        string invalidChars = Regex.Escape(new string(Path.GetInvalidFileNameChars()) + new string(Path.GetInvalidPathChars()));
        string invalidRegStr = string.Format(@"([{0}]*\.+$)|([{0}]+)", invalidChars);
        return Regex.Replace(name, invalidRegStr, "_").Replace(" ", "_");
    }
}
