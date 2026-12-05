using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using circles_on_the_form.Commands;

namespace circles_on_the_form
{
    internal class CommnadManager
    {
        private Stack<Command> commands = new Stack<Command>();
        private Storage storage;

        public CommnadManager(Storage storage)
        {
            this.storage = storage;
        }


    }
}
