using circles_on_the_form.Shape;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace circles_on_the_form.Commands
{
    internal class UnGroupCommand: Command
    {
        private Storage? storage;
        private List<CShapeWithIndex> selections = new();

        public override bool Execute(Storage storage)
        {
            this.storage = storage;

            for (int i = 0; i < storage.GetCount(); ++i)
            {
                if (storage[i].IsSelected && storage[i] is CGroup group)
                {
                    for (int j = 0; j < group.GetCount(); ++j)
                    {
                        group[j].IsSelected = true;
                        storage.Add(group[j]);
                        --j;
                    }

                    selections.Add(new CShapeWithIndex(group, i));

                    --i;

                    storage.Remove(group);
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
            for (int i = selections.Count - 1; i >= 0; --i)
            {
                var entry = selections[i];
                var group = (CGroup)entry.shape;

                for (int j = 0; j < group.GetCount(); ++j)
                {
                    CShape child = group[j];
                    storage!.Remove(child);
                    child.IsSelected = false;
                }

                group.IsSelected = true;
                entry.InsertIn(storage!);
            }
        }

        public override Command Clone()
        {
            return new UnGroupCommand();
        }
    }
}
