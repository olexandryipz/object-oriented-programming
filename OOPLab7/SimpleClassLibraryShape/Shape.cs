using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
namespace SimpleClassLibraryShape
{
    public abstract class Shape
    {
        protected int x;
        protected int y;
        protected Color color = Color.Red;
        protected Graphics graphics;
        public Shape()
        {

        }
        public Shape(int x, int y, Color color, Graphics graphics)
        {
            this.x = x;
            this.y = y;
            this.color = color;
            this.graphics = graphics;
        }
        public Shape(int x, int y, Color color)
        {
            this.x = x;
            this.y = y;
            this.color = color;
        }
        public Shape(Shape shape)
        {
            x = shape.x;
            y = shape.y;
            color = shape.color;
            graphics = shape.graphics;
        }
        public void setcoordinates(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
        public void setcolor(Color color)
        {
            this.color = color;
        }
        public int getx()
        {
            return x;
        }
        public int gety()
        {
            return y;
        }
        public abstract void draw(Graphics graphics);
    }
}
