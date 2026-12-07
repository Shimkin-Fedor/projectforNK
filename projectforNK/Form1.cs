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
        bool jarvis = false;
        byte choice = 0;
        double cosfind(int ax, int ay, int bx, int by, int cx, int cy) // REWRITE FULLY (maybe even with some help)
        {
            int x1 = bx - ax;
            int y1 = by - ay;
            int x2 = cx - bx;
            int y2 = cy - by;
            return (bx-ax)*(cy-by)-(by-ay)*(cx-bx);
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Click(object sender, EventArgs e)
        {
            
            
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
                    double d = 0;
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
                    b = leftdown;
                    int ax = leftdown.x-100;
                    int ay = leftdown.y;
                    foreach (Shape s in Shapes)
                    {
                        if (s == b)
                            continue;
                        if (Shapes.IndexOf(s) == 0)
                        {
                            d = cosfind(ax, ay, b.x, b.y, s.x, s.y);
                            a = s;
                        }

                        if (cosfind(ax, ay, b.x, b.y, s.x, s.y) > d)
                        {
                            d = cosfind(ax, ay, b.x, b.y, s.x, s.y);
                            a = s;
                        }
                        
                    }
                    G.DrawLine(p, leftdown.x, leftdown.y, a.x, a.y);
                    G.DrawLine(p, leftdown.x, leftdown.y, ax, ay);
                    Console.WriteLine(Shapes.Count);
                    d = 0;
                    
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
                if (choice == 0)
                    Shapes.Add(new Circle(e.X, e.Y));
                else if (choice == 1)
                    Shapes.Add(new Square(e.X, e.Y));
                else
                    Shapes.Add(new Triangle(e.X, e.Y));
                this.Refresh();

                for (int i = 0; i < Shapes.Count; i++)
                {
                    Shapes[i].Pressed = false;
                    if (Hull.Count > 2)
                    {
                        if (!Hull.Contains(Shapes[i]))
                        {
                            Hull.Remove(Shapes[i]);
                            Shapes.RemoveAt(i);
                            i--;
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
                    s.x = e.X - s.dx;
                    s.y = e.Y - s.dy;
                    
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
                        i--;
                    }
                }
            }
            this.Refresh();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void circleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            choice = 0;
        }

        private void squareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            choice = 1;
        }

        private void triangleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            choice = 2;
        }

        private void ordinaryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            jarvis = false;
        }

        private void jarvisToolStripMenuItem_Click(object sender, EventArgs e)
        {
            jarvis = true;
        }
    }
}
