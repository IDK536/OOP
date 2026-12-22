using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOP.Core;

namespace circles_on_the_form.Commands.TreeNode
{
    public class SetSelectShapeCommand: Command
    {
        private CShape shape;
        private bool isSel = false;

        public SetSelectShapeCommand(CShape shape)
        {
            this.shape = shape;
        }

        public SetSelectShapeCommand(SetSelectShapeCommand command)
        {
            shape = command.shape;
        }

        public override bool Execute(Storage storage)
        {
            isSel = shape.IsSelected;

            shape .IsSelected = true;


            if (!isSel)
            {
                return true;
            }

            return false;
        }

        public override void UnExecute()
        {
            shape.IsSelected = isSel;
        }

        public override Command Clone()
        {
            return new SetSelectShapeCommand(this);
        }
    }
}
