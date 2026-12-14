using System.Text.Json;
using KochrezeptSammlung.Models;

namespace KochrezeptSammlung.Web.Services
{
    public class RezeptSpeicher
    {
        // Speicherordner der Webanwendung bestimmen.
        private readonly string ordnerPfad = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "KochrezeptSammlung.Web");

        // Vollständigen Pfad zur JSON-Datei ermitteln.
        private string DateiPfad =>
            Path.Combine(ordnerPfad, "rezepte.json");

        // Prüft, ob bereits eine Rezeptdatei vorhanden ist.
        public bool Existiert => File.Exists(DateiPfad);

        // Speichert alle Rezepte dauerhaft.
        public void Speichern(IEnumerable<Rezept> rezepte)
        {
            // Speicherordner erstellen, falls er noch nicht existiert.
            Directory.CreateDirectory(ordnerPfad);

            // Einstellungen für eine lesbare JSON-Datei.
            var optionen = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            // C#-Objekte in JSON-Text umwandeln.
            string json = JsonSerializer.Serialize(rezepte, optionen);

            // Zunächst in eine temporäre Datei schreiben.
            string temporaererPfad = DateiPfad + ".tmp";

            File.WriteAllText(temporaererPfad, json);

            // Erst nach erfolgreichem Schreiben die Rezeptdatei ersetzen.
            File.Move(temporaererPfad, DateiPfad, overwrite: true);
        }

        // Lädt die gespeicherten Rezepte.
        public List<Rezept> Laden()
        {
            // Wenn keine Datei existiert, eine leere Liste zurückgeben.
            if (!File.Exists(DateiPfad))
            {
                return new List<Rezept>();
            }

            // JSON-Datei als Text einlesen.
            string json = File.ReadAllText(DateiPfad);

            // JSON-Text wieder in C#-Objekte umwandeln.
            return JsonSerializer.Deserialize<List<Rezept>>(json)
                ?? throw new JsonException("Die Rezeptdatei enthält keine gültige Liste.");
        }
    }
}