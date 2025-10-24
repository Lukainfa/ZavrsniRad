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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Collect data from controls
            string ime = textBox1.Text;
            string vrsta = textBox3.Text;
            string pasmina = textBox2.Text;
            string spol = radioButton1.Checked ? "M" : (radioButton2.Checked ? "Ž" : "Nepoznato");
            string dob = numericUpDown1.Value.ToString();
            string datumDolaska = dateTimePicker1.Value.ToShortDateString();
            string cijepljen = checkBox1.Checked ? "Da" : "Ne";
            string kastriran = checkBox2.Checked ? "Da" : "Ne";
            string napomena = textBox4.Text;
            string slika = pictureBox1.ImageLocation ?? "";

            // Prepare data line (use | as separator)
            string dataLine = $"{ime}|{vrsta}|{pasmina}|{spol}|{dob}|{datumDolaska}|{cijepljen}|{kastriran}|{napomena}|{slika}";

            // Save to file (append mode)
            File.AppendAllText("zivotinje.txt", dataLine + Environment.NewLine);

            MessageBox.Show("Podaci su spremljeni!");
            // Your existing saving logic here

            // After saving, update the shared total saves count
            string filePath = "savedData.txt"; // Your actual file path
            if (System.IO.File.Exists(filePath))
            {
                CountSaves.TotalSaves = System.IO.File.ReadAllLines(filePath).Length;
            }
            else
            {
                CountSaves.TotalSaves = 0;
            }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
