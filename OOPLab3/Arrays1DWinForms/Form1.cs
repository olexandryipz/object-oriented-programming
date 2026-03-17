using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Arrays1DWinForms
{
    public partial class Form1 : Form
    {
        public double[] array;
        public int number;


        public Form1()


        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            number = (int)numericUpDown1.Value;
            array = new double[number];
            datagridview.RowCount = 1;
            datagridview.ColumnCount = number;
            double min = -108.005, max = 5.103;
            Random random = new Random();
            for (int index = 0; index < number; index++)
            {
                array[index] = min + (max - min) * random.NextDouble();
            }
            datagridview.Columns.Clear();
            datagridview.Rows.Clear();
            datagridview.ColumnCount = number;
            datagridview.Rows.Add();
            for (int index = 0; index < number; index++)
            {
                datagridview.Rows[0].Cells[index].Value = array[index].ToString("F3");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            double minValue = array[0];
            double maxValue = array[0];
            int minIndex = 0;
            int maxIndex = 0;
            for (int i = 1; i < number; i++)
            {
                if (array[i] < minValue)
                {
                    minValue = array[i];
                    minIndex = i;
                }
                else if (array[i] > maxValue)
                {
                    maxValue = array[i];
                    maxIndex = i;
                }
            }

            int sumIndexes = 0;
            int startIndex = Math.Min(minIndex, maxIndex) + 1;
            int endIndex = Math.Max(minIndex, maxIndex);
            for (int i = startIndex; i < endIndex; i++)
            {
                sumIndexes += i;
            }
            textBox1.Text = sumIndexes.ToString();

            Array.Reverse(array, startIndex, endIndex - startIndex);
            dataGridView1.RowCount = 1;
            dataGridView1.ColumnCount = number;
            for (int i = 0; i < number; i++)
            {
                dataGridView1.Rows[0].Cells[i].Value = array[i].ToString("F3");
            }
        }

        private void dataGridViewArray_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}