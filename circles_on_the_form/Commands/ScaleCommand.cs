using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using circles_on_the_form.Shape;

namespace circles_on_the_form.Commands
{
    internal class ScaleCommand: Command
    {
        private int scale; 
            
        private List<CShape> selections;

        public ScaleCommand(int scale)
        {
            this.scale = scale;
        }

        public override bool Execute(List<CShape> shapes)
        {
            for (int i = 0; i < shapes.Count; i++)
            {
                if (shapes[i].IsSelected)
                {
                    selections.Add(shapes[i]);

                    shapes[i].Scale(scale);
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
                selections[i].Scale(-scale);
            }
        }
    }
}
