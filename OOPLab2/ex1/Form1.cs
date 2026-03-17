using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ex1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double a, b, h, y;
            bool converted = true;
            if(!double.TryParse(atext.Text, out a))
            {
                converted = false;
            }
            if (!double.TryParse(btext.Text, out b))
            {
                converted = false;
            }
            if (!double.TryParse(htext.Text, out h))
            {
                converted = false;
            }
            double x = a;
            richtext.Clear();
            while(x <= b)
            {
                y = (Math.Pow(x, 3) - 2) / (3 * Math.Log10(x));
                richtext.AppendText(x.ToString("F3") + "   " +  y.ToString("F3") + "\n");
                x = x + h;
            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
