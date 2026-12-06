using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using circles_on_the_form.Shape;

namespace circles_on_the_form.Commands
{
    internal class GroupCommand: Command
    {
        private Storage? storage;
        private CGroup? selection;
        private List<CShapeWithIndex> selections = new();

        public override bool Execute(Storage storage)
        {
            this.storage = storage;

            CGroup group = new CGroup();
            for (int i = 0; i < storage.GetCount(); ++i)
            { 
                if (storage[i].IsSelected)
                {
                    group.Add(storage[i]);

                    selections.Add(new CShapeWithIndex(storage[i], storage.IndexOf(storage[i])));

                    storage.Remove(storage[i]);

                    --i;
                }
            }
            this.selection = group;

            if (!group.IsEmpty())
            {
                group.IsSelected = true;
                return true;
            }

            return false;
        }

        public override void UnExecute()
        {
            storage!.Remove(selection!);

            for (int i = 0; i <  selections.Count; ++i)
            {
                selections[i].InsertIn(storage!);
            }
        }

        public override Command Clone()
        {
            return new GroupCommand();
        }
    }
}
