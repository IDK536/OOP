using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using circles_on_the_form.Commands;
using circles_on_the_form.Commands.TreeNode;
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

                Notify(command, storage);
            }
        }
        
        public void Undo(Storage storage)
        {
            if (commands.Count > 0)
            {
                Command undoCommand = commands.Pop();
                undoCommand.UnExecute();

                Notify(undoCommand, storage);
            }
        }

        public void Clear()
        {
            commands.Clear();
        }

        private void Notify(Command command, Storage storage)
        {
            if (command is SetSelectCommand
                or SmartSetSelectCommand
                or SetSelectShapeCommand
                or SmartSetSelectShapeCommand)
            {
                storage.PushSelectionNotify();
            }
            else
            {
                storage.PushNotify();
            }
        }
    }
}
