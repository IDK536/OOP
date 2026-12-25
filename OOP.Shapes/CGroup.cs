using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOP.Core;

namespace OOP.DefaultShapes
{
    public class CGroup : CShape
    {
        internal const string typeName = "Group";

        override public string TypeName => typeName;

        private List<CShape> shapes = new();

        public CGroup() { }

        private CGroup(CGroup group)
        {
            foreach (var shape in group.shapes)
            {
                Add(shape.Clone());
            }
        }

        public void Add(CShape shape)
        {
            if (shape.Parent != null)
            {
                throw new Exception(
                    "Фигура уже находится в группе.");
            }

            shapes.Add(shape);
            shape.Parent = this;
        }


        public CShape this[int index] => shapes[index];

        public int GetCount() => shapes.Count;
        public bool IsEmpty() => shapes.Count == 0;

        public void Remove(CShape shape)
        {
            if (shapes.Remove(shape))
            {
                shape.Parent = null;
            }
        }

        public override bool In(int x, int y)
        {
            for (int i = 0; i < shapes.Count; ++i)
            {
                if (shapes[i].In(x, y)) return true;
            }

            return false;
        }

        public override void Move(int deltaX, int deltaY)
        {
            for (int i = 0; i < shapes.Count; ++i)
            {
                shapes[i].Move(deltaX, deltaY);
            }
        }

        public override void SetColor(Color color)
        {
            for (int i = 0; i < shapes.Count; ++i)
            {
                shapes[i].SetColor(color);
            }
        }

        public override void Draw(Graphics g)
        {
            for (int i = 0; i < shapes.Count; ++i)
            {
                shapes[i].Draw(g);
            }

            if (IsSelected)
            {
                Rectangle bounds = GetBounds();
                using var pen = new Pen(Color.Blue, 1)
                {
                    DashStyle = DashStyle.Dash
                };
                bounds.Inflate(4, 4);
                g.DrawRectangle(pen, bounds);
            }
        }

        public override Rectangle GetBounds()
        {
            Rectangle maxBounds = shapes[0].GetBounds();
            for (int i = 1; i < shapes.Count; ++i)
            {
                Rectangle bounds = shapes[i].GetBounds();
                maxBounds = Rectangle.Union(bounds, maxBounds);
            }

            return maxBounds;
        }

        public override void Scale(int scale)
        {
            for (int i = 0; i < shapes.Count; ++i)
            {
                shapes[i].Scale(scale);
            }
        }

        public override bool InWindow(Rectangle bounds)
        {
            if (shapes.Count == 0)
                return false;

            for (int i = 0; i < shapes.Count; ++i)
            {
                if (!shapes[i].InWindow(bounds))
                    return false;
            }

            return true;
        }

        public override void Save(StreamWriter writer)
        {
            writer.WriteLine(typeName);
            writer.WriteLine(shapes.Count);
            for (int i = 0; i < shapes.Count; ++i)
            {
                shapes[i].Save(writer);
            }
        }

        public override void Load(StreamReader reader, IShapeFactory factory)
        {
            string countLine = reader.ReadLine()!;

            if (!int.TryParse(countLine, out int count) || count <= 0)
                throw new Exception("Некорректное количество фигур в группе");

            for (int i = 0; i < count; ++i)
            {
                string? type = reader.ReadLine()!;
                if (type == null || type.Trim() == "")
                {
                    throw new Exception("Некоректная запись фигуры");
                }

                CShape shape = factory.CreateShape(type);

                shape.Load(reader, factory);
                Add(shape);
            }
        }

        public override IEnumerable<CShape> GetChildren()
        {
            foreach (var shape in shapes)
            {
                yield return shape;
            }
        }

        public override CShape Clone()
        {
            return new CGroup(this);
        }
    }
}
