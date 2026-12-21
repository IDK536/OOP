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

        public void Run(Command command, Storage storage)
        {
            if (command.Execute(storage))
            {
                commands.Push(command);

                storage.PushNotify();
            }
        }

        public void Undo(Storage storage)
        {
            if (commands.Count > 0)
            {
                Command undoCommand = commands.Pop();
                undoCommand.UnExecute();

                storage.PushNotify();
            }
        }

        public void Clear()
        {
            commands.Clear();
        }
    }
}
