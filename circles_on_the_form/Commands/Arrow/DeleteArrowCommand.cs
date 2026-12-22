using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOP.Core;

namespace circles_on_the_form.Commands.Arrow
{
    internal class DeleteArrowCommand: Command
    {
        private Storage? storage;
        private CArrow arrow;
        private int index;

        public DeleteArrowCommand(CArrow arrow)
        {
            this.arrow = arrow;
        }
        private DeleteArrowCommand(DeleteArrowCommand command)
        {
            this.arrow = command.arrow;
        }
        public override bool Execute(Storage storage)
        {
            if (arrow == null) return false;

            index = storage.IndexOf(arrow);
            this.storage = storage;

            storage.Remove(arrow);

            return true;
        }

        public override void UnExecute()
        {
            storage?.Insert(index, arrow);
        }

        public override Command Clone()
        {
            return new DeleteArrowCommand(this);
        }
    }
}
