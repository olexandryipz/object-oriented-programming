using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using SimpleClassLibraryShape;
namespace SimpleWindowFormShape
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            PictureBox picturebox = (PictureBox)sender;
            picturebox.Image = null;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            picturebox.Image = null;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int length = 20;
            List<Shape> shapes = new List<Shape>();
            Graphics graphics = picturebox.CreateGraphics();
            Random random = new Random();
            for (int index = 0; index < length; index++)
            {
                int option = random.Next(1, 6);
                switch (option)
                {
                    case 1:
                        Dot dot = new Dot(picturebox);
                        shapes.Add(dot);
                        break;
                    case 2:
                        Line line = new Line(picturebox);
                        shapes.Add(line);
                        break;
                    case 3:
                        SimpleClassLibraryShape.Rectangle rectangle = new SimpleClassLibraryShape.Rectangle(picturebox);
                        shapes.Add(rectangle);
                        break;
                    case 4:
                        Circle circle = new Circle(picturebox);
                        shapes.Add(circle);
                        break;
                    case 5:
                        Oval oval = new Oval(picturebox);
                        shapes.Add(oval);
                        break;
                }               
                Thread.Sleep(1);
            }
            for (int index = 0; index < length; index++)
            {
                shapes[index].draw(graphics);
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
