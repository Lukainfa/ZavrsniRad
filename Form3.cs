using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form3 : Form
    {
        // Example data structure for animals
        private class Animal
        {
            public string Ime { get; set; }
            public Image Slika { get; set; }
            public override string ToString() => Ime;
        }

        private List<Animal> animals = new List<Animal>();

        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            // Populate the animal list
            animals.Add(new Animal { Ime = "Macka", Slika = Properties.Resources.macka });
            animals.Add(new Animal { Ime = "Pas", Slika = Properties.Resources.pas });

            listBox1.DataSource = null;
            listBox1.DataSource = animals;

            // Optionally, clear the PictureBox at start
            pictureBox1.Image = null;
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem is Animal selectedAnimal)
            {
                pictureBox1.Image = selectedAnimal.Slika;
            }
            else
            {
                pictureBox1.Image = null;
            }
        }
    }
}
