using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using circles_on_the_form.Shape;

namespace circles_on_the_form.Commands
{
    internal class SetUnselectCommand: Command
    {
        private List<CShape> selections = new();

        public SetUnselectCommand() { }
        private SetUnselectCommand(SetUnselectCommand command) { }
        public override bool Execute(Storage storage)
        {
            for (int i = 0; i < storage.GetCount(); i++)
            {
                if (storage[i].IsSelected)
                {
                    selections.Add(storage[i]);
                    storage[i].IsSelected = false;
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
                selections[i].IsSelected = true;
            }
        }

        public override Command Clone()
        {
            return new SetUnselectCommand(this);
        }
    }
}
