# PhotoSorter

Prosty program konsolowy w C#, który monitoruje wskazany folder (domyślnie `Pulpit/Source`) i automatycznie sortuje pliki do folderu docelowego (domyślnie `Pulpit/Sorted`). Aplikacja odczytuje datę wykonania zdjęcia z EXIF, odczytuje współrzędne GPS (jeśli są) i wykonuje reverse-geocoding przez Nominatim (OpenStreetMap), tworząc strukturę katalogów: `Rok / Miesiąc / Kraj / Miasto`. Obsługuje też pliki ZIP (rozpakowuje i przetwarza zawartość) oraz ogólne pliki.

---

## Funkcje

- Monitorowanie folderu źródłowego (`FileSystemWatcher`) i automatyczne przetwarzanie nowych plików.  
- Sortowanie zdjęć według daty z EXIF (`DateTimeOriginal`) — jeśli brak EXIF, używana jest data utworzenia pliku.  
- Reverse-geocoding (Nominatim) na podstawie danych GPS w EXIF.  
- Nazwa pliku: `YYYY-MM-DD_HHmm_<City>.<ext>`.  
- Struktura folderów: `YYYY / MonthName / Country / City`.  
- Obsługa archiwów `.zip` (wyodrębnianie tymczasowe + przetwarzanie).  
- Obsługiwane typy obrazów: `.jpg`, `.jpeg`, `.png`, `.heic`, `.tiff`, `.webp`.

---

## Wymagania

- .NET SDK 6.0 lub nowszy (np. .NET 7).  
- Pakiety NuGet:
  - `MetadataExtractor`
  - `Newtonsoft.Json`

---

## Uruchomienie

Uruchom projekt za pomocą mechanizmu uruchamiania .NET (np. `dotnet run`) lub uruchom skompilowaną aplikację z poziomu systemu/IDE.

Po uruchomieniu program poprosi o podanie ścieżki źródłowej i docelowej. Naciśnięcie `Enter` przyjmie wartości domyślne (katalogi `Source` i `Sorted` na Pulpicie).

---
