using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using circles_on_the_form.Shape;

namespace circles_on_the_form.Commands
{
    internal class CompositeCommand: Command
    {
        List<Command> commands = new List<Command>(); 
        public CompositeCommand(List<Command> commands)
        {
            this.commands = commands;
        }

        private CompositeCommand(CompositeCommand Command)
        {
            commands = new List<Command>(Command.commands.Count);

            for (int i = 0; i < Command.commands.Count; i++)
            {
                commands.Add(Command.commands[i].Clone());
            }
        }

        public override bool Execute(Storage storage)
        {
            bool is_execute = true;
            for (int i = 0; i < commands.Count; i++)
            {
                if (!commands[i].Execute(storage))
                {
                    is_execute = false;
                }
            }

            return is_execute;
        }

        public override void UnExecute()
        {
            for (int i = 0; i < commands.Count; i++)
            {
                commands[i].UnExecute();
            }
        }

        public override Command Clone()
        {
            return new CompositeCommand(this);
        }
    }
}
