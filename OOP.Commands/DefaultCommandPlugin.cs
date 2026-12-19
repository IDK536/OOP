using OOP.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.DefaultCommands
{
    public class DefaultCommandPlugin: ICommandPlugin
    {
        public string GetCommandPluginName()
        {
            return "Встроенные команды";
        }

        public IEnumerable<CommandRegistration> GetCommands()
        {
            yield return new CommandRegistration("Удалить (Delete)", Keys.Delete, new DeleteCommand());

            yield return new CommandRegistration("Увеличить (E)", Keys.E, new ScaleCommand(10));
            yield return new CommandRegistration("Уменьшить (Q)", Keys.Q, new ScaleCommand(-10));

            yield return new CommandRegistration("Влево (A)", Keys.A, new MoveCommand(-10, 0));
            yield return new CommandRegistration("Вправо (D)", Keys.D, new MoveCommand(10, 0));
            yield return new CommandRegistration("Вверх (W)", Keys.W, new MoveCommand(0, -10));
            yield return new CommandRegistration("Вниз (S)", Keys.S, new MoveCommand(0, 10));
        }
    }
}
