using circles_on_the_form.Commands;
using circles_on_the_form.Factory;
using circles_on_the_form.Shape;

namespace circles_on_the_form
{
    public partial class Form1 : Form
    {
        private const int move = 10;
        private const int scale = 10;
        private string SelectedShapeType = "Square";

        Storage storage;
        CommandManager commandManager;
        DefaultShapeFactory factory;
        Dictionary<Keys, Command> CommandList;


        public Form1()
        {
            commandManager = new CommandManager();
            factory = new DefaultShapeFactory();
            CommandList = new Dictionary<Keys, Command>
            {
                { Keys.Delete, new DeleteCommand() },
                { Keys.E, new ScaleCommand(scale) },
                { Keys.Q, new ScaleCommand(-scale) },
                { Keys.A, new MoveCommand(-move, 0) },
                { Keys.D, new MoveCommand(move, 0) },
                { Keys.W, new MoveCommand(0, -move) },
                { Keys.S, new MoveCommand(0, move) },
                { Keys.G, new GroupCommand() },
                { Keys.H, new UnGroupCommand() },
            };

            InitializeComponent();

            storage = new Storage(panel1.ClientRectangle);
        }

        private void Panel1_Paint(object sender, PaintEventArgs e)
        {
            storage.Show(e.Graphics);
        }

        private void Panel1_MouseDown(object sender, MouseEventArgs e)
        {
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
                    CShape shape = factory.CreateShape(SelectedShapeType, e.X, e.Y);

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
            switch (e.KeyData)
            {
                case Keys.D1:
                    SelectedShapeType = "Circle";
                    return;
                case Keys.D2:
                    SelectedShapeType = "Square";
                    return;
                case Keys.D3:
                    SelectedShapeType = "Triangle";
                    return;
                case Keys.Control | Keys.Z:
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
                storage.Load(dialog.FileName, factory);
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
