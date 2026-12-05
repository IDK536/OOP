using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using circles_on_the_form.Factory;
using circles_on_the_form.Shape;

namespace circles_on_the_form.Commands
{
    internal class DrawCommand: Command
    {
        private List<CShape> shapes;

        CShape shape;
        public DrawCommand(CShape shape)
        {
            this.shape = shape;
        }

        public override bool Execute(List<CShape> shapes)
        {
            this.shapes = shapes;
            if (shape == null)
            {
                return false;
            }
            shapes.Add(shape);

            return true;
        }

        public override void UnExecute()
        {
            shapes.Remove(shape);
        }
    }
}
