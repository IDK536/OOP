using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOP.Core;

namespace circles_on_the_form.Commands
{
    public class DrawCommand: Command
    {
        private Storage? storage;

        private CShape? shape;
        List<CShape> unselections = new List<CShape>();
        public DrawCommand(CShape shape)
        {
            this.shape = shape;
        }

        private DrawCommand(DrawCommand Command) {}

        public override bool Execute(Storage storage)
        {
            if (shape == null || !shape.InWindow(storage.bounds))
            {
                return false;
            }

            foreach (CShape shape in storage.GetRecursionShapes())
            {
                if (shape.IsSelected && shape != this.shape)
                {
                    unselections.Add(shape);
                    shape.IsSelected = false;
                }
            }

            this.storage = storage;

            storage.Add(shape);

            return true;
        }

        public override void UnExecute()
        {
            storage!.Remove(shape!);
            for (int i = 0; i < unselections.Count; ++i)
            {
                unselections[i].IsSelected = true;
            }
        }

        public override Command Clone()
        {
            return new DrawCommand(this);
        }
    }
}
