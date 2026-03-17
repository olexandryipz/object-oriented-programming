using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
namespace SimpleClassLibraryShape
{
    public class Oval : Circle
    {
        protected int diameterx;
        protected int diametery;
        public Oval()
        {
            Random random = new Random();
            diameterx = random.Next(500);
            diametery = random.Next(500);
            x = random.Next(500 - diameterx);
            y = random.Next(500 - diametery);
            color = Color.FromArgb(random.Next(256), random.Next(256), random.Next(256));
        }
        public Oval(PictureBox picturebox)
        {
            Random random = new Random();
            diameterx = random.Next((picturebox.Height > picturebox.Width ? picturebox.Width : picturebox.Height));
            diametery = random.Next((picturebox.Height > picturebox.Width ? picturebox.Width : picturebox.Height));
            thickness = random.Next(3, 7);
            x = random.Next(picturebox.Width - diameterx);
            y = random.Next(picturebox.Height - diametery);
            color = Color.FromArgb(random.Next(256), random.Next(256), random.Next(256));
        }
        public Oval(Oval oval)
        {
            x = oval.x;
            y = oval.y;
            color = oval.color;
            thickness = oval.thickness;
        }
        public override void draw(Graphics graphics)
        {
            Pen pen = new Pen(color, thickness);
            graphics.DrawEllipse(pen, x, y, diameterx, diametery);
            pen.Dispose();
        }
        public int getdiameterx()
        {
            return diametery;
        }
        public int getdiametery()
        {
            return diametery;
        }
    }
}
