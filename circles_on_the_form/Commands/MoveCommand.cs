using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using circles_on_the_form.Shape;

namespace circles_on_the_form.Commands
{
    internal class MoveCommand : Command
    {
        private int deltaX;
        private int deltaY;

        private List<CShape> selections = new();
        public MoveCommand(int deltaX, int deltaY)
        {
            this.deltaX = deltaX;
            this.deltaY = deltaY;
        }

        private MoveCommand(MoveCommand command)
        {
            this.deltaX = command.deltaX;
            this.deltaY = command.deltaY;
        }

        public override bool Execute(Storage storage)
        {
            for (int i = 0; i < storage.GetCount(); ++i)
            {
                if (storage[i].IsSelected)
                {
                    selections.Add(storage[i]);
                    storage[i].Move(deltaX, deltaY);
                    if (!storage[i].InWindow(storage.bounds))
                    {
                        for (int j = 0; j < selections.Count; ++j)
                        {
                            selections[j].Move(-deltaX, -deltaY);
                        }
                        return false;
                    }
                }
            }

            if (selections.Count > 0)
            {
                return true;
            }

            return false;
        }

        public override void UnExecute()
        {
            for (int i = 0; i < selections.Count; i++)
            {
                selections[i].Move(-deltaX, -deltaY);
            }
        }

        public override Command Clone()
        {
            return new MoveCommand(this);
        }
    }

}

