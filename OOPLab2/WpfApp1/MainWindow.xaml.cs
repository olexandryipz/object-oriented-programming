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

namespace WpfApp1
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            {
                double a, b, c;
                bool converted = true;
                if (!double.TryParse(atext.Text, out a))
                {
                    converted = false;
                }
                if (!double.TryParse(btext.Text, out b))
                {
                    converted = false;
                }
                if (!double.TryParse(ctext.Text, out c))
                {
                    converted = false;
                }
                if (!converted)
                {
                    MessageBox.Show("Неправильний ввод");
                }
                else
                {
                    bool exit = false;
                    if (a + b <= c)
                    {
                        exit = true;
                    }
                    else if (a + c <= b)
                    {
                        exit = true;
                    }
                    else if (b + c <= a)
                    {
                        exit = true;
                    }
                    if (exit)
                    {
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Такий трикутник існує");
                    }
                }
            }
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void ctext_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
