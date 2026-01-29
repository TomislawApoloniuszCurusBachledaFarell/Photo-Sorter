using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Globalization;

using MetadataExtractor;
using MetadataExtractor.Formats.Exif;
using Newtonsoft.Json.Linq;

namespace PhotoSorter;

class Program
{
    public static string DesktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
    public static string WatchPath = Path.Combine(DesktopPath, "Source");
    public static string TargetPath = Path.Combine(DesktopPath, "Sorted");

    public const string UserAgent = "PhotoSorter/1.0";
    public static readonly HttpClient HttpClient = new HttpClient();

    static void Main(string[] args)
    {
        Console.Write("Podaj ścieżkę źródłową (Enter dla domyślnej na Pulpicie): ");
        string inputSource = Console.ReadLine()?.Replace("\"", "").Trim();
        if (!string.IsNullOrWhiteSpace(inputSource))
        {
            WatchPath = inputSource;
        }

        Console.Write("Podaj ścieżkę docelową (Enter dla domyślnej na Pulpicie): ");
        string inputTarget = Console.ReadLine()?.Replace("\"", "").Trim();
        if (!string.IsNullOrWhiteSpace(inputTarget))
        {
            TargetPath = inputTarget;
        }

        if (!System.IO.Directory.Exists(WatchPath)) System.IO.Directory.CreateDirectory(WatchPath);
        if (!System.IO.Directory.Exists(TargetPath)) System.IO.Directory.CreateDirectory(TargetPath);

        HttpClient.DefaultRequestHeaders.Add("User-Agent", UserAgent);

        using var watcher = new FileSystemWatcher(WatchPath);
        watcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite;
        watcher.Created += OnCreated;
        watcher.IncludeSubdirectories = true;
        watcher.EnableRaisingEvents = true;

        Console.WriteLine($"\n[START] Monitorowanie: {WatchPath}");
        Console.WriteLine($"[CEL] Folder docelowy: {TargetPath}");
        Console.WriteLine("[INFO] Miesiące będą zapisywane słownie.");
        Console.WriteLine("Naciśnij [Enter], aby wyjść.");
        Console.ReadLine();
    }

    private static async void OnCreated(object sender, FileSystemEventArgs e)
    {
        await System.Threading.Tasks.Task.Delay(1500);
        await FileProcessor.ProcessFile(e.FullPath);
    }
}