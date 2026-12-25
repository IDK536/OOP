using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOP.Core;

namespace OOP.DefaultShapes
{
    internal class CCircle: CShape
    {
        internal const string typeName = "Circle";
        override public string TypeName => typeName;

        public int radius = 30;

        public CCircle(int x, int y)
        {
            point.X = x;
            point.Y = y;
        }

        private CCircle(CCircle circle)
        {
            point = circle.point;
            radius = circle.radius;
            color = circle.color;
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
            var bounds = GetBounds();

            using var brush = new SolidBrush(color);
            g.FillEllipse(brush, bounds);

            if (IsSelected)
            {
                using var pen = new Pen(Color.Blue, 1)
                {
                    DashStyle = DashStyle.Dash
                };
                bounds.Inflate(4, 4);
                g.DrawRectangle(pen, bounds);
            }
        }

        public override void Scale(int scale)
        {
            radius += scale;
        }

        public override void Save(StreamWriter writer)
        {
            writer.WriteLine(typeName);
            writer.WriteLine($"{point.X} {point.Y} {radius} {color.ToArgb()}");
        }

        public override void Load(StreamReader reader, IShapeFactory factory)
        {
            string? line = reader.ReadLine();
            if (line == null || line.Trim() == "")
            {
                throw new Exception("Некоректная запись фигуры");
            }

            string[] data = line.Split();
            if (data.Length != 4)
            {
                throw new Exception("Некоректная запись фигуры");
            }

            point.X = int.Parse(data[0]);
            point.Y = int.Parse(data[1]);
            radius = int.Parse(data[2]);
            color = Color.FromArgb(int.Parse(data[3]));
        }

        public override CShape Clone()
        {
            return new CCircle(this);
        }
    }
}
