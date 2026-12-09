using System;
using System.Collections.Generic;
using System.Text;



namespace KochrezeptSammlung.Models
{
    public class Rezeptzutat
    {
        public string Name { get; set; } = string.Empty;

        public decimal Menge { get; set; }

        public string Einheit { get; set; } = string.Empty;
    }
}


