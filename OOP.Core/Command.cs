using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.Core
{
    abstract public class Command
    {
        abstract public bool Execute(Storage storage);
        abstract public void UnExecute();

        abstract public Command Clone();
    }
}
