using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.Core
{
    public interface ICommandPlugin
    {
        string GetCommandPluginName();
        IEnumerable<CommandRegistration> GetCommands();
    }

    public class CommandRegistration
    {
        public string Title { get; protected set; }
        public Keys Shortcut { get; protected set; }
        public Command Template { get; protected set; }

        public CommandRegistration(string title, Keys shortcut, Command template)
        {
            Title = title;
            Shortcut = shortcut;
            Template = template;
        }
    }
}
