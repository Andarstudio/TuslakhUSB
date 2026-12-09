using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace TuslakhUSB
{
    internal sealed class MainForm : Form
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        private readonly string _rootDir;
        private readonly string _appsDir;
        private readonly List<SoftwareItem> _items = SoftwareCatalog.Create();

        private FlowLayoutPanel _grid;
        private TextBox _search;
        private Label _title, _status;
        private readonly Dictionary<string, Button> _nav = new Dictionary<string, Button>();
        private string _filter = "All";

        public MainForm()
        {
            // Always relative to where the exe lives - works from any USB drive letter.
            _rootDir = Application.StartupPath;
            _appsDir = Path.Combine(_rootDir, "Apps");

            Text = BrandInfo.AppName + " - " + BrandInfo.Motto;
            Icon = SafeAppIcon();
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1040, 680);
            MinimumSize = new Size(760, 520);
            BackColor = Theme.Background;
            Font = new Font("Segoe UI", 9f);
            KeyPreview = true;
            KeyDown += delegate (object s, KeyEventArgs e) { if (e.KeyCode == Keys.F5) Rebuild(); };

            BuildLayout();
            Shown += delegate { Rebuild(); };
        }

        private static Icon SafeAppIcon()
        {
            try { return Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { return null; }
        }

        private void BuildLayout()
        {
            // ---------- Sidebar ----------
            var sidebar = new Panel { Dock = DockStyle.Left, Width = 210, BackColor = Theme.Sidebar };

            var logo = new Label { Text = BrandInfo.AppName, Dock = DockStyle.Top, Height = 64, Font = new Font("Segoe UI Semibold", 17f), ForeColor = Theme.Text, Padding = new Padding(18, 18, 0, 0) };
            var tag = new Label { Text = "Portable software launcher", Dock = DockStyle.Top, Height = 28, ForeColor = Theme.Muted, Padding = new Padding(20, 0, 0, 0) };

            var navPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10, 10, 10, 0) };
            string[] names = { "All", "Browsers", "Utilities", "Drivers", "Applications" };
            for (int i = names.Length - 1; i >= 0; i--) navPanel.Controls.Add(MakeNavButton(names[i]));

            var footer = new Panel { Dock = DockStyle.Bottom, Height = 132 };
            var open = MakeSideAction("Open Apps folder", delegate { OpenAppsFolder(); });
            var about = MakeSideAction("About", delegate { ShowAbout(); });
            var brand = new Label { Text = BrandInfo.Studio, Dock = DockStyle.Bottom, Height = 30, ForeColor = Theme.Muted, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 8.5f) };
            about.Dock = DockStyle.Top; open.Dock = DockStyle.Top;
            footer.Controls.Add(brand);
            footer.Controls.Add(about);
            footer.Controls.Add(open);

            sidebar.Controls.Add(navPanel);
            sidebar.Controls.Add(footer);
            sidebar.Controls.Add(tag);
            sidebar.Controls.Add(logo);

            // ---------- Status bar ----------
            _status = new Label { Dock = DockStyle.Bottom, Height = 28, ForeColor = Theme.Muted, BackColor = Theme.Sidebar, Padding = new Padding(14, 0, 0, 0), TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true };

            // ---------- Header ----------
            var header = new Panel { Dock = DockStyle.Top, Height = 104, Padding = new Padding(24, 14, 24, 0) };
            _title = new Label { Text = "Software Library", Location = new Point(24, 12), AutoSize = true, Font = new Font("Segoe UI Semibold", 18f), ForeColor = Theme.Text };
            var motto = new Label { Text = BrandInfo.Motto, Location = new Point(26, 52), AutoSize = true, ForeColor = Theme.Accent, Font = new Font("Segoe UI", 9.5f, FontStyle.Italic) };
            _search = new TextBox { Location = new Point(26, 76), Width = 320, BorderStyle = BorderStyle.FixedSingle, BackColor = Theme.Card, ForeColor = Theme.Text, Font = new Font("Segoe UI", 10f) };
            _search.TextChanged += delegate { Rebuild(); };
            _search.HandleCreated += delegate { try { SendMessage(_search.Handle, 0x1501, (IntPtr)1, "Search software..."); } catch { } };
            header.Controls.AddRange(new Control[] { _title, motto, _search });

            // ---------- Grid ----------
            _grid = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(24, 8, 8, 8), BackColor = Theme.Background };

            Controls.Add(_grid);
            Controls.Add(header);
            Controls.Add(_status);
            Controls.Add(sidebar);
        }

        private Button MakeNavButton(string name)
        {
            var b = new Button
            {
                Text = "   " + name, Dock = DockStyle.Top, Height = 40, TextAlign = ContentAlignment.MiddleLeft,
                FlatStyle = FlatStyle.Flat, ForeColor = Theme.Text, BackColor = Theme.Sidebar,
                Font = new Font("Segoe UI", 10f), Cursor = Cursors.Hand, UseVisualStyleBackColor = false
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Theme.NavActive;
            b.Click += delegate { _filter = name; Rebuild(); };
            _nav[name] = b;
            return b;
        }

        private Button MakeSideAction(string text, EventHandler onClick)
        {
            var b = new Button { Text = "   " + text, Height = 36, TextAlign = ContentAlignment.MiddleLeft, FlatStyle = FlatStyle.Flat, ForeColor = Theme.Muted, BackColor = Theme.Sidebar, Cursor = Cursors.Hand, UseVisualStyleBackColor = false };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Theme.NavActive;
            b.Click += onClick;
            return b;
        }

        private void Rebuild()
        {
            string q = (_search.Text ?? "").Trim();
            foreach (var kv in _nav) kv.Value.BackColor = kv.Key == _filter ? Theme.NavActive : Theme.Sidebar;
            _title.Text = _filter == "All" ? "Software Library" : _filter;

            _grid.SuspendLayout();
            var old = new List<Control>();
            foreach (Control c in _grid.Controls) old.Add(c);
            _grid.Controls.Clear();
            foreach (Control c in old) c.Dispose();

            int shown = 0, available = 0;
            foreach (var item in _items)
            {
                bool exists = item.Exists(_appsDir);
                if (exists) available++;
                if (_filter != "All" && item.Category.ToString() != _filter) continue;
                if (q.Length > 0 &&
                    item.DisplayName.IndexOf(q, StringComparison.OrdinalIgnoreCase) < 0 &&
                    item.Description.IndexOf(q, StringComparison.OrdinalIgnoreCase) < 0 &&
                    item.FileName.IndexOf(q, StringComparison.OrdinalIgnoreCase) < 0) continue;

                var card = new SoftwareCard(item, exists, BuildIcon(item, exists));
                card.LaunchRequested += delegate (object s, SoftwareItem it)
                {
                    SoftwareLauncher.Launch(this, it, _appsDir);
                    Rebuild();
                };
                _grid.Controls.Add(card);
                shown++;
            }

            if (shown == 0)
            {
                _grid.Controls.Add(new Label { Text = "No software matches your search.", AutoSize = true, ForeColor = Theme.Muted, Font = new Font("Segoe UI", 11f), Margin = new Padding(4, 20, 0, 0) });
            }
            _grid.ResumeLayout();

            bool pack = File.Exists(Path.Combine(_rootDir, "Pack.zip"));
            _status.Text = string.Format("{0} of {1} installers available   |   Apps folder: {2}{3}   |   {4}   |   F5 = refresh",
                available, _items.Count, _appsDir, Directory.Exists(_appsDir) ? "" : " (not found)",
                pack ? "Pack.zip found" : "Pack.zip not found");
        }

        private static Image BuildIcon(SoftwareItem item, bool exists)
        {
            if (exists)
            {
                try
                {
                    using (Icon ico = Icon.ExtractAssociatedIcon(item.GetFullPathSafe()))
                    {
                        if (ico != null) return new Bitmap(ico.ToBitmap(), 48, 48);
                    }
                }
                catch { }
            }
            // Fallback: coloured badge with the first letter.
            Color c;
            switch (item.Category)
            {
                case SoftwareCategory.Browsers: c = Color.FromArgb(0, 132, 255); break;
                case SoftwareCategory.Drivers: c = Color.FromArgb(160, 90, 220); break;
                case SoftwareCategory.Utilities: c = Color.FromArgb(235, 150, 40); break;
                default: c = Color.FromArgb(50, 180, 120); break;
            }
            var bmp = new Bitmap(48, 48);
            using (var g = Graphics.FromImage(bmp))
            using (var br = new SolidBrush(exists ? c : Theme.Disabled))
            using (var f = new Font("Segoe UI Semibold", 20f))
            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.FillEllipse(br, 0, 0, 47, 47);
                g.DrawString(item.DisplayName.Substring(0, 1), f, Brushes.White, new RectangleF(0, 0, 48, 48), sf);
            }
            return bmp;
        }

        private void OpenAppsFolder()
        {
            try
            {
                if (!Directory.Exists(_appsDir))
                {
                    MessageBox.Show(this, "The Apps folder was not found:\n" + _appsDir + "\n\nCreate an \"Apps\" folder next to TuslakhUSB.exe and copy the installers into it.",
                        "Apps folder missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                Process.Start(new ProcessStartInfo("explorer.exe", "\"" + _appsDir + "\"") { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Cannot open folder", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowAbout()
        {
            MessageBox.Show(this,
                BrandInfo.AppName + " " + BrandInfo.Version + "\n" + BrandInfo.Motto + "\n\n" +
                "A portable launcher for the installers on this USB drive.\n" +
                "Open-source project. Nothing is downloaded, extracted or installed automatically.\n\n" +
                BrandInfo.Studio,
                "About " + BrandInfo.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
