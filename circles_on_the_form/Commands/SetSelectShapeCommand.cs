using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOP.Core;

namespace circles_on_the_form.Commands
{
    public class SetSelectShapeCommand: Command
    {
        private CShape shape;
        private List<CShape> unselections = new();
        private bool isSel = false;

        public SetSelectShapeCommand(CShape shape)
        {
            this.shape = shape;
        }

        public SetSelectShapeCommand(SetSelectShapeCommand command)
        {
            this.shape = command.shape;
        }

        public override bool Execute(Storage storage)
        {
            isSel = shape.IsSelected;
            for (int i = 0; i < storage.GetCount(); ++i)
            {
                if (storage[i].IsSelected)
                {
                    unselections.Add(storage[i]);
                    storage[i].IsSelected = false;
                }
            }

            shape .IsSelected = true;


            if (unselections.Count > 0 || !isSel)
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
            return new SetSelectShapeCommand(this);
        }
    }
}
