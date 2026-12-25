using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOP.Core;

namespace OOP.DefaultShapes
{
    internal class CTriangle: CShape
    {
        internal const string typeName = "Triangle";
        override public string TypeName => typeName;

        private int radius = 30;
        Point[] points = new Point[3];

        public CTriangle(int x, int y) 
        {
            point.X = x;
            point.Y = y;
            UpdatePoints();
        }

        private CTriangle(CTriangle triangle)
        {
            point = triangle.point;
            radius = triangle.radius;
            color = triangle.color;
            UpdatePoints();
        }

        public override bool In(int x, int y)
        {
            PointF p = new PointF(x, y);
            double a = Cross(points[0], points[1], p);
            double b = Cross(points[1], points[2], p);
            double c = Cross(points[2], points[0], p);

            bool negative = a < 0 || b < 0 || c < 0;
            bool positive = a > 0 || b > 0 || c > 0;

            return !(negative && positive);
        }

        public override Rectangle GetBounds()
        {
            int left = point.X - radius;
            int top = point.Y - radius;
            Rectangle bounds = new Rectangle(left, top, radius * 2, radius + radius / 2);

            return bounds;
        }

        public override void Draw(Graphics g)
        {
            var bounds = GetBounds();

            using var brush = new SolidBrush(color);
            g.FillPolygon(brush, points);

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
            UpdatePoints();
        }

        public override void Move(int deltaX, int deltaY)
        {
            point.X += deltaX;
            point.Y += deltaY;
            UpdatePoints();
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

            UpdatePoints();
        }



        private double Cross(PointF a, PointF b, PointF p)
        {
            return (b.X - a.X) * (p.Y - a.Y)
                 - (b.Y - a.Y) * (p.X - a.X);
        }

        private void UpdatePoints()
        {
            points[0] = new Point(point.X, point.Y - radius);
            points[1] = new Point(point.X - radius, point.Y + radius / 2);
            points[2] = new Point(point.X + radius, point.Y + radius / 2);
        }

        public override CShape Clone()
        {
            return new CTriangle(this);
        }
    }
}
