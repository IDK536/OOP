using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOP.Core;
using OOP.DefaultShapes;

namespace OOP.GroupCommand
{
    public class GroupCommand: Command
    {
        private Storage? storage;
        private CGroup? selection;
        private List<CShapeWithIndex> selections = new();

        public override bool Execute(Storage storage)
        {
            this.storage = storage;

            for (int i = 0; i < storage.GetCount(); ++i)
            {
                if (storage[i].IsSelected)
                {
                    selections.Add(new CShapeWithIndex(storage[i], i));
                }
            }
            
            if (selections.Count < 2)
            {
                return false;
            }

            selection = new CGroup();

            foreach (CShapeWithIndex shapeWithI in selections)
            {
                CShape shape = shapeWithI.shape;

                storage.Remove(shape);

                shape.IsSelected = false;

                selection.Add(shape);
            }

            selection.IsSelected = true;

            storage.Add(selection);

            return true;
        }

        public override void UnExecute()
        {
            storage!.Remove(selection!);

            foreach (var selec in selections)
            {
                CShape shape = selec.shape;

                selection!.Remove(shape);

                shape.IsSelected = true;

                selec.InsertIn(storage);
            }
        }

        public override Command Clone()
        {
            return new GroupCommand();
        }
    }
}
