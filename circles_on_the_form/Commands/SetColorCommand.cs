using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using circles_on_the_form.Shape;

namespace circles_on_the_form.Commands
{
    internal class SetColorCommand: Command
    {
        private Color color;
        private List<ShapeWithPrevColor> selections = new();

        public SetColorCommand(Color color)
        {
            this.color = color;
        }

        public override bool Execute(List<CShape> shapes)
        {
            for (int i = 0; i < shapes.Count; ++i)
            {
                if (shapes[i].IsSelected)
                {
                    selections.Add(new  ShapeWithPrevColor(shapes[i], shapes[i].color);
                    shapes[i].color = color;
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
            for (int i = 0;i < selections.Count;i++)
            {
                selections[i].SwitchToPrevColor();
            }
        }

        private class ShapeWithPrevColor
        {
            private CShape shape;
            private Color color;

            public ShapeWithPrevColor(CShape shape, Color color)
            {
                this.shape = shape;
                this.color = color;
            }

            public void SwitchToPrevColor()
            {
                shape.color = color;
            }
        }
    }
}
