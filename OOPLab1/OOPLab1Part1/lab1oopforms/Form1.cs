namespace lab1oopforms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            System.Globalization.CultureInfo customCulture = (System.Globalization.CultureInfo)
            System.Threading.Thread.CurrentThread.CurrentCulture.Clone();
            customCulture.NumberFormat.NumberDecimalSeparator = ".";
            System.Threading.Thread.CurrentThread.CurrentCulture = customCulture;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double x, y, z, r;
            bool error = false;
            if (!double.TryParse(xtextbox.Text, out x))
            {
                error = true;
            }
            if (!double.TryParse(ytextbox.Text, out y))
            {
                error = true;
            }
            if (!double.TryParse(ztextbox.Text, out z))
            {
                error = true;
            }
            if (error)
            {
                MessageBox.Show("Помилка вводу.", "Помилка.");
            }
            else
            {
                r = (Math.Pow(x, (y + 1)) * Math.Exp(y - 1)) / ((1 + x * Math.Abs(Math.Tan(z))) * (1 + Math.Abs(y - x))) + (Math.Pow(Math.Abs(y - x), 2)) / 2 - (Math.Pow(Math.Abs(y - x), 3)) / 3;
                rtextbox.Text = r.ToString("F2");
            }
        }


        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void ytextbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void rtextbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}