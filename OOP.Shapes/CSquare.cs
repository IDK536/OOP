using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOP.Core;

namespace OOP.DefaultShapes
{
    internal class CSquare: CShape
    {
        internal const string typeName = "Square";
        override public string TypeName => typeName;

        private int width = 60;
        private Point[] points = new Point[4];

        public CSquare(int x, int y)
        {
            point.X = x;
            point.Y = y;
            UpdatePoints();
        }

        private CSquare(CSquare square)
        {
            point = square.point;
            width = square.width;
            color = square.color;
            UpdatePoints();
        }

        public override bool In(int x, int y)
        {
            if (x >= point.X - width / 2 && x <= point.X + width / 2 &&
                y >= point.Y - width / 2 && y <= point.Y + width / 2)
            {
                return true;
            }
            return false;
        }

        public override Rectangle GetBounds()
        {
            int left = point.X - width / 2;
            int top = point.Y - width / 2;
            Rectangle bounds = new Rectangle(left, top, width, width);

            return bounds;
        }

        public override void Draw(Graphics g)
        {
            var bounds = GetBounds();

            using var brush = new SolidBrush(color);
            g.FillRectangle(brush, bounds);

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
            width += scale;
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
            writer.WriteLine($"{point.X} {point.Y} {width} {color.ToArgb()}");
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
            width = int.Parse(data[2]);
            color = Color.FromArgb(int.Parse(data[3]));
        }


        private void UpdatePoints()
        {
            points[0] = new Point(point.X - width / 2, point.Y - width / 2);
            points[1] = new Point(point.X + width / 2, point.Y - width / 2);
            points[2] = new Point(point.X + width / 2, point.Y + width / 2);
            points[3] = new Point(point.X - width / 2, point.Y + width / 2);
        }

        public override CShape Clone()
        {
            return new CSquare(this);
        }

    }
}