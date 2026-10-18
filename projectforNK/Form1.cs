using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace projectforNK
{
    public partial class Form1 : Form
    {
        public List<Shape> Shapes = new List<Shape>();
        private int x;
        private int y;
        private double r;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Click(object sender, EventArgs e)
        {
            Circle c1 = new Circle(100, 200);
            
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics G = e.Graphics;
            Pen p = new Pen(Color.Red);

            foreach (Shape s in Shapes)
            {
                s.Draw(G);
            }
            
            // G.DrawLine(p, 124, 124, 456, 789);
            /*
            Circle c = new Circle(100, 200);
            c.Draw(G);
            Square s = new Square(100, 200);
            s.Draw(G);
            Triangle t = new Triangle(100, 200);
            t.Draw(G);
            Circle Mamin_Krug = new Circle(666, 333);
            Mamin_Krug.Draw(G); */

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            bool creating = true;
            foreach (Shape s in Shapes)
            {
                if (s.isPressed(e.X, e.Y))
                {
                    s.Pressed = true;
                    creating = false;
                    int x = s.x;
                    int y = s.y;
                    int r = Shape.r;
                    s.dx = e.X - s.x;
                    s.dy = e.Y - s.y;
                }
            }
            if (creating)
            {
                Shapes.Add(new Triangle(e.X, e.Y));
            }
            else
            {
                Console.WriteLine(x - e.X);
                Console.WriteLine(Math.Pow(r / 2, 2));
            }
            this.Refresh();
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            foreach (Shape s in Shapes)
            {
                if (s.Pressed)
                {
                    Console.WriteLine($"{s.x}, {s.y}");
                    s.x = e.X - s.dx;
                    s.y = e.Y - s.dy;
                    
                    Console.WriteLine($"{s.dx}, {s.dy}");
                }
            }
            this.Refresh();
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            foreach (Shape s in Shapes)
            {
                s.Pressed = false;
                Console.WriteLine($"{s.x} {s.y}");
            }
            this.Refresh();
        }
    }
}
