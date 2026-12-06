using circles_on_the_form.Shape;
using circles_on_the_form.Commands;
using circles_on_the_form.Factory;


namespace circles_on_the_form
{
    internal class Storage
    {
        //private DefaultShapeFactory defaultFactory = new DefaultShapeFactory();
        private List<CShape> shapes = new List<CShape>();
        public Rectangle bounds { get; private set; }
        public Storage(Rectangle bounds)
        {
            this.bounds = bounds;
        }


        //public void Draw(int x, int y, Rectangle bounds)
        //{
        //    CShape? shape;
        //    switch (shapeType)
        //    {
        //        case 0:
        //            shape = new CCircle(x, y);
        //            break;
        //        case 1:
        //            shape = new CSquare(x, y);
        //            break;
        //        case 2:
        //            shape = new CTriangle(x, y);
        //            break;
        //        default:
        //            throw new ArgumentException("Invalid shape type");
        //    }

        //    List<CShape> selectedShapes = GetSelectedShapes();

        //    Command command = new DrawCommand(this.shapes, selectedShapes);
        //    List<CShape> shapes = new List<CShape> { shape };
            
        //    command.Execute(shapes);

        //    if (!shape.InWindow(bounds.Height, bounds.Width))
        //    {
        //        command.UnExecute();
        //    }
            
        //    commands.Push(command);
        //}

        //public void Remove()
        //{
        //    List<CShape> selectedShapes = GetSelectedShapes();
        //    if (selectedShapes.Count == 0) return;


        //    Command command = new DeleteCommand(shapes);
        //    command.Execute(selectedShapes);



        //    commands.Push(command);
        //}

        //public bool Select(int x, int y, bool isCtrlPressed)
        //{
        //    List<CShape> findShapes = FindShapes(x, y);
        //    if (findShapes.Count == 0)
        //    {
        //        return false;
        //    }

        //    List<CShape> unselectShapes = new List<CShape>();
        //    if (!isCtrlPressed)
        //    {
        //        List<CShape> selectedShapes = GetSelectedShapes();
        //        for (int i = 0; i < selectedShapes.Count; i++)
        //        {
        //            if (findShapes.Contains(selectedShapes[i]))
        //            {
        //                unselectShapes.Add(selectedShapes[i]);
        //            }
        //        }
        //    }

        //    for (int i = 0; i < shapes.Count; i++)
        //    {
        //        if (shapes[i].IsSelected)
        //        {
        //            continue;
        //        }

        //        Command command1 = new SetSelectCommand(true);
        //        command1.Execute(shapes[i]);

        //        commandStack.Push(command1);
        //    }
        //    if (commandStack.Count != 0)
        //    {
        //        commands.Push(commandStack);
        //    }

        //    return true;
        //}

        //public void Move(int moveX, int moveY, Rectangle bounds)
        //{
        //    List<CShape> selectedShapes = GetSelectedShapes();
        //    if (selectedShapes.Count == 0) return;

        //    Stack<Command> commandStack = new Stack<Command>();

        //    for (int i = 0; i < selectedShapes.Count; i++)
        //    {
        //        Command command = new MoveCommand(moveX, moveY);
        //        command.Execute(selectedShapes[i]);

        //        commandStack.Push(command);

        //        if (!selectedShapes[i].InWindow(bounds.Height, bounds.Width))
        //        {
        //            while (commandStack.Count > 0)
        //            {
        //                Command unCommand = commandStack.Pop();
        //                unCommand.UnExecute();
        //            }
        //            return;
        //        }
        //    }

        //    commands.Push(commandStack);
        //}

        //public void Scale(int scale, Rectangle bounds)
        //{
        //    List<CShape> selectedShapes = GetSelectedShapes();
        //    if (selectedShapes.Count == 0) return;

        //    Stack<Command> commandStack = new Stack<Command>();

        //    for (int i = 0; i < selectedShapes.Count; i++)
        //    {
        //        Command command = new ScaleCommand(scale);
        //        command.Execute(selectedShapes[i]);

        //        commandStack.Push(command);

        //        if (!selectedShapes[i].InWindow(bounds.Height, bounds.Width))
        //        {
        //            while (commandStack.Count > 0) 
        //            { 
        //                Command unCommand = commandStack.Pop();
        //                unCommand.UnExecute();
        //            }
        //            return;
        //        }
        //    }

        //    commands.Push(commandStack);
        //}

        //public void SetColor(Color color)
        //{
        //    List<CShape> selectedShapes = GetSelectedShapes();
        //    if (selectedShapes.Count == 0) return;

        //    Stack<Command> commandStack = new Stack<Command>();

        //    for (int i = 0; i < selectedShapes.Count; i++)
        //    {
        //        Command command = new SetColorCommand(color);
        //        command.Execute(selectedShapes[i]);

        //        commandStack.Push(command);
        //    }

        //    commands.Push(commandStack);
        //}

        //public void Undo()
        //{
        //    if (commands.Count > 0)
        //    {
        //        Stack<Command> commandStack = commands.Pop();

        //        while (commandStack.Count > 0)
        //        {
        //            Command command = commandStack.Pop();

        //            command.UnExecute();
        //        }
        //    }
        //}


        //public void Group()
        //{
        //    List<CShape> selectedShapes = GetSelectedShapes();
        //    if (selectedShapes.Count == 0) return;


        //    Stack<Command> commandStack = new Stack<Command>();

        //    CShape group = new CGroup();

        //    Command addCommand = new AddToGroupCommand(group);

        //}





        //private List<CShape> GetSelectedShapes()
        //{
        //    List<CShape> selectedShapes = new List<CShape>();
        //    for (int i = 0; i < shapes.Count; ++i)
        //    {
        //        if (shapes[i].IsSelected)
        //        {
        //            selectedShapes.Add(shapes[i]);
        //        }
        //    }
        //    return selectedShapes;
        //}

        //private List<CShape> FindShapes(int x, int y)
        //{
        //    List<CShape> foundShapes = new List<CShape>();
        //    for (int i = 0; i < shapes.Count; i++)
        //    {
        //        if (shapes[i].In(x, y))
        //        {
        //            foundShapes.Add(shapes[i]);
        //            //break;
        //        }
        //    }
        //    return foundShapes;
        //}

        //private void Unselect(Stack<Command> commandStack)
        //{
        //    List<CShape> selectedShapes = GetSelectedShapes();
        //    if (selectedShapes.Count == 0) return;

        //    for (int i = 0; i < selectedShapes.Count; i++)
        //    {
        //        Command command = new SetSelectCommand(false);
        //        command.Execute(selectedShapes[i]);
        //        commandStack.Push(command);
        //    }
        //}

        public void UpdateRectangle(Rectangle bounds)
        {
            this.bounds = bounds;
        }

        public void Show(Graphics g)
        {
            for (int i = 0; i < shapes.Count; i++)
            {
                shapes[i].Draw(g);
            }
        }

        public void Load(string path, IShapefactory factory)
        {
            using StreamReader reader = new StreamReader(path);

            if (!int.TryParse(reader.ReadLine(), out int count) || count < 0)
                throw new InvalidDataException("Некорректное количество фигур.");

            List<CShape> loaded = new List<CShape>();

            for (int i = 0; i < count; ++i)
            { 
                string type = reader.ReadLine()!;

                CShape shape = factory.CreateShape(type)!;

                shape.Load(reader, factory);
                loaded.Add(shape);
            }

            shapes.Clear();
            shapes.AddRange(loaded);
        }

        public void Save(string path)
        {
            using StreamWriter writer = new StreamWriter(path);

            writer.WriteLine(shapes.Count);

            for (int i = 0; i < shapes.Count; ++i)
            {
                shapes[i].Save(writer);
            }
        }

        public bool IsShape(int x, int y)
        {
            for (int i = 0; i < shapes.Count; ++i)
            {
                if (shapes[i].In(x, y))
                {
                    return true;
                }
            }

            return false;
        }

        public void Add(CShape shape) => shapes.Add(shape);
        public void Insert(int index, CShape shape) => shapes.Insert(index, shape);
        public int GetCount() => shapes.Count;
        public void Remove(CShape shape) => shapes.Remove(shape);
        public CShape this[int index] => shapes[index];

    }
}