using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Collections.ObjectModel;
using KochrezeptSammlung.Models;
using KochrezeptSammlung.Services;
using System;
using System.IO;
using System.Text.Json;
using System.Linq;

namespace KochrezeptSammlung
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly ObservableCollection<Rezept> rezepte = new();
        public MainWindow()
        {
            InitializeComponent();
            try
            {
                var rezeptSpeicher = new RezeptSpeicher();

                foreach (Rezept rezept in rezeptSpeicher.Laden())
                {
                    rezepte.Add(rezept);
                }
            }
            catch (IOException)
            {
                MessageBox.Show("Die Rezeptdatei konnte nicht gelesen werden.");
                Application.Current.Shutdown();
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Keine Leseberechtigung für die Rezeptdatei.");
                Application.Current.Shutdown();
            }
            catch (JsonException)
            {
                MessageBox.Show("Die Rezeptdatei enthält ungültige Daten.");
                Application.Current.Shutdown();
            }
        }

        private void Anzeigen_Click(object sender, RoutedEventArgs e)
        {
            var rezeptFenster = new RezeptListeWindow(rezepte);
           rezeptFenster.ShowDialog();
        }

        private void Archiv_Click(object sender, RoutedEventArgs e)
        {
            var archivFenster = new ArchivWindow(rezepte);
            archivFenster.ShowDialog();
        }

        private void Zufall_Click(object sender, RoutedEventArgs e)
        {
            // Nur aktive Rezepte für die Auswahl verwenden.
            var aktiveRezepte = rezepte
                .Where(rezept => !rezept.IstArchiviert)
                .ToList();

            // Ohne aktive Rezepte ist keine Auswahl möglich.
            if (aktiveRezepte.Count == 0)
            {
                MessageBox.Show("Es sind keine aktiven Rezepte vorhanden.");
                return;
            }

            // Eine zufällige Listenposition bestimmen.
            int zufallsPosition = Random.Shared.Next(aktiveRezepte.Count);

            // Das Rezept an dieser Position auswählen.
            Rezept zufallsRezept = aktiveRezepte[zufallsPosition];

            // Das Ergebnis anzeigen.
            MessageBox.Show(
                this,
                $"Heute könntest du „{zufallsRezept.Titel}“ kochen!\n\n"
                    + $"Portionen: {zufallsRezept.Portionen}",
                "Dein Zufallsrezept",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

    }
}