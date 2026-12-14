
using Microsoft.AspNetCore.Mvc;
using KochrezeptSammlung.Models;
using KochrezeptSammlung.Web.Services;

public class RezepteController : Controller
{
    // ==========================================
    // DATENHALTUNG UND SPEICHERUNG
    // ==========================================

    private static readonly RezeptSpeicher _speicher = new();

    private static readonly List<Rezept> _rezepte = new()
    {
        new Rezept
        {
            Id = 1,
            Titel = "Spaghetti mit Tomatensoße",
            Portionen = 2,

            Zutaten =
            {
                new Rezeptzutat
                {
                    Name = "Spaghetti",
                    Menge = 200,
                    Einheit = "g"
                }
            },

            Schritte =
            {
                new Zubereitungsschritt
                {
                    Nummer = 1,
                    Beschreibung = "Spaghetti in Salzwasser kochen."
                }
            }
        }
    };

    // Gespeicherte Rezeptdaten laden.
    static RezepteController()
    {
        if (_speicher.Existiert)
        {
            _rezepte = _speicher.Laden();
        }
    }

    // ==========================================
    // REZEPTLISTE ANZEIGEN
    // ==========================================

    public IActionResult Index()
    {
        lock (_rezepte)
        {
            // Nur aktive Rezepte anzeigen.
            var aktiveRezepte = _rezepte
                .Where(r => !r.IstArchiviert)
                .ToList();

            return View(aktiveRezepte);
        }
    }

    // ==========================================
    // REZEPTDETAILS ANZEIGEN
    // ==========================================

    public IActionResult Details(int id)
    {
        lock (_rezepte)
        {
            // Rezept anhand seiner ID suchen.
            var rezept = _rezepte.FirstOrDefault(r => r.Id == id);

            if (rezept == null)
            {
                return NotFound();
            }

            return View(rezept);
        }
    }

    // ==========================================
    // REZEPT ANLEGEN – GET
    // ==========================================

    [HttpGet]
    public IActionResult Create()
    {
        // Leeres Rezept mit einer Standardportion.
        return View(new Rezept
        {
            Portionen = 1
        });
    }

    // ==========================================
    // REZEPT ANLEGEN – POST
    // ==========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(
        [Bind("Titel,Portionen,Zutaten,Schritte")] Rezept rezept)
    {
        // 1. Rezepttitel überprüfen.
        if (string.IsNullOrWhiteSpace(rezept.Titel))
        {
            ModelState.AddModelError(
                "Titel",
                "Bitte einen Rezeptnamen eingeben.");
        }

        // 2. Portionsanzahl überprüfen.
        if (rezept.Portionen <= 0)
        {
            ModelState.AddModelError(
                "Portionen",
                "Mindestens eine Portion erforderlich.");
        }

        // 3. Zutaten überprüfen.
        foreach (var zutat in rezept.Zutaten)
        {
            if (string.IsNullOrWhiteSpace(zutat.Name)
                || zutat.Menge <= 0
                || string.IsNullOrWhiteSpace(zutat.Einheit))
            {
                ModelState.AddModelError(
                    "Zutaten",
                    "Bitte alle Zutaten vollständig eingeben.");
            }
        }

        // 4. Zubereitungsschritte überprüfen und nummerieren.
        for (int i = 0; i < rezept.Schritte.Count; i++)
        {
            var schritt = rezept.Schritte[i];

            if (string.IsNullOrWhiteSpace(schritt.Beschreibung))
            {
                ModelState.AddModelError(
                    "Schritte",
                    "Bitte alle Zubereitungsschritte ausfüllen.");
            }

            schritt.Nummer = i + 1;
        }

        // 5. Bei ungültigen Eingaben Formular erneut anzeigen.
        if (!ModelState.IsValid)
        {
            return View(rezept);
        }

        lock (_rezepte)
        {
            // 6. Neue Rezept-ID vergeben.
            rezept.Id = _rezepte.Count == 0
                ? 1
                : _rezepte.Max(r => r.Id) + 1;

            // 7. Rezept zur Liste hinzufügen.
            _rezepte.Add(rezept);

            try
            {
                // Rezept dauerhaft speichern.
                _speicher.Speichern(_rezepte);
            }
            catch (IOException)
            {
                // Fehlgeschlagene Änderung zurücknehmen.
                _rezepte.Remove(rezept);

                ModelState.AddModelError(
                    "",
                    "Die Rezeptdatei konnte nicht gespeichert werden.");

                return View(rezept);
            }
            catch (UnauthorizedAccessException)
            {
                // Fehlgeschlagene Änderung zurücknehmen.
                _rezepte.Remove(rezept);

                ModelState.AddModelError(
                    "",
                    "Keine Berechtigung zum Speichern der Rezeptdatei.");

                return View(rezept);
            }
        }

        return RedirectToAction("Index");
    }

    // ==========================================
    // REZEPT BEARBEITEN – GET
    // ==========================================

    [HttpGet]
    public IActionResult Edit(int id)
    {
        lock (_rezepte)
        {
            // Vorhandenes Rezept suchen.
            var rezept = _rezepte.FirstOrDefault(r => r.Id == id);

            if (rezept == null)
            {
                return NotFound();
            }

            // Vorhandene Rezeptdaten an die Ansicht übergeben.
            return View(rezept);
        }
    }

    // ==========================================
    // REZEPT BEARBEITEN – POST
    // ==========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(
        [Bind("Id,Titel,Portionen,Zutaten,Schritte")] Rezept rezept)
    {
        // 1. Rezepttitel überprüfen.
        if (string.IsNullOrWhiteSpace(rezept.Titel))
        {
            ModelState.AddModelError(
                "Titel",
                "Bitte einen Rezeptnamen eingeben.");
        }

        // 2. Portionsanzahl überprüfen.
        if (rezept.Portionen <= 0)
        {
            ModelState.AddModelError(
                "Portionen",
                "Mindestens eine Portion erforderlich.");
        }

        // 3. Zutaten überprüfen.
        foreach (var zutat in rezept.Zutaten)
        {
            if (string.IsNullOrWhiteSpace(zutat.Name)
                || zutat.Menge <= 0
                || string.IsNullOrWhiteSpace(zutat.Einheit))
            {
                ModelState.AddModelError(
                    "Zutaten",
                    "Bitte alle Zutaten vollständig eingeben.");
            }
        }

        // 4. Zubereitungsschritte überprüfen und nummerieren.
        for (int i = 0; i < rezept.Schritte.Count; i++)
        {
            var schritt = rezept.Schritte[i];

            if (string.IsNullOrWhiteSpace(schritt.Beschreibung))
            {
                ModelState.AddModelError(
                    "Schritte",
                    "Bitte alle Zubereitungsschritte ausfüllen.");
            }

            schritt.Nummer = i + 1;
        }

        // 5. Bei Fehlern Formular erneut anzeigen.
        if (!ModelState.IsValid)
        {
            return View(rezept);
        }

        lock (_rezepte)
        {
            // 6. Vorhandenes Rezept suchen.
            var vorhandenesRezept = _rezepte
                .FirstOrDefault(r => r.Id == rezept.Id);

            if (vorhandenesRezept == null)
            {
                return NotFound();
            }

            // 7. Ursprüngliche Daten sichern.
            var alterTitel = vorhandenesRezept.Titel;
            var altePortionen = vorhandenesRezept.Portionen;
            var alteZutaten = vorhandenesRezept.Zutaten;
            var alteSchritte = vorhandenesRezept.Schritte;

            // 8. Neue Rezeptdaten übernehmen.
            vorhandenesRezept.Titel = rezept.Titel;
            vorhandenesRezept.Portionen = rezept.Portionen;
            vorhandenesRezept.Zutaten = rezept.Zutaten;
            vorhandenesRezept.Schritte = rezept.Schritte;

            try
            {
                // 9. Änderungen dauerhaft speichern.
                _speicher.Speichern(_rezepte);
            }
            catch (Exception ex) when (
                ex is IOException or UnauthorizedAccessException)
            {
                // Ursprüngliche Daten wiederherstellen.
                vorhandenesRezept.Titel = alterTitel;
                vorhandenesRezept.Portionen = altePortionen;
                vorhandenesRezept.Zutaten = alteZutaten;
                vorhandenesRezept.Schritte = alteSchritte;

                ModelState.AddModelError(
                    "",
                    "Die Änderungen konnten nicht gespeichert werden.");

                return View(rezept);
            }
        }

        return RedirectToAction("Index");
    }

    // ==========================================
    // REZEPT ARCHIVIEREN – POST
    // ==========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Archivieren(int id)
    {
        lock (_rezepte)
        {
            var rezept = _rezepte.FirstOrDefault(r => r.Id == id);

            if (rezept == null)
            {
                return NotFound();
            }

            // Vorherigen Zustand sichern.
            bool alterStatus = rezept.IstArchiviert;

            // Rezept archivieren.
            rezept.IstArchiviert = true;

            try
            {
                _speicher.Speichern(_rezepte);
            }
            catch (Exception ex) when (
                ex is IOException or UnauthorizedAccessException)
            {
                // Ursprünglichen Archivstatus wiederherstellen.
                rezept.IstArchiviert = alterStatus;

                return Problem(
                    "Das Rezept konnte nicht archiviert werden.");
            }
        }

        return RedirectToAction("Index");
    }

    // ==========================================
    // ARCHIV ANZEIGEN – GET
    // ==========================================

    [HttpGet]
    public IActionResult Archiv()
    {
        lock (_rezepte)
        {
            // Nur archivierte Rezepte auswählen.
            var archivierteRezepte = _rezepte
                .Where(r => r.IstArchiviert)
                .ToList();

            return View(archivierteRezepte);
        }
    }

    // ==========================================
    // REZEPT WIEDERHERSTELLEN – POST
    // ==========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Wiederherstellen(int id)
    {
        lock (_rezepte)
        {
            var rezept = _rezepte.FirstOrDefault(r => r.Id == id);

            if (rezept == null)
            {
                return NotFound();
            }

            // Vorherigen Zustand sichern.
            bool alterStatus = rezept.IstArchiviert;

            // Rezept wieder aktivieren.
            rezept.IstArchiviert = false;

            try
            {
                _speicher.Speichern(_rezepte);
            }
            catch (Exception ex) when (
                ex is IOException or UnauthorizedAccessException)
            {
                // Ursprünglichen Archivstatus wiederherstellen.
                rezept.IstArchiviert = alterStatus;

                return Problem(
                    "Das Rezept konnte nicht wiederhergestellt werden.");
            }
        }

        return RedirectToAction("Archiv");
    }

    // ==========================================
    // REZEPT ENDGÜLTIG LÖSCHEN – POST
    // ==========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Loeschen(int id)
    {
        lock (_rezepte)
        {
            var rezept = _rezepte.FirstOrDefault(r => r.Id == id);

            if (rezept == null)
            {
                return NotFound();
            }

            // Nur archivierte Rezepte dürfen gelöscht werden.
            if (!rezept.IstArchiviert)
            {
                return BadRequest(
                    "Das Rezept muss zuerst archiviert werden.");
            }

            // Ursprüngliche Position des Rezepts merken.
            int position = _rezepte.IndexOf(rezept);

            // Rezept entfernen.
            _rezepte.Remove(rezept);

            try
            {
                _speicher.Speichern(_rezepte);
            }
            catch (Exception ex) when (
                ex is IOException or UnauthorizedAccessException)
            {
                // Rezept an seiner alten Position wieder einfügen.
                _rezepte.Insert(position, rezept);

                return Problem(
                    "Das Rezept konnte nicht gelöscht werden.");
            }


        }

        return RedirectToAction("Archiv");
    }
    [HttpGet]
    public IActionResult Zufall()
    {
        lock (_rezepte)
        {
            // 1. Nur aktive Rezepte auswählen.
            var aktiveRezepte = _rezepte
                .Where(r => !r.IstArchiviert)
                .ToList();

            // 2. Überprüfen, ob aktive Rezepte vorhanden sind.
            if (aktiveRezepte.Count == 0)
            {
                TempData["Meldung"] =
                    "Es sind keine aktiven Rezepte vorhanden.";

                return RedirectToAction("Index");
            }

            // 3. Zufälligen Listenindex erzeugen.
            int index = Random.Shared.Next(aktiveRezepte.Count);

            // 4. Zufälliges Rezept auswählen.
            var rezept = aktiveRezepte[index];

            // 5. Detailansicht des ausgewählten Rezepts öffnen.
            return RedirectToAction("Details", new { id = rezept.Id });
        }
    }
}
