using System;
using System.Drawing;
using System.Windows.Forms;

namespace TuslakhUSB
{
    internal delegate void LaunchRequestedHandler(object sender, SoftwareItem item);

    internal sealed class SoftwareCard : Panel
    {
        private readonly SoftwareItem _item;
        public event LaunchRequestedHandler LaunchRequested;

        public SoftwareCard(SoftwareItem item, bool available, Image icon)
        {
            _item = item;
            Size = new Size(300, 156);
            Margin = new Padding(0, 0, 16, 16);
            BackColor = Theme.Card;
            DoubleBuffered = true;

            var pic = new PictureBox { Location = new Point(16, 16), Size = new Size(48, 48), SizeMode = PictureBoxSizeMode.Zoom, Image = icon, BackColor = Color.Transparent };
            var name = new Label { Text = item.DisplayName, Location = new Point(74, 16), Size = new Size(210, 24), Font = new Font("Segoe UI Semibold", 12f), ForeColor = Theme.Text, BackColor = Color.Transparent, AutoEllipsis = true };
            var cat = new Label { Text = item.Category.ToString().ToUpperInvariant(), Location = new Point(74, 42), Size = new Size(210, 18), Font = new Font("Segoe UI", 8f, FontStyle.Bold), ForeColor = Theme.Accent, BackColor = Color.Transparent };
            var desc = new Label { Text = item.Description, Location = new Point(16, 72), Size = new Size(268, 40), Font = new Font("Segoe UI", 9f), ForeColor = Theme.Muted, BackColor = Color.Transparent };
            var status = new Label
            {
                Text = available ? "\u25CF Available" : "\u25CF Missing",
                Location = new Point(16, 122), Size = new Size(150, 22),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = available ? Theme.Good : Theme.Bad,
                BackColor = Color.Transparent, TextAlign = ContentAlignment.MiddleLeft
            };
            var btn = new Button
            {
                Text = item.IsMsi ? "Install" : "Launch",
                Location = new Point(190, 118), Size = new Size(94, 30),
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Semibold", 9f),
                ForeColor = Color.White, BackColor = available ? Theme.Accent : Theme.Disabled,
                Cursor = Cursors.Hand, UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += delegate { OnLaunch(); };

            Controls.AddRange(new Control[] { pic, name, cat, desc, status, btn });

            EventHandler click = delegate { OnLaunch(); };
            Click += click; pic.Click += click; name.Click += click; cat.Click += click; desc.Click += click; status.Click += click;
            Cursor = Cursors.Hand;
        }

        private void OnLaunch()
        {
            var h = LaunchRequested;
            if (h != null) h(this, _item);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (var pen = new Pen(Theme.Border))
                e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
        }
    }
}
