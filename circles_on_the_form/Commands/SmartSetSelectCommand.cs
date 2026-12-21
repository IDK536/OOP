using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOP.Core;
using OOP.DefaultShapes;

namespace circles_on_the_form.Commands
{
    public class SmartSetSelectCommand: Command
    {
        private int x;
        private int y;
        private List<CShape> selections = new();
        private List<CShape> unselections = new();

        public SmartSetSelectCommand(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
        private SmartSetSelectCommand(SmartSetSelectCommand command)
        {
            this.x = command.x;
            this.y = command.y;
        }
        public override bool Execute(Storage storage)
        {

            for (int i = 0; i < storage.GetCount(); i++)
            {
                if (!storage[i].In(x, y) && storage[i].IsSelected)
                {
                    unselections.Add(storage[i]);
                    storage[i].IsSelected = false;
                }
                else if (storage[i].In(x, y) && !storage[i].IsSelected)
                {
                    selections.Add(storage[i]);
                    storage[i].IsSelected = true;
                }

                RecursionUnselect(storage[i]);
            }

            if (selections.Count > 0 || unselections.Count > 0)
            {
                return true;
            }

            return false;
        }
        public override void UnExecute()
        {
            for (int i = 0; i < selections.Count; i++)
            {
                selections[i].IsSelected = false;
            }
            for (int i = 0;i < unselections.Count; i++)
            {
                unselections[i].IsSelected = true;
            }
        }

        public override Command Clone()
        {
            return new SmartSetSelectCommand(this);
        }

        private void RecursionUnselect(CShape shape)
        {
            foreach (CShape child in shape.GetChildren())
            {
                if (child.IsSelected)
                {
                    unselections.Add(child);
                    child.IsSelected = false;
                }

                RecursionUnselect(child);
            }
        }
    }
}
