
using System;
using System.Linq;
using System.Globalization;
using System.Threading.Tasks;
using System.IO;
using MetadataExtractor;
using MetadataExtractor.Formats.Exif;
using Newtonsoft.Json.Linq;

namespace PhotoSorter;
public static class MetadataProvider
{
    public static async Task<(string country, string city)> GetLocation(string filePath)
    {
        try
        {
            var directories = ImageMetadataReader.ReadMetadata(filePath);
            var gps = directories.OfType<GpsDirectory>().FirstOrDefault();

            if (gps != null && gps.TryGetGeoLocation(out var location) && !location.IsZero)
            {
                string lat = location.Latitude.ToString(CultureInfo.InvariantCulture);
                string lon = location.Longitude.ToString(CultureInfo.InvariantCulture);
                string url = $"https://nominatim.openstreetmap.org/reverse?format=json&lat={lat}&lon={lon}";

                var response = await Program.HttpClient.GetStringAsync(url);
                var json = JObject.Parse(response);

                string country = json["address"]?["country"]?.ToString() ?? "UnknownCountry";
                string city = json["address"]?["city"]?.ToString() ??
                              json["address"]?["town"]?.ToString() ??
                              json["address"]?["village"]?.ToString() ?? "UnknownCity";

                return (country, city);
            }
        }
        catch { }
        return ("UnknownLocation", "UnknownCity");
    }

    public static DateTime GetDateTaken(string filePath)
    {
        try
        {
            var directories = ImageMetadataReader.ReadMetadata(filePath);
            var subIfd = directories.OfType<ExifSubIfdDirectory>().FirstOrDefault();
            if (subIfd?.TryGetDateTime(ExifDirectoryBase.TagDateTimeOriginal, out var dt) == true)
                return dt;
        }
        catch { }
        return File.GetCreationTime(filePath);
    }
}