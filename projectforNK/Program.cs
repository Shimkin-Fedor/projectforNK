using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace projectforNK
{
    public abstract class Shape
    {
        public static int r = 150;
        public static int[] colour = { 134, 89, 205 };
        public int x; // возможно здесь уместнее protected,
        public int y; // но я не уверен
        public int dx;
        public int dy;
        public bool Pressed;

        
        public Shape(int xx, int yy)
        {
            x = xx;
            y = yy;
        }
        static Shape()
        {
            
        }
        public abstract void Draw(Graphics G);
        public abstract bool isPressed(int px, int py);

    }
    public class Circle : Shape
    {
        public Circle(int xx, int yy) : base(xx, yy) 
        {
            x = xx;
            y = yy;
        }
        public override void Draw(Graphics G)
        {
            Pen p1 = new Pen(Color.FromArgb(255, colour[0], colour[1], colour[2]));
            G.DrawEllipse(p1, x-r/2, y-r/2, r, r);
        }
        public override bool isPressed(int px, int py)
        {
            if (Math.Pow(x-px, 2) + Math.Pow(y - py, 2) <= Math.Pow(r / 2, 2))
            {
                return true;
            }
            return false;
        }
    }
    public class Square : Shape
    {
        private int _r = (int)(r / Math.Sqrt(2));

        public Square(int xx, int yy) : base(xx, yy)
        {
            x = xx;
            y = yy;
        }
        public override void Draw(Graphics G)
        {
            
            Pen p2 = new Pen(Color.FromArgb(255, colour[0], colour[1], colour[2]));
            G.DrawRectangle(p2, x-_r/2, y-_r/2, _r, _r);
        }
        public override bool isPressed(int px, int py)
        {
            if (px >= x-_r/2 && px <= x + _r/2 && py >= y - _r/2 && py <= y + _r/2)
            {
                return true;
            }
            return false;
        }
    }
    public class Triangle : Shape
    {
        public Point p0;
        Point p1;
        Point p2;
        public Triangle(int xx, int yy) : base(xx, yy)
        {
            x = xx;
            y = yy;
            double cos30 = Math.Cos(3.14 / 6);
            double sin30 = Math.Sin(3.14 / 6);
            p0 = new Point((int)(x - r / 2 * cos30), (int)(y + r / 2 * sin30));
            p1 = new Point((int)(x + r / 2 * cos30), (int)(y + r / 2 * sin30));
            p2 = new Point(x, (int)(y - r / 2));
        }

        
        public override void Draw(Graphics G)
        {
            double cos30 = Math.Cos(3.14 / 6);
            double sin30 = Math.Sin(3.14 / 6);
            p0 = new Point((int)(x - r / 2 * cos30), (int)(y + r / 2 * sin30));
            p1 = new Point((int)(x + r / 2 * cos30), (int)(y + r / 2 * sin30));
            p2 = new Point(x, (int)(y - r / 2));

            Pen p3 = new Pen(Color.FromArgb(255, colour[0], colour[1], colour[2]));
            /*
            G.DrawLine(p3, (int)(x - r / 2 * cos30), (int)(y + r / 2 * sin30), (int)(x + r / 2 * cos30), (int)(y + r / 2 * sin30));
            G.DrawLine(p3, (int)(x - r / 2 * cos30), (int)(y + r / 2 * sin30), x, (int)(y - r / 2));
            G.DrawLine(p3, (int)(x + r / 2 * cos30), (int)(y + r / 2 * sin30), x, (int)(y - r / 2));*/
            G.DrawLine(p3, p0.X, p0.Y, p1.X, p1.Y);
            G.DrawLine(p3, p1.X, p1.Y, p2.X, p2.Y);
            G.DrawLine(p3, p0.X, p0.Y, p2.X, p2.Y);
        }
        
        private int getArea(Point p0, Point p1, Point p2)
        {
            return Math.Abs(
                p0.X * (p1.Y - p2.Y) +
                p1.X * (p2.Y - p0.Y) +
                p2.X * (p0.Y - p1.Y)
                ) / 2;
        }

        public override bool isPressed(int px, int py)
        {
            Point cursor = new Point(px, py);
            int sum = getArea(p0, cursor, p1) + getArea(p1, cursor, p2) + getArea(p2, cursor, p0);
            return sum <= getArea(p0, p1, p2);
        }
    }
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
