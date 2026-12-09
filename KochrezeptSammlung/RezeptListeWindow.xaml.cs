using KochrezeptSammlung.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Collections.ObjectModel;
using KochrezeptSammlung.Services;
using System.IO;
namespace KochrezeptSammlung
{
    /// <summary>
    /// Interaktionslogik für RezeptListeWindow.xaml
    /// </summary>
    public partial class RezeptListeWindow : Window
    {
        private readonly ObservableCollection<Rezept> rezepte;
        private readonly RezeptSpeicher rezeptSpeicher = new();
        private readonly ListCollectionView aktiveRezepte;
        public RezeptListeWindow(ObservableCollection<Rezept> rezepte)
        {
            InitializeComponent();
            this.rezepte = rezepte;
            aktiveRezepte = new ListCollectionView(this.rezepte);
            aktiveRezepte.Filter = eintrag =>
                eintrag is Rezept rezept && !rezept.IstArchiviert;

            RezeptListe.ItemsSource = aktiveRezepte;
        }

        public void NeuesRezept_Click(object sender, RoutedEventArgs e)
        {
            var editorFenster = new RezeptEditorWindow();
            if (editorFenster.ShowDialog() == true && editorFenster.NeuesRezept is Rezept rezept)
            {
                rezepte.Add(rezept);

                try
                {
                    rezeptSpeicher.Speichern(rezepte);
                }

                catch (IOException) //fängt Fehler beim Lesen oder Schreiben von Dateien ab.
                {
                    MessageBox.Show("Die Datei Konnte nicht gespeichert werden.Das Rezept ist momentan nur im Arbeitsspeicher vorhanden");
                }

                catch (UnauthorizedAccessException) //behandelt den Fall, dass die Anwendung keine Berechtigung für den Dateizugriff hat.
                {
                    MessageBox.Show("Keine Schreibberechtigung für die Rezeptdatei");

                }


            }




        }

        public void RezeptListe_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (RezeptListe.SelectedItem is Rezept ausgewaehltesRezept)
            {
                RezeptTitelAnzeige.Text = ausgewaehltesRezept.Titel;
                PortionenAnzeige.Text = $"Portionen: {ausgewaehltesRezept.Portionen}";
                RezeptZutatenAnzeige.ItemsSource = ausgewaehltesRezept.Zutaten;
                RezeptSchritteAnzeige.ItemsSource = ausgewaehltesRezept.Schritte;
            }
            else
            {
                RezeptTitelAnzeige.Text = string.Empty;
                PortionenAnzeige.Text = string.Empty;
                RezeptZutatenAnzeige.ItemsSource = null;
                RezeptSchritteAnzeige.ItemsSource = null;
            }
        }

        public void RezeptBearbeiten_Click(object sender, RoutedEventArgs e)
        {
            if (RezeptListe.SelectedItem is Rezept ausgewaehltesRezept)
            {
                var editorFenster = new RezeptEditorWindow(ausgewaehltesRezept);
                if (editorFenster.ShowDialog() == true
    && editorFenster.NeuesRezept is Rezept bearbeitetesRezept)
                {
                    int position = rezepte.IndexOf(ausgewaehltesRezept);

                    bearbeitetesRezept.IstArchiviert = ausgewaehltesRezept.IstArchiviert;

                    rezepte[position] = bearbeitetesRezept;
                    RezeptListe.SelectedItem = bearbeitetesRezept;

                    try
                    {
                        rezeptSpeicher.Speichern(rezepte);
                    }

                    catch (IOException) //fängt Fehler beim Lesen oder Schreiben von Dateien ab.
                    {
                        MessageBox.Show("Die Datei Konnte nicht gespeichert werden.Das Rezept ist momentan nur im Arbeitsspeicher vorhanden");
                    }

                    catch (UnauthorizedAccessException) //behandelt den Fall, dass die Anwendung keine Berechtigung für den Dateizugriff hat.
                    {
                        MessageBox.Show("Keine Schreibberechtigung für die Rezeptdatei");

                    }




                }


            }
            else
            {
                MessageBox.Show("Bitte wähle zuerst ein Rezept aus.");

            }


        }

        private void Archivieren_Click(object sender, RoutedEventArgs e)
        {
            if (RezeptListe.SelectedItem is Rezept ausgewaehltesRezept)
            {
                bool bisherigerStatus = ausgewaehltesRezept.IstArchiviert;
                ausgewaehltesRezept.IstArchiviert = true;

                try
                {
                    rezeptSpeicher.Speichern(rezepte);
                }
                catch (IOException)
                {
                    ausgewaehltesRezept.IstArchiviert = bisherigerStatus;
                    MessageBox.Show("Das Rezept konnte nicht archiviert werden.");
                    return;
                }
                catch (UnauthorizedAccessException)
                {
                    ausgewaehltesRezept.IstArchiviert = bisherigerStatus;
                    MessageBox.Show("Keine Schreibberechtigung für die Rezeptdatei.");
                    return;

                }

                aktiveRezepte.Refresh();
                MessageBox.Show("Das Rezept wurde archiviert.");
            }
            else
            {
                MessageBox.Show("Bitte wähle zuerst ein Rezept aus.");
            }

        }
    }
}
