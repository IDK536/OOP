using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing.Drawing2D;

namespace OOP.Core
{
    public class CArrow
    {
        public CShape Source { get; }
        public CShape Target { get; }
        public CArrow(CShape? source, CShape? target)
        {
            if (source == null) throw new ArgumentNullException("Начальная фигура не существует");
            if (target == null) throw new ArgumentNullException("Конечная фигура не существует");

            if (source == target) throw new ArgumentException("Нельзя соединить фигуру саму с собой.");

            Source = source;
            Target = target;
        }

        public void Draw(Graphics g)
        {
            CShape source = Source.GetTopLevelOwner();
            CShape target = Target.GetTopLevelOwner();

            if (source == target)
            {
                return;
            }

            Point start = GetCenter(source);
            Point end = GetCenter(target);

            if (start == end)
            {
                return;
            }

            using Pen pen = new Pen(Color.Black, 2);

            pen.EndCap = LineCap.ArrowAnchor;

            g.DrawLine(pen, start, end);
        }

        internal void Subscribe()
        {
            Source.MoveRequested += OnSourceMove;
        }

        internal void Unsubscribe()
        {
            Source.MoveRequested -= OnSourceMove;
        }

        private void OnSourceMove(MoveContext context)
        {
            context.Include(Target.GetTopLevelOwner());
        }

        private Point GetCenter(CShape shape)
        {
            Rectangle bounds = shape.GetBounds();

            return new Point(
                bounds.X + bounds.Width / 2,
                bounds.Y + bounds.Height / 2);
        }
    }
}
