using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using circles_on_the_form.Factory;
using circles_on_the_form.Shape;

namespace circles_on_the_form.Commands
{
    internal class DrawCommand: Command
    {
        private Storage? storage;

        private CShape? shape;
        List<CShape> selections = new List<CShape>();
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

            for (int i = 0; i < storage.GetCount(); ++i)
            {
                if (storage[i].IsSelected)
                {
                    storage[i].IsSelected = false;
                    selections.Add(storage[i]);
                }
            }

            this.storage = storage;

            storage.Add(shape);

            return true;
        }

        public override void UnExecute()
        {
            storage!.Remove(shape!);
            for (int i = 0; i < selections.Count; ++i)
            {
                selections[i].IsSelected = true;
            }
        }

        public override Command Clone()
        {
            return new DrawCommand(this);
        }
    }
}
