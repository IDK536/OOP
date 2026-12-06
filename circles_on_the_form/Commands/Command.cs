using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using circles_on_the_form.Shape;

namespace circles_on_the_form.Commands
{
    abstract class Command
    {
        abstract public bool Execute(Storage storage);
        abstract public void UnExecute();

        abstract public Command Clone();
    }
}
