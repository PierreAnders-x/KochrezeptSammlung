using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Data;
using KochrezeptSammlung.Models;
using KochrezeptSammlung.Services;
using System.IO;
using System;

namespace KochrezeptSammlung
{
    public partial class ArchivWindow : Window
    {
        private readonly ObservableCollection<Rezept> rezepte;
        private readonly ListCollectionView archivAnsicht;

        public ArchivWindow(ObservableCollection<Rezept> rezepte)
        {
            InitializeComponent();

            // Die gemeinsame Rezeptliste übernehmen.
            this.rezepte = rezepte;

            // Eine Ansicht für die vorhandene Sammlung erstellen.
            archivAnsicht = new ListCollectionView(this.rezepte);

            // Nur archivierte Rezepte anzeigen.
            archivAnsicht.Filter = eintrag =>
                eintrag is Rezept rezept && rezept.IstArchiviert;

            // Die gefilterte Ansicht mit der ListBox verbinden.
            ArchivListe.ItemsSource = archivAnsicht;
        }


        private void Wiederherstellen_Click(object sender, RoutedEventArgs e)
        {
            if (ArchivListe.SelectedItem is Rezept ausgewaehltesRezept)
            {
                MessageBox.Show(ausgewaehltesRezept.Titel);
            }
            else
            {
                MessageBox.Show("Bitte wähle zuerst ein Rezept");
                
            }
        }
    }
}
