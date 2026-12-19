

namespace OOP.Core
{
    public class Storage
    {
        //private DefaultShapeFactory defaultFactory = new DefaultShapeFactory();
        private List<CShape> shapes = new List<CShape>();
        public Rectangle bounds { get; private set; }
        public Storage(Rectangle bounds)
        {
            this.bounds = bounds;
        }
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

        public void Load(string path, IShapeFactory factory)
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