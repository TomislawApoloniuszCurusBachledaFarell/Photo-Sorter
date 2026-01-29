using System;
using System.IO;
using System.IO.Compression;
using System.Globalization;
using System.Threading.Tasks;


namespace PhotoSorter;
public static class FileProcessor
{
    public static async Task ProcessFile(string filePath)
    {
        if (!File.Exists(filePath)) return;
        try
        {
            string extension = Path.GetExtension(filePath).ToLower();
            if (extension == ".zip") ProcessArchive(filePath);
            else if (FileUtils.IsImage(extension)) await SortAndRenameImage(filePath);
            else SortGeneralFile(filePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[BŁĄD] {Path.GetFileName(filePath)}: {ex.Message}");
        }
    }

    private static async Task SortAndRenameImage(string filePath)
    {
        DateTime dateTaken = MetadataProvider.GetDateTaken(filePath);
        var (country, city) = await MetadataProvider.GetLocation(filePath);
        string extension = Path.GetExtension(filePath).ToLower();

        string monthName = dateTaken.ToString("MMMM", CultureInfo.CurrentCulture);

        string relativePath;
        string locationLabel;

        if (country == "UnknownLocation")
        {
            locationLabel = "UnknownLocation";
            relativePath = Path.Combine(
                dateTaken.ToString("yyyy"),
                monthName,
                "UnknownLocation"
            );
        }
        else
        {
            locationLabel = FileUtils.CleanFileName(city);
            relativePath = Path.Combine(
                dateTaken.ToString("yyyy"),
                monthName,
                FileUtils.CleanFileName(country),
                FileUtils.CleanFileName(city)
            );
        }

        string newFileName = $"{dateTaken:yyyy-MM-dd_HHmm}_{locationLabel}{extension}";
        MoveFile(filePath, relativePath, newFileName);
    }

    private static void SortGeneralFile(string filePath)
    {
        string ext = Path.GetExtension(filePath).TrimStart('.').ToUpper();
        if (string.IsNullOrEmpty(ext)) ext = "OTHER";

        string monthName = DateTime.Now.ToString("MMMM", CultureInfo.CurrentCulture);
        string relativePath = Path.Combine("General", ext, monthName);

        MoveFile(filePath, relativePath, Path.GetFileName(filePath));
    }

    private static void MoveFile(string sourceFile, string relativeFolder, string targetFileName)
    {
        string finalDir = Path.Combine(Program.TargetPath, relativeFolder);
        if (!Directory.Exists(finalDir)) Directory.CreateDirectory(finalDir);

        string destFile = Path.Combine(finalDir, targetFileName);
        if (File.Exists(destFile))
        {
            destFile = Path.Combine(finalDir, $"{Path.GetFileNameWithoutExtension(targetFileName)}_{Guid.NewGuid().ToString().Substring(0, 4)}{Path.GetExtension(targetFileName)}");
        }

        File.Move(sourceFile, destFile);
        Console.WriteLine($"[OK] {Path.GetFileName(destFile)}");
    }

    private static void ProcessArchive(string filePath)
    {
        string tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        try
        {
            ZipFile.ExtractToDirectory(filePath, tempDir);
            foreach (var file in Directory.GetFiles(tempDir, "*.*", SearchOption.AllDirectories))
            {
                Task.Run(() => ProcessFile(file)).Wait();
            }
        }
        finally
        {
            if (Directory.Exists(tempDir)) Directory.Delete(tempDir, true);
            if (File.Exists(filePath)) File.Delete(filePath);
        }
    }
}