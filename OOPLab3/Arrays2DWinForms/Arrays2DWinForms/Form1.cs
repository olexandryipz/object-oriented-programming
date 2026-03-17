using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Arrays2DWinForms
{
    public partial class Form1 : Form
    {
        int rows, columns;
        double[,] array;
        public Form1()
        {
            InitializeComponent();
            numericUpDown1.Value = 5;
            numericUpDown2.Value = 5;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            columns = Convert.ToInt16(numericUpDown2.Value);
            rows = Convert.ToInt16(numericUpDown1.Value);
            array = new double[rows, columns];
            double min = -158.403, max = 123.908;
            Random random = new Random();
            for (int index = 0; index < rows; index++)
            {
                for(int j = 0; j < columns; j++)
                {
                    array[index, j] = min + (max - min) * random.NextDouble();
                }
            }
            DataGridViewMatrix.Columns.Clear();
            DataGridViewMatrix.Rows.Clear();
            DataGridViewMatrix.RowCount = rows;
            DataGridViewMatrix.ColumnCount = columns;
            for (int j = 0; j < rows; j++)
            {
                DataGridViewMatrix.Rows[j].HeaderCell.Value = j.ToString();
            }
            for (int index = 0; index < columns; index++)
            {
                DataGridViewMatrix.Columns[index].HeaderText = index.ToString();
                DataGridViewMatrix.Columns[index].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            for (int index = 0; index < rows; index++)
            {
                for (int j = 0; j < columns; j++)
                {
                    DataGridViewMatrix.Rows[index].Cells[j].Value = array[index, j].ToString("F3");
                }
            }
        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void swap(ref double a, ref double b)
        {
            double temp = a;
            a = b;
            b = temp;
        }
        private void button2_Click(object sender, EventArgs e)
        {
            int k = Convert.ToInt16(ktext.Value);
            double min = double.MaxValue;
            for(int index = 0; index < columns; index++)
            {
                double max = double.MinValue;
                for(int j = 0; j < rows; j++)
                {
                    if(array[index, j] > max)
                    {
                        max = array[index, j];
                    }
                }
                if(max < min)
                {
                    min = max;
                }
            }
            resulttextbox.Text = min.ToString("F3");
            for(int i = 0; i < rows; i++)
            {
                for(int j = 0; j < columns; j++)
                {
                    if(i % 2 != 0)
                    {
                        int tempi = i - k ;
                        if (tempi < 0)
                        {
                            tempi = tempi + columns;
                        }
                        swap(ref array[i, j], ref array[tempi, j]);
                    }
                }
            }
            DataGridViewMatrix.Columns.Clear();
            DataGridViewMatrix.Rows.Clear();
            DataGridViewMatrix.RowCount = rows;
            DataGridViewMatrix.ColumnCount = columns;
            for (int j = 0; j < rows; j++)
            {
                DataGridViewMatrix.Rows[j].HeaderCell.Value = j.ToString();
            }
            for (int index = 0; index < columns; index++)
            {
                DataGridViewMatrix.Columns[index].HeaderText = index.ToString();
                DataGridViewMatrix.Columns[index].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            for (int index = 0; index < rows; index++)
            {
                for (int j = 0; j < columns; j++)
                {
                    DataGridViewMatrix.Rows[index].Cells[j].Value = array[index, j].ToString("F3");
                }
            }
        }
    }
}
