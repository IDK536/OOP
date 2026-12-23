using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace OOP.Core
{
    abstract public class CShape
    {
        abstract public string TypeName { get; }

        public CShape? Parent;

        protected int penThickness = 1;
        protected Point point;
        public Color color { get; protected set; } = Color.Black;

        public bool IsSelected { get; set; } = false;

        public event Action<MoveContext>? MoveRequested;
        public CShape GetTopLevelOwner()
        {
            CShape current = this;

            while (current.Parent != null)
            {
                current = current.Parent;
            }

            return current;
        }
        internal void NotifyMoveRequested(MoveContext context)
        {
            MoveRequested?.Invoke(context);
        }

        virtual public void SetColor(Color color)
        {
            this.color = color;
        }
        public virtual bool InWindow(Rectangle bounds)
        {
            Rectangle shapeBounds = GetBounds();
            if (shapeBounds.Width > 0 && shapeBounds.Height > 0 &&
                shapeBounds.Left >= 0 && shapeBounds.Right <= bounds.Width &&
                shapeBounds.Top >= 0 && shapeBounds.Bottom <= bounds.Height)
            {
                return true;
            }
            return false;
        }

        abstract public Rectangle GetBounds();

        abstract public bool In(int x, int y);

        abstract public void Draw(Graphics g);
        
        virtual public void Move(int deltaX, int deltaY)
        {
            point.X += deltaX;
            point.Y += deltaY;
        }
        abstract public void Scale(int scale);

        abstract public void Save(StreamWriter writer);
        abstract public void Load(StreamReader reader, IShapeFactory factory);

        public virtual IEnumerable<CShape> GetChildren()
        {
            return Enumerable.Empty<CShape>();
        }
        abstract public CShape Clone();
    }
}
