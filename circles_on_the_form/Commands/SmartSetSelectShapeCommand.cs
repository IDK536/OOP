using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOP.Core;

namespace circles_on_the_form.Commands
{
    public class SmartSetSelectShapeCommand: Command
    {
        private CShape shape;

        private List<CShape> unselections = new();
        private bool isSel = false;

        public SmartSetSelectShapeCommand(CShape shape)
        {
            this.shape = shape;
        }
        private SmartSetSelectShapeCommand(SmartSetSelectShapeCommand command)
        {
            this.shape = command.shape;
        }
        public override bool Execute(Storage storage)
        {
            isSel = shape.IsSelected;

            for (int i = 0; i < storage.GetCount(); i++)
            {
                if (storage[i].IsSelected && storage[i] != shape)
                {
                    unselections.Add(storage[i]);
                    storage[i].IsSelected = false;
                }
            }

            shape.IsSelected = true;

            if (!isSel || unselections.Count > 0)
            {
                return true;
            }

            return false;
        }

        public override void UnExecute()
        {
            for (int i = 0; i < unselections.Count; ++i)
            {
                unselections[i].IsSelected = true;
            }

            shape.IsSelected = isSel;
        }

        public override Command Clone()
        {
            return new SmartSetSelectShapeCommand(this);
        }
    }
}
