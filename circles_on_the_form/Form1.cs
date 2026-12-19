using circles_on_the_form.Commands;
using OOP.Core;
using System.IO;
using System.Reflection;

namespace circles_on_the_form
{
    public partial class Form1 : Form
    {
        private string? SelectedShapeType;


        private ToolStripMenuItem commandsMenu = new("Команды");
        private ToolStripMenuItem shapesMenu = new("Фигуры");


        private Storage storage;
        private CommandManager commandManager;

        private Dictionary<Keys, Command> CommandList = new Dictionary<Keys, Command>();

        private Dictionary<Keys, string> ShapeList = new Dictionary<Keys, string>();
        private IShapeFactory ShapeFactory;
        //private Dictionary<CShape, IShapeFactory> ShapeFactoryList = new Dictionary<CShape, IShapeFactory>();


        public Form1()
        {
            commandManager = new CommandManager();



            InitializeComponent();

            menuStrip1.Items.Add(commandsMenu);
            menuStrip1.Items.Add(shapesMenu);

            CompositeShapeFactory compositeShapeFactory = new CompositeShapeFactory();
            ShapeFactory = compositeShapeFactory;

            try
            {
                LoadPlugins(compositeShapeFactory);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Ошибка загрузки плагинов",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            storage = new Storage(panel1.ClientRectangle);
        }

        private void LoadPlugins(CompositeShapeFactory compositeShapeFactory)
        {
            string folder = Path.Combine(AppContext.BaseDirectory, "Plugins");
            if (!Directory.Exists(folder))
                return;

            foreach (string filePath in Directory.GetFiles(folder, "*.dll"))
            {
                Assembly assembly = Assembly.LoadFrom(filePath);
                if (assembly != null)
                {
                    foreach (var type in assembly.GetExportedTypes())
                    {
                        if (type.IsClass && !type.IsAbstract && typeof(ICommandPlugin).IsAssignableFrom(type))
                        {
                            if (Activator.CreateInstance(type) is ICommandPlugin plugin)
                            {
                                RegisterCommandPlugin(plugin);
                            }
                        }
                        else if (type.IsClass && !type.IsAbstract && typeof(IShapePlugin).IsAssignableFrom(type))
                        {
                            if (Activator.CreateInstance(type) is IShapePlugin plugin)
                            {
                                RegisterShapePlugin(plugin, compositeShapeFactory);
                                //factory.RegisterShape(plugin.GetShapeType(), plugin.GetShapeCreator());
                            }
                        }
                    }
                }
            }

            ShapeFactory = compositeShapeFactory;
        }
        private void RegisterCommandPlugin(ICommandPlugin plugin)
        {
            ToolStripMenuItem pluginMenu = new ToolStripMenuItem(plugin.GetCommandPluginName());

            foreach (var entry in plugin.GetCommands())
            {
                if (entry.Template == null)
                {
                    continue;
                }

                if (entry.Shortcut != Keys.None)
                {
                    CommandList.Add(entry.Shortcut, entry.Template);
                }
                if (entry.Title != null)
                {
                    ToolStripMenuItem commandItem = new ToolStripMenuItem(entry.Title);
                    commandItem.Click += (sender, e) =>
                    {
                        if (commandManager.Run(entry.Template.Clone(), storage))
                        {
                            panel1.Invalidate();
                        }
                    };

                    pluginMenu.DropDownItems.Add(commandItem);
                }

            }

            commandsMenu.DropDownItems.Add(pluginMenu);
        }

        private void RegisterShapePlugin(IShapePlugin plugin, CompositeShapeFactory compositeShapeFactory)
        {
            ToolStripMenuItem pluginMenu = new ToolStripMenuItem(plugin.GetShapePluginName());

            IShapeFactory pluginFactory = plugin.GetShapeFactory();

            if (pluginFactory == null)
            {
                return;
            }

            foreach (var entry in plugin.GetShapes())
            {
                if (entry.Type == null)
                {
                    continue;
                }

                compositeShapeFactory.Register(entry.Type, pluginFactory);

                if (entry.Shortcut != Keys.None)
                {
                    ShapeList.TryAdd(entry.Shortcut, entry.Type);
                }

                if (entry.Title != null)
                {
                    SelectedShapeType ??= entry.Type;

                    ToolStripMenuItem shapeItem = new ToolStripMenuItem(entry.Title);
                    shapeItem.Click += (sender, e) =>
                    {
                        SelectedShapeType = entry.Type;
                    };
                    pluginMenu.DropDownItems.Add(shapeItem);
                }
            }

            shapesMenu.DropDownItems.Add(pluginMenu);
        }

        private void Panel1_Paint(object sender, PaintEventArgs e)
        {
            storage.Show(e.Graphics);
        }

        private void Panel1_MouseDown(object sender, MouseEventArgs e)
        {
            if (SelectedShapeType is null)
                return;

            if (e.Button == MouseButtons.Left)
            {
                bool isCtrl = (Control.ModifierKeys & Keys.Control) == Keys.Control;

                Command command;

                if (storage.IsShape(e.X, e.Y))
                {

                    if (!isCtrl)
                    {
                        command = new SmartSetSelectCommand(e.X, e.Y);
                    }
                    else
                    {
                        command = new SetSelectCommand(e.X, e.Y);
                    }
                }
                else
                {
                    CShape shape = ShapeFactory.CreateShape(SelectedShapeType, e.X, e.Y);

                    command = new DrawCommand(shape);
                }

                if (commandManager.Run(command, storage))
                {
                    panel1.Invalidate();
                }
            }

        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == (Keys.Control | Keys.Z))
            {
                e.SuppressKeyPress = true;

                if (commandManager.Undo())
                {
                    panel1.Invalidate();
                }
                return;
            }

            Command command;

            if (e.KeyData == Keys.R)
            {
                e.SuppressKeyPress = true;

                ColorDialog dialog = new ColorDialog();
                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                command = new SetColorCommand(dialog.Color);
            }
            else if (CommandList.TryGetValue(e.KeyData, out var template))
            {
                e.SuppressKeyPress = true;
                command = template.Clone();
            }
            else if (ShapeList.TryGetValue(e.KeyData, out var shapeType))
            {
                e.SuppressKeyPress = true;
                SelectedShapeType = shapeType;
                return;
            }
            else
            {
                return;
            }

            if (commandManager.Run(command, storage))
            {
                panel1.Invalidate();
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SelectedShapeType = "Circle";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SelectedShapeType = "Square";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SelectedShapeType = "Triangle";
        }

        private void panel1_SizeChanged(object sender, EventArgs e)
        {
            storage.UpdateRectangle(panel1.ClientRectangle);
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using SaveFileDialog dialog = new SaveFileDialog
            {
                Title = "Сохранить рисунок",
                FileName = "Image.txt",
                Filter = "(*.txt)|*.txt",
                DefaultExt = "txt",
                AddExtension = true,
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                storage.Save(dialog.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Не удалось открыть файл",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void loadAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Загрузить рисунок",
                Filter = "(*.txt)|*.txt",
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                storage.Load(dialog.FileName, ShapeFactory);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Не удалось открыть файл",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            commandManager.Clear();
            panel1.Invalidate();
        }
    }
}
