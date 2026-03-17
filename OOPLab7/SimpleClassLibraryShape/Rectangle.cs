using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimpleClassLibraryShape
{
    public class Rectangle : Line
    {
        public Rectangle()
        {
            Random random = new Random();
            pointone = new Point(random.Next(thickness / 2, 500 - thickness / 2), random.Next(thickness / 2, 500 - thickness / 2));
            pointtwo = new Point(random.Next(thickness / 2, 500 - thickness / 2), random.Next(thickness / 2, 500 - thickness / 2));
            thickness = random.Next(3, 7);
            color = Color.FromArgb(random.Next(256), random.Next(256), random.Next(256));
        }
        public Rectangle(PictureBox picturebox)
        {
            Random random = new Random();
            pointone = new Point(random.Next(thickness / 2 ,picturebox.Width - thickness / 2), random.Next(thickness / 2, picturebox.Width - thickness / 2));
            pointtwo = new Point(random.Next(thickness / 2, picturebox.Width - thickness / 2 - pointone.X / 2), random.Next(thickness / 2, picturebox.Height - thickness / 2 - pointone.Y / 2));
            thickness = random.Next(3, 7);
            color = Color.FromArgb(random.Next(256), random.Next(256), random.Next(256));
        }
        public Rectangle(Point pointone, Point pointtwo, int thickness, Color color)
        {
            this.pointone = pointone;
            this.pointtwo = pointtwo;
            this.thickness = thickness;
            this.color = color;
        }
        public Rectangle(Rectangle rectangle)
        {
            pointone = rectangle.pointone;
            pointtwo = rectangle.pointtwo;
            thickness = rectangle.thickness;
            color = rectangle.color;
        }
        public override void draw(Graphics graphics)
        {
            Pen pen = new Pen(color, thickness);
            System.Drawing. Rectangle rectangle = new System.Drawing.Rectangle(pointone, new Size(pointtwo));
            graphics.DrawRectangle(pen, rectangle);
            pen.Dispose();
        }
    }
}
