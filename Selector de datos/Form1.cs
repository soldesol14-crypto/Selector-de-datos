using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Selector_de_datos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            radioButton1.Enabled = checkBox1.Checked;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(comboBox1.SelectedItem.ToString() == "Mario")
            {
                label1.Text = "Hola Mario, usted es un docente";
            }
            else
            {
                label1.Text = "Hola " + comboBox1.SelectedItem.ToString() + " , usted es un estudiante";
            }
            
          
        }

        private void label1_Click(object sender, EventArgs e)
        {
                
            
        }
    }
}
