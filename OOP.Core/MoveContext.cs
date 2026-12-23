using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.Core
{
    public class MoveContext
    {
        private HashSet<CShape> visited = new(ReferenceEqualityComparer.Instance);
        public List<CShape> Shapes = new();

        public void Include(CShape shape)
        {
            if (!visited.Add(shape))
            {
                return;
            }

            List<CShape> children = shape.GetChildren().ToList();

            if (children.Count == 0)
            {
                Shapes.Add(shape);
            }
            else
            {
                foreach (CShape child in children)
                {
                    Include(child);
                }
            }

            shape.NotifyMoveRequested(this);
        }

    }
}
