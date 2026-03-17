using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace wpflab1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            double x, y, z, result;
            bool error = false;
            if (!double.TryParse(a.Text, out x))
            {
                error = true;
            }
            if (!double.TryParse(b.Text, out y))
            {
                error = true;
            }
            if (!double.TryParse(c.Text, out z))
            {
                error = true;
            }
            if (error)
            {
                MessageBox.Show("Ви ввели неправильні дані.", "Помилка");
            }
            else
            {
                result = (Math.Pow(x, (y + 1)) * Math.Exp(y - 1)) / ((1 + x * Math.Abs(Math.Tan(z))) * (1 + Math.Abs(y - x))) + (Math.Pow(Math.Abs(y - x), 2)) / 2 - (Math.Pow(Math.Abs(y - x), 3)) / 3;
                r.Text = result.ToString("F2");
            }
        }
    }
}