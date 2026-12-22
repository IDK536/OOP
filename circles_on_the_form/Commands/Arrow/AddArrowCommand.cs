using OOP.Core;

namespace circles_on_the_form.Commands.Arrow
{
    public class AddArrowCommand: Command
    {
        private Storage? storage;
        private CArrow? arrow;

        public AddArrowCommand() { }
        private AddArrowCommand(AddArrowCommand command)
        {
            this.storage = command.storage;
            this.arrow = command.arrow;
        }

        public override bool Execute(Storage storage)
        {
            this.storage = storage;

            CArrow arrow = new CArrow(storage.ArrowSource, storage.ArrowTarget);
            this.arrow = arrow;

            storage.Add(arrow);

            return true;
        }

        public override void UnExecute()
        {
            storage?.Remove(arrow);
        }

        public override Command Clone()
        {
            return new AddArrowCommand(this);
        }
    }
}
