using System;
using System.Collections.Generic;
using System.Text;

namespace KochrezeptSammlung.Models
{
public class Zubereitungsschritt
    {
        public int Nummer { get; set; }
       public string Beschreibung { get; set; } = string.Empty;
        public List<Zubereitungsschritt> Schritte { get; set; } = new();

    }
}
