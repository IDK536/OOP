using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using OOP.Core;

namespace OOP.DefaultCommands
{
    public class MoveCommand : Command
    {
        private int deltaX;
        private int deltaY;

        private List<CShape> selections = new();
        public MoveCommand(int deltaX, int deltaY)
        {
            this.deltaX = deltaX;
            this.deltaY = deltaY;
        }

        private MoveCommand(MoveCommand command)
        {
            this.deltaX = command.deltaX;
            this.deltaY = command.deltaY;
        }

        public override bool Execute(Storage storage)
        {
            MoveContext context = new MoveContext();

            foreach (CShape shape in storage.GetRecursionShapes())
            {
                if (shape.IsSelected)
                {
                    context.Include(shape);
                }
            }

            foreach (CShape shape in context.Shapes)
            {
                shape.Move(deltaX, deltaY);

                selections.Add(shape);

                if (!shape.InWindow(storage.bounds))
                {
                    UnExecute();

                    selections.Clear();

                    return false;
                }
            }

            return selections.Count > 0;
        }

        public override void UnExecute()
        {
            foreach (CShape selection in selections)

            {
                selection.Move(-deltaX, -deltaY);
            }
        }

        public override Command Clone()
        {
            return new MoveCommand(this);
        }
    }

}

