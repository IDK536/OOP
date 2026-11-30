using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace circles_on_the_form
{
    internal class DrawCommand: Command
    {
        private List<CShape> shapes;

        private List<CShape> selections;

        private List<CShape> selectionsInForm;

        public DrawCommand(List<CShape> shapes, List<CShape> selectionsInForm)
        {
            this.shapes = shapes;
            this.selectionsInForm = selectionsInForm;
        }

        public override void Execute(List<CShape> shapes)
        {


            for (int i = 0; i < shapes.Count; i++)
            {
                selections.Add(shapes[i]);

                this.shapes.Add(shapes[i]);
            }
        }

        public override void UnExecute()
        {
            for (int i = 0; i != shapes.Count; i++)
            {
                shapes.Remove(selections[i]);
            }
        }
    }
}
