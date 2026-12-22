using circles_on_the_form.Commands;
using OOP.Core;
using System.IO;
using System.Reflection;
using circles_on_the_form.Commands.Arrow;
using circles_on_the_form.Commands.TreeNode;


namespace circles_on_the_form
{
    public partial class Form1 : Form
    {
        private string? SelectedShapeType;


        private ToolStripMenuItem commandsMenu = new("Команды");
        private ToolStripMenuItem shapesMenu = new("Фигуры");


        private Storage storage;
        private CommandManager commandManager;

        private bool isUpdatingTree = false;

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

            storage.Changed += Storrage_Changed;
            storage.SelectionChanged += Storage_SelectionChanged;

            RebuildTree();
        }

        private void Storrage_Changed(object? sender, EventArgs e)
        {
            RebuildTree();

            panel1.Invalidate();
        }

        private void RebuildTree()
        {
            isUpdatingTree = true;

            treeView1.BeginUpdate();

            try
            {
                treeView1.Nodes.Clear();
                for (int i = 0; i < storage.GetCount(); ++i)
                {
                    TreeNode node = CreateShapeNode(storage[i]);
                    treeView1.Nodes.Add(node);
                }

                treeView1.ExpandAll();

                //treeView1.SelectedNode = FindSelectedNode(treeView1.Nodes);
            }
            finally
            {
                treeView1.EndUpdate();
                isUpdatingTree = false;
            }
        }

        private TreeNode CreateShapeNode(CShape shape)
        {
            TreeNode node = new TreeNode(shape.TypeName);

            node.Tag = shape;

            //if (shape.IsSelected)
            //{
            //    node.BackColor = Color.LightBlue;
            //    node.ForeColor = Color.Black;
            //}

            foreach (CShape child in shape.GetChildren())
            {
                TreeNode childNode = CreateShapeNode(child);
                node.Nodes.Add(childNode);
            }

            return node;
        }

        //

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
                        commandManager.Run(entry.Template.Clone(), storage);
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

        private void SelectArrowShape(CShape shape)
        {
            if (!storage.SetArrowEndpoint(shape)) return;
            

            try
            {
                CArrow? arrow = storage.FindArrow(storage.ArrowSource!, shape);

                Command command;

                if (arrow == null)
                {
                    command = new AddArrowCommand();
                }
                else
                {
                    command = new DeleteArrowCommand(arrow);
                }

                commandManager.Run(command, storage);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Ошибка взаимодействия со стрелкой",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                storage.ClearShapesToArrow();

            }
        }

        private void Panel1_Paint(object sender, PaintEventArgs e)
        {
            storage.Show(e.Graphics);
        }

        private void Panel1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                CShape? shape = storage.FindShape(e.X, e.Y);

                if (shape != null)
                {
                    SelectArrowShape(shape);
                }

                return;
            }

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

                commandManager.Run(command, storage);
            }

        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == (Keys.Control | Keys.Z))
            {
                e.SuppressKeyPress = true;

                commandManager.Undo(storage);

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
            else if (e.KeyCode == Keys.Escape && storage.ArrowSource != null)
            {
                storage.ClearShapesToArrow();
                return;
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

            commandManager.Run(command, storage);

        }

        private void panel1_SizeChanged(object sender, EventArgs e)
        {
            storage?.UpdateRectangle(panel1.ClientRectangle);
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
            storage.PushNotify();
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Action == TreeViewAction.ByKeyboard)
                SelectTreeShape(e.Node);
        }

        private void treeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            TreeViewHitTestInfo hit = treeView1.HitTest(e.Location);
            if ((hit.Location & (TreeViewHitTestLocations.Label |
                                 TreeViewHitTestLocations.Image)) == 0)
                return;

            if (e.Button == MouseButtons.Left)
            {
                SelectTreeShape(e.Node);
            }
            else if (e.Button == MouseButtons.Right)
            {
                if (e.Node?.Tag is CShape shape)
                {
                    SelectArrowShape(shape);
                }
            }



        }

        private void treeView1_DrawNode(object sender, DrawTreeNodeEventArgs e)
        {
            if (e.Node == null)
                return;

            Color background = treeView1.BackColor;

            if (e.Node.Tag is CShape shape && shape.IsSelected)
            {
                background = Color.LightBlue;
            }

            using SolidBrush brush = new SolidBrush(background);

            e.Graphics.FillRectangle(brush, e.Bounds);

            TextRenderer.DrawText(
                e.Graphics,
                e.Node.Text,
                treeView1.Font,
                e.Bounds,
                Color.Black,
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPadding
            );

            //treeView1.SelectedNode = FindSelectedNode(treeView1.Nodes);

        }

        private void SelectTreeShape(TreeNode? node)
        {
            if (isUpdatingTree)
            {
                return;
            }
            bool isCtrl = (Control.ModifierKeys & Keys.Control) == Keys.Control;
            if (node?.Tag is CShape shape)
            {
                Command command;
                if (isCtrl)
                {
                    command = new SetSelectShapeCommand(shape);
                }
                else
                {
                    command = new SmartSetSelectShapeCommand(shape);
                }

                commandManager.Run(command, storage);
            }
        }

        private void Storage_SelectionChanged(object? sender, EventArgs e)
        {
            foreach (TreeNode node in treeView1.Nodes)
            {
                UpdateNodeSelection(node);
            }

            panel1.Invalidate();
        }

        private void UpdateNodeSelection(TreeNode node)
        {
            if (node.Tag is CShape shape)
            {
                node.BackColor = shape.IsSelected
                    ? Color.LightBlue
                    : treeView1.BackColor;
            }

            foreach(TreeNode child in node.Nodes)
            {
                UpdateNodeSelection(child);
            }
        }
    }
}
