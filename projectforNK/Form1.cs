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
        public List<Shape> Hull = new List<Shape>();
        private int x;
        private int y;
        private double r;
        bool jarvis = true;

        double cosfind(Shape a, Shape b, bool start)
        {
            int x1;
            int y1;
            int x2;
            int y2;

            if (start)
            {
                x1 = -100;
                y1 = 0;
                x2 = b.x - a.x;
                y2 = b.y + a.y;
            }
            else
            {
                x1 = a.x;
                y1 = a.y;
                x2 = b.x - a.x;
                y2 = b.y + a.y;
            }
            

            return (x1 * x2 + y1 * y2) / (Math.Sqrt(x1 * x1 + y1 * y1) * Math.Sqrt(x2 * x2 + y2 * y2));
        }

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
            Hull.Clear();
            int D = 0;
            int left = 0;
            int right = 0;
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
            if (Shapes.Count > 2)
            {
                if (jarvis)
                {
                    Shape leftdown = Shapes[0];
                    Shape a = Shapes[1];
                    Shape b = Shapes[2];
                    Point newp = new Point();
                    double d = 1.0;
                    foreach (Shape s in Shapes)
                    {
                         if (s.y > leftdown.y)
                        {
                            leftdown = s;
                        }
                         else if (s.y == leftdown.y && s.x < leftdown.x)
                        {
                            leftdown = s;
                        }
                    }


                    G.DrawEllipse(p, leftdown.x - 15, leftdown.y - 15, 30, 30);
                    a = leftdown;
                    foreach (Shape s in Shapes)
                    {
                        if (cosfind(a, s, true) < d)
                        {
                            d = cosfind(a, s, true);
                            b = s;
                        }
                        
                    }
                    G.DrawLine(p, leftdown.x, leftdown.y, b.x, b.y);
                    int i = 0;
                    a = b;
                    d = 1.0;
                    foreach (Shape s in Shapes)
                    {
                        if (cosfind(a, s, false) < d)
                        {
                            d = cosfind(a, s, false);
                            b = s;
                        }
                        Console.WriteLine(cosfind(a, s, false));

                    }
                    G.DrawLine(p, a.x, a.y, b.x, b.y);

                    a = b;
                    d = 1.0;
                    foreach (Shape s in Shapes)
                    {
                        if (cosfind(a, s, false) < d)
                        {
                            d = cosfind(a, s, false);
                            b = s;
                        }
                        Console.WriteLine(cosfind(a, s, false));

                    }
                    G.DrawLine(p, a.x, a.y, b.x, b.y);
                    /*
                    while (b != a)
                    {
                        if (i > 5) break;
                        d = 1.0;
                        a = b;
                        foreach (Shape s in Shapes)
                        {
                            if (cosfind(a, s, false) < d)
                            {
                                d = cosfind(a, s, false);
                                b = s;
                            }

                        }
                        G.DrawLine(p, a.x, a.y, b.x, b.y);
                        i++;
                    }
                    */
                }
                else
                {
                    for (int i = 0; i < Shapes.Count - 1; i++)
                    {
                        for (int j = i + 1; j < Shapes.Count; j++)
                        {
                            left = 0;
                            right = 0;
                            Shape a = Shapes[i];
                            Shape b = Shapes[j];
                            foreach (Shape c in Shapes)
                            {
                                if (c == a || c == b) continue;
                                D = (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
                                if (D > 0) left++;
                                else if (D < 0) right++;

                            }
                            if (left == 0 || right == 0)
                            {
                                G.DrawLine(p, a.x, a.y, b.x, b.y);
                                if (!Hull.Contains(a)) Hull.Add(a);
                                if (!Hull.Contains(b)) Hull.Add(b);

                            }
                        }


                    }
                }
            }
            
            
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
                this.Refresh();

                for (int i = 0; i < Shapes.Count; i++)
                {
                    Shapes[i].Pressed = false;
                    if (Hull.Count > 2)
                    {
                        if (!Hull.Contains(Shapes[i]))
                        {
                            
                            Shapes.RemoveAt(i);
                        }
                    }
                }
                
                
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
            
            for (int i = 0; i < Shapes.Count; i++)
            {
                Shapes[i].Pressed = false;
                if (Hull.Count > 2)
                {
                    if (!Hull.Contains(Shapes[i]))
                    {
                        Hull.Remove(Shapes[i]);
                        Shapes.RemoveAt(i);
                    }
                }
            }
            this.Refresh();
        }
    }
}
