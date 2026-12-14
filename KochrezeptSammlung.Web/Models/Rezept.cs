using System;
using System.Collections.Generic;
using System.Text;
using System.Web;

namespace KochrezeptSammlung.Models
{
    public class Rezept
    {
        public int  Id { get; set; }
        public int Portionen { get; set; }
        public string Titel { get; set; } = string.Empty;
        public bool IstArchiviert { get; set; }
        public List<Rezeptzutat> Zutaten { get; set; } = new();
        public List<Zubereitungsschritt> Schritte { get; set; } = new();
    }
}
