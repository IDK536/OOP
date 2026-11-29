using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace circles_on_the_form
{
    internal class AddToGroupCommand: Command
    {
        CGroup group;
        CShape selection;
        public AddToGroupCommand(CGroup group)
        {
            this.group = group;
        }

        public override void Execute(CShape shape)
        {
            selection = shape;
            group.Add(shape);
        }

        public override void UnExecute()
        {
            group.Remove(selection);
        }
    }
}
