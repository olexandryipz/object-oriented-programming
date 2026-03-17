using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Net.Configuration;
using System.Windows.Forms;
namespace SimpleClassLibraryShape
{
    public class Dot : Shape
    {
        protected int diameter;
        public Dot()
        {
            Random random = new Random();
            diameter = random.Next(3, 7);
            x = random.Next(1, 250);
            y = random.Next(1, 250);
            color = Color.FromArgb(random.Next(256), random.Next(256), random.Next(256));
        }
        public Dot(PictureBox picturebox)
        {
            Random random = new Random();
            diameter = random.Next(3, 7);
            x = random.Next(diameter / 2, picturebox.Width - diameter / 2);
            y = random.Next(diameter / 2, picturebox.Height - diameter / 2);
            color = Color.FromArgb(random.Next(256), random.Next(256), random.Next(256));
        }
        public Dot(Dot dot)
        {
            diameter = dot.diameter;
            graphics = dot.graphics;
            x = dot.x;
            y = dot.y;
            color = dot.color;
        }
        public override void draw(Graphics graphics)
        {
            SolidBrush brush = new SolidBrush(color);
            graphics.FillEllipse(brush, x, y, diameter, diameter);
            brush.Dispose();
        }
        public int getdiameter()
        {
            return diameter;
        }
        public void setdiameter(int diameter)
        {
            this.diameter = diameter;
        }
    }
}
