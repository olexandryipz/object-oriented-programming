using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace SimpleClassLibraryShape
{
    public class Line : Dot
    {
        protected int thickness;
        protected Point pointone;
        protected Point pointtwo;
        public Line()
        { 
            Random random = new Random();
            x = random.Next(250);
            y = random.Next(250);
            thickness = random.Next(5, 10);
            color = Color.FromArgb(random.Next(256), random.Next(256), random.Next(256));
        }
        public Line(PictureBox picturebox)
        {
            Random random = new Random();
            pointone = new Point(random.Next(thickness / 2, picturebox.Width - thickness / 2), random.Next(thickness / 2, picturebox.Height - thickness / 2));
            pointtwo = new Point(random.Next(thickness / 2, picturebox.Width - thickness / 2), random.Next(thickness / 2, picturebox.Height - thickness / 2));
            thickness = random.Next(3, 7);
            color = Color.FromArgb(random.Next(256), random.Next(256), random.Next(256));
        }
        public Line(Point pointone, Point pointtwo, int thickness, Color color)
        {
            this.pointone = pointone;
            this.pointtwo = pointtwo;
            this.thickness = thickness;
            this.color = color;
        }
        public Line(Line line)
        {
            pointone = line.pointone;
            pointtwo = line.pointtwo;
            thickness = line.thickness;
            color = line.color;
        }
        public override void draw(Graphics graphics)
        {
            Pen pen = new Pen(color, thickness);
            graphics.DrawLine(pen, pointone, pointtwo);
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
        public void setpointone(int pointonex, int pointoney)
        {
            pointone = new Point(pointonex, pointoney);
        }
        public void setpointtwo(int pointtwox, int pointtwoy)
        {
            pointtwo = new Point(pointtwox, pointtwoy);
        }
    }
}
