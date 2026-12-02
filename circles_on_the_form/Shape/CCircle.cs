using circles_on_the_form.Factory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace circles_on_the_form.Shape
{
    internal class CCircle: CShape
    {

        public int radius = 50;

        public CCircle(int x, int y)
        {
            point.X = x;
            point.Y = y;
        }

        public override bool In(int x, int y)
        {
            int distance = (x - point.X) * (x - point.X) + (y - point.Y) * (y - point.Y);

            if (distance < radius * radius)
            { 
                return true;
            }
            return false;
        }

        public override Rectangle GetBounds()
        {
            int left = point.X - radius;
            int top = point.Y - radius;
            Rectangle bounds = new Rectangle(left, top, radius * 2, radius * 2);

            return bounds;
        }

        public override void Draw(Graphics g)
        {
            if (IsSelected)
            {
                g.DrawEllipse(
                    Pens.Blue,
                    point.X - radius,
                    point.Y - radius,
                    radius * 2,
                    radius * 2
                );
            }
            else
            {
                g.DrawEllipse(
                    new Pen(color),
                    point.X - radius,
                    point.Y - radius,
                    radius * 2,
                    radius * 2
                );
            }
        }

        public override void Scale(int scale)
        {
            radius += scale;
        }

        public override void Save(StreamWriter writer)
        {
            writer.WriteLine("Circle");
            writer.WriteLine($"{point.X} {point.Y} {radius} {color.ToArgb()}");
        }

        public override void Load(StreamReader reader, IShapefactory factory)
        {
            string[] data = reader.ReadLine()!.Split();
            point.X = int.Parse(data[0]);
            point.Y = int.Parse(data[1]);
            radius = int.Parse(data[2]);
            color = Color.FromArgb(int.Parse(data[3]));
        }
    }
}
