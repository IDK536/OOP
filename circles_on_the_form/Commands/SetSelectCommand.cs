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
        private List<CShape> selections;

        public SetSelectCommand(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public override bool Execute(List<CShape> shapes)
        {
            for (int i = 0; i < shapes.Count; i++)
            {
                if (shapes[i].In(x, y))
                {
                    selections.Add(shapes[i]);

                    shapes[i].IsSelected = true;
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
    }
}
