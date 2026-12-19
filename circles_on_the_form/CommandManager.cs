using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using circles_on_the_form.Commands;
using OOP.Core;

namespace circles_on_the_form
{
    internal class CommandManager
    {
        private Stack<Command> commands = new Stack<Command>();

        public bool Run(Command command, Storage storage)
        {
            if (command.Execute(storage))
            {
                commands.Push(command);
                return true;
            }

            return false;
        }

        public bool Undo()
        {
            if (commands.Count > 0)
            {
                Command undoCommand = commands.Pop();
                undoCommand.UnExecute();
                return true;
            }

            return false;
        }

        public void Clear()
        {
            commands.Clear();
        }
    }
}
