using System;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    namespace WindowsFormsApp
    {

    }
    public partial class Form4 : Form
    {
        private List<Zivotinja> sveZivotinje = new List<Zivotinja>();

        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            UcitajPodatke();
            NapuniComboBox();
            PrikaziZivotinje("Sve");
            SharedData.ItemsFromForm3.Clear();
            foreach (var item in listBox1.Items)
            {
                SharedData.ItemsFromForm3.Add(item.ToString());
            }
        }

        private void UcitajPodatke()
        {
            string filePath = Path.Combine(Application.StartupPath, "zivotinje.txt");

            if (!File.Exists(filePath))
            {
                MessageBox.Show("Datoteka 'zivotinje.txt' ne postoji.");
                return;
            }

            var lines = File.ReadAllLines(filePath);
            foreach (var line in lines)
            {
                var parts = line.Split('|');
                if (parts.Length == 10)
                {
                    sveZivotinje.Add(new Zivotinja
                    {
                        Ime = parts[0],
                        Vrsta = parts[1],
                        Pasmina = parts[2],
                        Spol = parts[3],
                        Dob = parts[4],
                        DatumDolaska = parts[5],
                        Cijepljen = parts[6],
                        Kastriran = parts[7],
                        Napomena = parts[8],
                        SlikaPath = parts[9]
                    });
                }
            }
        }

        private void NapuniComboBox()
        {
            var vrste = sveZivotinje.Select(z => z.Vrsta).Distinct().ToList();
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Sve");
            comboBox1.Items.AddRange(vrste.ToArray());
            comboBox1.SelectedIndexChanged += ComboBox1_SelectedIndexChanged;
            comboBox1.SelectedIndex = 0; // Default: Show all
        }

        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string odabranaVrsta = comboBox1.SelectedItem.ToString();
            PrikaziZivotinje(odabranaVrsta);
        }

        private void PrikaziZivotinje(string vrsta)
        {
            listBox1.Items.Clear();

            var filtrirane = vrsta == "Sve"
                ? sveZivotinje
                : sveZivotinje.Where(z => z.Vrsta == vrsta).ToList();

            foreach (var zivotinja in filtrirane)
            {
                listBox1.Items.Add(zivotinja); // ToString() is used here
            }
        }

   
    }
}
    




