using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }
        private void ShowSaveCount()
        {
            label6.Text = $" {CountSaves.TotalSaves}";
        }
        private void Form6_Load(object sender, EventArgs e)
        {
            ShowSaveCount();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            label7.Text = $" {CountSaves.TotalSaves}";
        }
    }
}
