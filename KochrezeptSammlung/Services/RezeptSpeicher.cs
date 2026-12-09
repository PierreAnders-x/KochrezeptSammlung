using System.Collections.Generic;
using System;
using System.IO;
using System.Text.Json;
using KochrezeptSammlung.Models;
using System.Drawing;

namespace KochrezeptSammlung.Services
{
    public class RezeptSpeicher
    {

        //*Enviroment.GetFolderPath(...) Ermittelt den  persönlichen Anwendungsordner des Angemeldeten Windows-Benutzer. *"Kochrezeptsammlung" eigener unterordner.*Path.Combine(...) Verbindet beide Teile zu einem gültigen Pfad.
        private readonly string ordnerPfad = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
    "KochrezeptSammlung");

        public void Speichern(IEnumerable<Rezept> rezepte)
        {
            Directory.CreateDirectory(ordnerPfad); //Speicherordner erstellen
            string dateiPfad = Path.Combine(ordnerPfad, "rezepte.json"); //Dateipfad zusammensetzen
            string json = JsonSerializer.Serialize(rezepte);//Rezept in JSON-Text umwandeln
            File.WriteAllText(dateiPfad, json);//JSON-Text in die Datei schreiben

        }

        public List<Rezept> Laden()
        {
            string dateiPfad = Path.Combine(ordnerPfad, "rezepte.json");

            if (!File.Exists(dateiPfad))
            {
                return new List<Rezept>();
            }
            string json = File.ReadAllText (dateiPfad);

            return JsonSerializer.Deserialize<List<Rezept>>(json)
                ??throw new JsonException ("Die Datei enthält keine Rezeptliste");
        }
    }
}
