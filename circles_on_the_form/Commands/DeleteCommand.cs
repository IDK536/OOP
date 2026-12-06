using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using circles_on_the_form.Shape;

namespace circles_on_the_form.Commands
{
    internal class DeleteCommand : Command
    {
        private Storage? storage;

        private List<CShapeWithIndex>? deleteShapes;

        public DeleteCommand() { }
        private DeleteCommand(DeleteCommand command) { }

        public override bool Execute(Storage storage)
        {
            this.storage = storage;
            for (int i = 0; i < storage.GetCount(); ++i)
            {
                if (storage[i].IsSelected)
                {
                    deleteShapes!.Add(new CShapeWithIndex(storage[i], this.storage.IndexOf(storage[i])));
                    this.storage.Remove(storage[i]);
                }
            }

            if (deleteShapes!.Count > 0)
            {
                return true;
            }

            return false;
        }

        public override void UnExecute()
        {
            for (int i = deleteShapes!.Count; i > 0; --i)
            {
                deleteShapes[i].InsertIn(storage!);
            }
        }

        public override Command Clone()
        {
            return new DeleteCommand(this);
        }
    }
}