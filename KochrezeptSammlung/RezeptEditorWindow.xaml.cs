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
using KochrezeptSammlung.Models;
using System.Collections.ObjectModel;

namespace KochrezeptSammlung
{
    /// <summary>
    /// Interaktionslogik für RezeptEditorWindowxaml.xaml
    /// </summary>
    public partial class RezeptEditorWindow : Window
    {
        private readonly ObservableCollection<Rezeptzutat> zutaten = new();
        private readonly ObservableCollection<Zubereitungsschritt> schritte = new();
        internal Rezept? NeuesRezept { get; private set; }
        public RezeptEditorWindow()
        {
            InitializeComponent();
            ZutatenListe.ItemsSource = zutaten;
            SchritteListe.ItemsSource = schritte;
        }


        public RezeptEditorWindow(Rezept rezept) : this()
        {
            Title = "Rezept bearbeiten";

            TitelEingabe.Text = rezept.Titel;
            PortionenEingabe.Text = rezept.Portionen.ToString();

            foreach (Rezeptzutat zutat in rezept.Zutaten)
            {
                // Zutaten kopieren
                zutaten.Add(new Rezeptzutat
                {
                    Name = zutat.Name,
                    Menge = zutat.Menge,
                    Einheit = zutat.Einheit
                });
            }

            // Zubereitungsschritte kopieren
            foreach (Zubereitungsschritt schritt in rezept.Schritte)
            {
                schritte.Add(new Zubereitungsschritt
                {
                    Nummer = schritt.Nummer,
                    Beschreibung = schritt.Beschreibung
                });
            }
        }
        public void Speichern_Click(object sender, RoutedEventArgs e)
        {
            string titel = TitelEingabe.Text.Trim();


            //Leeren Titel abfangen
            if (titel.Length == 0)
            {
                MessageBox.Show("Bitte gib ein Rezepttitel ein.");
                return;
            }
            //Leere Portion abfangen
            if (!int.TryParse(PortionenEingabe.Text, out int portionen) || portionen < 1)
            {
                MessageBox.Show("Bitte gib bei Portionen eine ganze Zahl größer als 0 ein.");
                return;
            }

            NeuesRezept = new Rezept
            {
                Titel = titel,
                Portionen = portionen,
                Zutaten = new List<Rezeptzutat>(zutaten),
                Schritte = new List<Zubereitungsschritt>(schritte)

            };

            DialogResult = true;
        }

        public void ZutatHinzufuegen_Click(object sender, RoutedEventArgs e)
        {
            string name = ZutatenNameEingabe.Text.Trim();
            string einheit = ZutatenEinheitEingabe.Text.Trim();

            if (name.Length == 0)
            {
                MessageBox.Show("Bitte gib den Namen der Zutat ein.");
                return;
            }

            if (einheit.Length == 0)
            {
                MessageBox.Show("Bitte gib eine Einheit an");
                return;
            }

            if (!decimal.TryParse(ZutatenMengeEingabe.Text, out decimal menge) || menge <= 0)
            {
                MessageBox.Show("Bitte gib eine Menge größer als 0 ein.");
                return;
            }

            var neueZutat = new Rezeptzutat
            {
                Name = name,
                Menge = menge,
                Einheit = einheit
            };


            zutaten.Add(neueZutat);
            MessageBox.Show($"Die Zutat „{name}“ wurde hinzugefügt.");

            ZutatenNameEingabe.Clear();
            ZutatenMengeEingabe.Clear();
            ZutatenEinheitEingabe.Clear();
            ZutatenNameEingabe.Focus();

        }

        public void ZutatEntfernen_Click(object sender, RoutedEventArgs e)
        {
            if (ZutatenListe.SelectedItem is Rezeptzutat ausgewaehlteZutat)
            {
                zutaten.Remove(ausgewaehlteZutat);
            }

            else
            { MessageBox.Show("Bitte wähale zuerst eine Zutat aus"); }
        }


            public void SchrittHinzufuegen_Click(object sender, RoutedEventArgs e)
        {
            string beschreibung = SchrittEingabe.Text.Trim();

            if (beschreibung.Length == 0)
            {
                MessageBox.Show("Bitte gib einen Zubereitungsschritt ein.");
                return;
            }

            var neuerSchritt = new Zubereitungsschritt
            {
                Nummer = schritte.Count + 1,
                Beschreibung = beschreibung
            };

            schritte.Add(neuerSchritt);

            SchrittEingabe.Clear();
            SchrittEingabe.Focus();


        }

        public void SchrittEntfernen_Click(object sender, RoutedEventArgs e)
        {
            if (SchritteListe.SelectedItem is Zubereitungsschritt ausgewaehlterSchritt)
            {
                schritte.Remove(ausgewaehlterSchritt);
                SchritteListe.Items.Refresh();

                for (int i = 0; i < schritte.Count; i++)
                {
                    schritte[i].Nummer = i+1;
                }
            }
            else
            {
                MessageBox.Show("Bitte wähle zuerst einen Schritt aus.");
            }
        }
    }
}
