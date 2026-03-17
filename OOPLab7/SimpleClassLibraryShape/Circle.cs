using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;
namespace SimpleClassLibraryShape
{
    public class Circle : Dot
    {
        protected int thickness;
        public Circle()
        {
            Random random = new Random();
            diameter = random.Next(500);
            thickness = random.Next(3, 7);
            x = random.Next(500 - diameter);
            y = random.Next(500 - diameter);
            color = Color.FromArgb(random.Next(256), random.Next(256), random.Next(256));
        }
        public Circle(PictureBox picturebox)
        {
            Random random = new Random();
            diameter = random.Next((picturebox.Height > picturebox.Width ? picturebox.Width : picturebox.Height));
            thickness = random.Next(3, 7);
            x = random.Next(picturebox.Width - diameter);
            y = random.Next(picturebox.Height - diameter);
            color = Color.FromArgb(random.Next(256), random.Next(256), random.Next(256));
        }
        public Circle(int x, int y, int thickness, int diameter, Color color)
        {
            this.x = x;
            this.y = y;
            this.thickness = thickness;
            this.diameter = diameter;
            this.color = color;
        }
        public Circle(Circle circle)
        {
            x = circle.x;
            y = circle.y;
            thickness = circle.thickness;
            diameter = circle.diameter;
            color = circle.color;

        }
        public override void draw(Graphics graphics)
        {
            Pen pen = new Pen(color, thickness);
            graphics.DrawEllipse(pen, x, y, diameter, diameter);
            pen.Dispose();
        }
        public int getthickness()
        {
            return thickness;
        }
        public void setthickness(int thickness)
        {
            this.thickness = thickness;
        }
    }
}
