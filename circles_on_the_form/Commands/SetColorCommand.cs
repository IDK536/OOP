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

        private SetColorCommand(SetColorCommand command)
        {
            this.color = command.color;
        }

        public override bool Execute(Storage storage)
        {
            for (int i = 0; i < storage.GetCount(); ++i)
            {
                if (storage[i].IsSelected)
                {
                    selections.Add(new  ShapeWithPrevColor(storage[i], storage[i].color));
                    storage[i].SetColor(color);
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

        public override Command Clone()
        {
            return new SetColorCommand(this);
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
                shape.SetColor(color);
            }
        }
    }
}
