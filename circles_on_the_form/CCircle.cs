using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace circles_on_the_form
{
    internal class CCircle: CShape
    {

        public int radius = 50;

        public CCircle(int x, int y)
        {
            this.point.X = x;
            this.point.Y = y;
        }

        public override bool In(int x, int y)
        {
            int distance = (x - this.point.X) * (x - this.point.X) + (y - this.point.Y) * (y - this.point.Y);

            if (distance < radius * radius)
            { 
                return true;
            }
            return false;
        }

        protected override Rectangle GetBounds()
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

        public override void Move(int deltaX, int deltaY)
        {
            point.X += deltaX;
            point.Y += deltaY;
        }
    }
}
