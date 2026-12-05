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

        private List<CShape> selections;
        public MoveCommand(int deltaX, int deltaY)
        {
            this.deltaX = deltaX;
            this.deltaY = deltaY;
        }

        public override bool Execute(List<CShape> shapes)
        {
            for (int i = 0; i < shapes.Count; i++)
            {
                if (shapes[i].IsSelected)
                {
                    selections.Add(shapes[i]);
                    shapes[i].Move(deltaX, deltaY);
                }
            }

            if (shapes.Count > 0)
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
    }

}

