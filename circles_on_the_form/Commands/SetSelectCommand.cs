using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using circles_on_the_form.Shape;

namespace circles_on_the_form.Commands
{
    internal class SetSelectCommand: Command
    {
        private int x;
        private int y;
        private List<CShape> selections = new();

        public SetSelectCommand(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        private SetSelectCommand(SetSelectCommand command)
        {
            this.x = command.x;
            this.y = command.y;
        }
        public override bool Execute(Storage storage)
        {
            for (int i = 0; i < storage.GetCount(); i++)
            {
                if (storage[i].In(x, y) && !storage[i].IsSelected)
                {
                    selections.Add(storage[i]);

                    storage[i].IsSelected = true;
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
            for (int i = 0;i < selections.Count; i++)
            {
                selections[i].IsSelected = false;
            }
        }

        public override Command Clone()
        {
            return new SetSelectCommand(this);
        }
    }
}
