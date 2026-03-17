namespace TravelForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            countbox.Minimum = 1;
            countbox.Maximum = 100;
            countbox.Minimum = 1;
            countbox.Maximum = 100;
            countrybox.Items.Add("Болгарія");
            countrybox.Items.Add("Німеччина");
            countrybox.Items.Add("Польща");
            countrybox.SelectedIndex = 0;
            guide.Checked = true;
            summerbox.Checked = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void costbox_Click(object sender, EventArgs e)
        {

        }

        private void calculate_Click(object sender, EventArgs e)
        {
            int count, days, cost = 0;
            double result;
            count = (int)countbox.Value;
            days = (int)daysbox.Value;
            string property = countrybox.Text + (summerbox.Checked ? "літо" : "зима");
            switch (property)
            {
                case "Болгаріяліто":
                    cost = 100;
                    break;
                case "Болгаріязима":
                    cost = 150;
                    break;
                case "Німеччиналіто":
                    cost = 160;
                    break;
                case "Німеччиназима":
                    cost = 200;
                    break;
                case "Польщаліто":
                    cost = 120;
                    break;
                case "Польщазима":
                    cost = 180;
                    break;
            }
            result = count * days * cost + (guide.Checked ? 50 * count : 0);
            costbox.Text = $"Вартість: {result.ToString("F2")} долларів";
        }

        private void sdfg_Click(object sender, EventArgs e)
        {

        }

        private void countbox_ValueChanged(object sender, EventArgs e)
        {

        }

        private void countrybox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}