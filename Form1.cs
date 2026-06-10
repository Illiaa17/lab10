using System;
using System.Drawing;
using System.Windows.Forms;

namespace lab10
{
    public partial class Form1 : Form
    {
        private readonly Random random = new Random();
        private readonly Timer spawnTimer;

        public Form1()
        {
            InitializeComponent();

            spawnTimer = new Timer { Interval = 600 };
            spawnTimer.Tick += (s, e) => AddRandomControl();
            spawnTimer.Start();

            Load += (s, e) =>
            {
                for (int i = 0; i < 5; i++)
                    AddRandomControl();
            };
        }

        private void AddRandomControl()
        {
            Control control = random.Next(2) == 0
                ? (Control)CreateButton()
                : CreateTextBox();

            PositionControlRandomly(control);
            control.MouseEnter += Control_MouseEnter;
            Controls.Add(control);
        }

        private Button CreateButton()
        {
            return new Button
            {
                Text = "Кнопка " + random.Next(1, 100),
                Size = new Size(90, 30)
            };
        }

        private TextBox CreateTextBox()
        {
            return new TextBox
            {
                Size = new Size(120, 23)
            };
        }

        private void PositionControlRandomly(Control control)
        {
            int maxX = Math.Max(0, ClientSize.Width - control.Width);
            int maxY = Math.Max(0, ClientSize.Height - control.Height);

            control.Location = new Point(
                random.Next(maxX + 1),
                random.Next(maxY + 1));
        }

        private void Control_MouseEnter(object sender, EventArgs e)
        {
            var control = (Control)sender;
            control.MouseEnter -= Control_MouseEnter;
            Controls.Remove(control);
            control.Dispose();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            spawnTimer.Stop();
            spawnTimer.Dispose();
            base.OnFormClosed(e);
        }
    }
}
