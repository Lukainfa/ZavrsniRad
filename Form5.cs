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
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            foreach (string item in SharedData.ItemsFromForm3)
            {
                listBox1.Items.Add(item);
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            // Get values from text boxes and date picker
            string input1 = textBox1.Text.Trim();
            string input2 = textBox2.Text.Trim();
            string selectedDate = dateTimePicker1.Value.ToString("yyyy-MM-dd");

            // Combine into one line
            string line = $"Input 1: {input1} | Input 2: {input2} | Date: {selectedDate}";

            // Define file path (you can change this)
            string filePath = "udomi_data.txt";
      
            try
            {
                // Append line to the file
                File.AppendAllText(filePath, line + Environment.NewLine);

                // Confirm to user
                MessageBox.Show("Info saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Optionally clear inputs
                textBox1.Clear();
                textBox2.Clear();
                dateTimePicker1.Value = DateTime.Now;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving info: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
