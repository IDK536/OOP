
using OOP.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.GroupCommand
{
    public class GroupCommandPlugin: ICommandPlugin
    {
        public string GetCommandPluginName()
        {
            return "Команды группировки";
        }

        public IEnumerable<CommandRegistration> GetCommands()
        {
            yield return new CommandRegistration("Сгрупировать (G)", Keys.G, new GroupCommand());
            yield return new CommandRegistration("Разгрупировать (ctrl + G)", Keys.Control | Keys.G, new UnGroupCommand());
        }
    }
}
