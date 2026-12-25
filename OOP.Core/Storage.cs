

namespace OOP.Core
{
    public class Storage
    {
        private List<CShape> shapes = new List<CShape>();
        private List<CArrow> arrows = new List<CArrow>();

        public event Action? Changed;
        public event Action? SelectionChanged;

        public Rectangle bounds { get; private set; }

        public CShape? ArrowSource { get; private set; }
        public CShape? ArrowTarget { get; private set; }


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
            foreach (CShape shape in shapes)
            {
                shape.Draw(g);
            }

            foreach (CArrow arrow in arrows)
            {
                arrow.Draw(g);
            }
        }

        public void Load(string path, IShapeFactory factory)
        {
            using StreamReader reader = new StreamReader(path);

            if (!int.TryParse(reader.ReadLine(), out int countShapes) || countShapes < 0)
                throw new Exception("Некорректное количество фигур");

            List<CShape> loadedShapes = new List<CShape>();

            for (int i = 0; i < countShapes; ++i)
            {
                string type = reader.ReadLine()!;

                if (type == null || type.Trim() == "")
                {
                    throw new Exception("Неверное количество данных(фигуры)");
                }

                CShape shape = factory.CreateShape(type)!;

                shape.Load(reader, factory);
                loadedShapes.Add(shape);
            }

            string? arrowLine = reader.ReadLine();
            List<CArrow> loadedArrows = new();

            if (arrowLine != null && arrowLine.Trim() != "")
            {
                if (arrowLine != "Arrows")
                {
                    throw new Exception("Некоректный формат файла(Отсутствуют стрелки)");
                }

                if (!int.TryParse(reader.ReadLine(), out int countArrows) || countArrows < 0)
                {
                    throw new Exception("Некоректное количество стрелок");
                }

                List<CShape> allShapes = new();

                foreach (CShape shape in loadedShapes)
                {
                    allShapes.AddRange(RecursionShapes(shape));
                }

                for (int i = 0; i < countArrows; ++i)
                {
                    string? line = reader.ReadLine();

                    if (line == null || line == "")
                    {
                        throw new Exception("Неверное количество данных(стрелки)");
                    }

                    string[] parts = line.Split();

                    if (parts.Length != 2 || !int.TryParse(parts[0], out int sourceId) || !int.TryParse(parts[1], out int targetId))
                    {
                        throw new Exception("Некоректное описание стрелки");
                    }

                    if (sourceId < 0 || targetId < 0 || sourceId >= allShapes.Count || targetId >= allShapes.Count)
                    {
                        throw new Exception("Стрелька ссылается на несуществующую фигуру");
                    }

                    CShape source = allShapes[sourceId];
                    CShape target = allShapes[targetId];


                    if (source == target || loadedArrows.Any(arrow => arrow.Source == source && arrow.Target == target))
                    {
                        throw new Exception("Невалидная стрелка");
                    }

                    loadedArrows.Add(new CArrow(source, target));
                }
            }
            


            ClearArrow();
            ClearShapesToArrow();

            shapes.Clear();

            shapes.AddRange(loadedShapes);
            AddRange(loadedArrows);
        }

        public void Save(string path)
        {
            using StreamWriter writer = new StreamWriter(path);

            writer.WriteLine(shapes.Count);

            for (int i = 0; i < shapes.Count; ++i)
            {
                shapes[i].Save(writer);
            }


            Dictionary<CShape, int> shapesIds = new();

            int id = 0;

            foreach (CShape shape in GetRecursionShapes())
            {
                shapesIds.Add(shape, id);
                id++;
            }

            writer.WriteLine("Arrows");
            writer.WriteLine(arrows.Count);

            foreach (CArrow arrow in arrows)
            {
                int sourceId = shapesIds[arrow.Source];
                int targetId = shapesIds[arrow.Target];

                writer.WriteLine($"{sourceId} {targetId}");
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

        public void PushNotify()
        {
            Changed?.Invoke();
        }

        public void PushSelectionNotify()
        {
            SelectionChanged?.Invoke();
        }

        public CShape? FindShape(int x, int y)
        {
            for (int i = shapes.Count - 1; i >= 0; i--)
            {
                if (shapes[i].In(x, y))
                {
                    return shapes[i];
                }
            }

            return null;
        }

        public CArrow? FindArrow(CShape source, CShape target)
        {
            foreach (CArrow arrow in arrows)
            {
                if (arrow.Source == source && arrow.Target == target)
                {
                    return arrow;
                }
            }

            return null;
        }

        public bool SetArrowEndpoint(CShape shape)
        {
            if (ArrowSource == null)
            {
                ArrowSource = shape;
                return false;
            }
            
            ArrowTarget = shape;
            return true;
        }

        public void ClearShapesToArrow()
        {
            ArrowSource = null;
            ArrowTarget = null;
        }

        public void Add(CShape shape) => shapes.Add(shape);
        public void Insert(int index, CShape shape) => shapes.Insert(index, shape);
        public int IndexOf(CShape shape) => shapes.IndexOf(shape);
        public int GetCount() => shapes.Count;
        public void Remove(CShape shape) => shapes.Remove(shape);
        public CShape this[int index] => shapes[index];

        public IEnumerable<CShape> GetRecursionShapes()
        {
            foreach (var shape in shapes)
            {
                foreach (var child in RecursionShapes(shape))
                {
                    yield return child;
                }
            }
        }

        private static IEnumerable<CShape> RecursionShapes(CShape shape)
        {
            yield return shape;

            foreach (var child in shape.GetChildren())
            {
                foreach (var grandChild in RecursionShapes(child))
                {
                    yield return grandChild;
                }
            }

        }

        public void Add(CArrow arrow)
        {
            foreach (CArrow thisArrow in arrows)
            {
                if (thisArrow.Source == arrow.Source &&
                    thisArrow.Target == arrow.Target)
                {
                    throw new Exception("Стрелка уже существует");
                }
            }

            arrows.Add(arrow);

            arrow.Subscribe();
        }
        public void AddRange(IEnumerable<CArrow> arrows)
        {
            foreach (CArrow arrow in arrows)
            {
                Add(arrow);
            }
        }
        public void Insert(int index, CArrow arrow)
        {
            {
                if (FindArrow(arrow.Source, arrow.Target) != null)
                {
                    throw new Exception(
                        "Стрелка уже существует");
                }

                arrows.Insert(index, arrow);

                arrow.Subscribe();
            }
        }
        public int IndexOf(CArrow arrow) => arrows.IndexOf(arrow);
        public void Remove(CArrow arrow)
        {
            if (arrows.Remove(arrow))
            {
                arrow.Unsubscribe();
            }
        }

        public List<CArrowWithIndex> RemoveArrows(CShape shape, bool isIncludeChildren)
        {
            List<CArrowWithIndex> removed = new();

            for (int i = arrows.Count - 1; i >= 0; --i)
            {
                CArrow arrow = arrows[i];
                CShape source;
                CShape target;
                if (isIncludeChildren)
                {
                    source = arrow.Source.GetTopLevelOwner();
                    target = arrow.Target.GetTopLevelOwner();
                }
                else
                {
                    source = arrow.Source;
                    target = arrow.Target;
                }

                if (source == shape || target == shape)
                {
                    removed.Add(new CArrowWithIndex(arrow, i));
                    Remove(arrow);
                }
            }

            return removed;
        }

        public void RestoreArrows(List<CArrowWithIndex> removedArrows)
        {
            for (int i = removedArrows.Count - 1; i >= 0; --i)
            {
                removedArrows[i].InsertIn(this);
            }
        }

        private void ClearArrow()
        {
            foreach(CArrow arrow in arrows)
            {
                arrow.Unsubscribe();
            }

            arrows.Clear();
        }
    }
}