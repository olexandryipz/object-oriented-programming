using System.Windows.Controls;
using System.Windows;

namespace WPFApp1._1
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

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            double a, b, h, y;
            bool converted = true;
            if (!double.TryParse(atext.Text, out a))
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
            richtext.Document.Blocks.Clear();
            while (x <= b)
            {
                y = (Math.Pow(x, 3) - 2) / (3 * Math.Log10(x));
                richtext.AppendText(x.ToString("F2") + "   " + y.ToString("F2") + "\n");
                x = x + h;
            }
        }

        private void richtext_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
