namespace GlazedForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            materialcombo.Items.Add("Дерево");
            materialcombo.Items.Add("Метал");
            materialcombo.Items.Add("Пластик");
            materialcombo.SelectedIndex = 0;
            singleradio.Checked = true;
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void calculate_Click(object sender, EventArgs e)
        {
            double width, height, cost = 0, result;
            if (!double.TryParse(widthbox.Text, out width))
            {
                costlabel.ForeColor = Color.Red;
                costlabel.Text = "Помилка вводу для ширини.";
            }
            else if (!double.TryParse(heightbox.Text, out height))
            {
                costlabel.ForeColor = Color.Red;
                costlabel.Text = "Помилка вводу для висоти.";
            }
            else
            {
                string property = materialcombo.Text + (singleradio.Checked ? "1" : "2");
                switch (property)
                {
                    case "Дерево":
                        cost = 0.25;
                        break;
                    case "Дерево1":
                        cost = 0.30;
                        break;
                    case "Метал":
                        cost = 0.05;
                        break;
                    case "Метал1":
                        cost = 0.10;
                        break;
                    case "Пластик":
                        cost = 0.15;
                        break;
                    case "Метал2":
                        cost = 0.20;
                        break;
                }
                result = width * height * cost + (check.Checked ? 35 : 0);
                costlabel.ForeColor = Color.Black;
                costlabel.Text = $"Вартість: {result.ToString("F2")} гривень";
            }
        }

        private void widthbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void materialcombo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}