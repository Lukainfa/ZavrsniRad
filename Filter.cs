using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp2
{
    internal class Zivotinja
    {
        public string Ime { get; set; }
        public string Vrsta { get; set; }
        public string Pasmina { get; set; }
        public string Spol { get; set; }
        public string Dob { get; set; }
        public string DatumDolaska { get; set; }
        public string Cijepljen { get; set; }
        public string Kastriran { get; set; }
        public string Napomena { get; set; }
        public string SlikaPath { get; set; }

        public override string ToString() { return $"{Ime} ({Vrsta}, {Pasmina})"; }
    }
}
