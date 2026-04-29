using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PassGuard
{
    public class Form1 : Form
    {
        private readonly PasswordService _passwordService = new PasswordService();

        private TextBox txtPassword;
        private Button btnCheck;
        private Label lblResult;
        private ProgressBar progressStrength;
        private ListBox lstHistory;

        private NumericUpDown numLength;
        private CheckBox chkLetters;
        private CheckBox chkDigits;
        private CheckBox chkSymbols;
        private TextBox txtGenerated;

        public Form1()
        {
            InitializeUi();
        }

        private void InitializeUi()
        {
            Text = "PassGuard";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(760, 530);
            MinimumSize = new Size(760, 530);
            BackColor = Color.FromArgb(245, 248, 252);
            Font = new Font("Segoe UI", 10F);

            var tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Appearance = TabAppearance.Normal
            };

            var tabCheck = new TabPage("Проверка") { BackColor = BackColor };
            var tabGenerator = new TabPage("Генератор") { BackColor = BackColor };

            tabs.TabPages.Add(tabCheck);
            tabs.TabPages.Add(tabGenerator);

            BuildCheckTab(tabCheck);
            BuildGeneratorTab(tabGenerator);

            Controls.Add(tabs);
        }

        private void BuildCheckTab(TabPage tab)
        {
            var panel = CreateCardPanel(new Rectangle(40, 30, 650, 400));
            tab.Controls.Add(panel);

            var lblTitle = new Label { Text = "Проверка надёжности пароля", ForeColor = Color.FromArgb(32, 53, 91), Font = new Font("Segoe UI Semibold", 14F), AutoSize = true, Location = new Point(25, 22) };
            panel.Controls.Add(lblTitle);

            txtPassword = new TextBox { Location = new Point(30, 75), Width = 430, UseSystemPasswordChar = true };
            panel.Controls.Add(txtPassword);

            btnCheck = CreateRoundedButton("Проверить", new Point(480, 72));
            btnCheck.Click += BtnCheck_Click;
            panel.Controls.Add(btnCheck);

            lblResult = new Label { Text = "Введите пароль и нажмите \"Проверить\"", AutoSize = true, Location = new Point(30, 125), ForeColor = Color.FromArgb(80, 91, 112) };
            panel.Controls.Add(lblResult);

            progressStrength = new ProgressBar { Location = new Point(30, 160), Width = 580, Height = 24, Maximum = 100 };
            panel.Controls.Add(progressStrength);

            var lblHistory = new Label { Text = "История проверок", AutoSize = true, Location = new Point(30, 210), ForeColor = Color.FromArgb(32, 53, 91), Font = new Font("Segoe UI Semibold", 11F) };
            panel.Controls.Add(lblHistory);

            lstHistory = new ListBox { Location = new Point(30, 240), Width = 580, Height = 120 };
            panel.Controls.Add(lstHistory);
        }

        private void BuildGeneratorTab(TabPage tab)
        {
            var panel = CreateCardPanel(new Rectangle(40, 30, 650, 400));
            tab.Controls.Add(panel);

            var lblTitle = new Label { Text = "Генератор паролей", ForeColor = Color.FromArgb(32, 53, 91), Font = new Font("Segoe UI Semibold", 14F), AutoSize = true, Location = new Point(25, 22) };
            panel.Controls.Add(lblTitle);

            panel.Controls.Add(new Label { Text = "Длина:", AutoSize = true, Location = new Point(30, 80) });
            numLength = new NumericUpDown { Location = new Point(90, 78), Minimum = 6, Maximum = 64, Value = 12, Width = 80 };
            panel.Controls.Add(numLength);

            chkLetters = new CheckBox { Text = "Буквы (A-Z)", Checked = true, Location = new Point(30, 120), AutoSize = true };
            chkDigits = new CheckBox { Text = "Цифры (0-9)", Checked = true, Location = new Point(30, 150), AutoSize = true };
            chkSymbols = new CheckBox { Text = "Спецсимволы (!@#)", Checked = true, Location = new Point(30, 180), AutoSize = true };
            panel.Controls.Add(chkLetters);
            panel.Controls.Add(chkDigits);
            panel.Controls.Add(chkSymbols);

            var btnGenerate = CreateRoundedButton("Сгенерировать", new Point(30, 225));
            btnGenerate.Click += BtnGenerate_Click;
            panel.Controls.Add(btnGenerate);

            txtGenerated = new TextBox { Location = new Point(30, 280), Width = 430, ReadOnly = true };
            panel.Controls.Add(txtGenerated);

            var btnCopy = CreateRoundedButton("Копировать", new Point(480, 277));
            btnCopy.Click += BtnCopy_Click;
            panel.Controls.Add(btnCopy);
        }

        private Panel CreateCardPanel(Rectangle bounds)
        {
            return new Panel
            {
                Bounds = bounds,
                BackColor = Color.White
            };
        }

        private Button CreateRoundedButton(string text, Point location)
        {
            var button = new Button
            {
                Text = text,
                Location = location,
                Width = 130,
                Height = 36,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(27, 72, 125),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;
            button.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, button.Width, button.Height, 18, 18));

            return button;
        }

        private void BtnCheck_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Введите пароль для проверки.", "PassGuard", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var strength = _passwordService.EvaluateStrength(txtPassword.Text);
            UpdateStrengthView(strength);
            lstHistory.Items.Insert(0, $"Проверка: {DateTime.Now:HH:mm:ss} | {lblResult.Text}");
        }

        private void UpdateStrengthView(PasswordStrength strength)
        {
            switch (strength)
            {
                case PasswordStrength.Weak:
                    lblResult.Text = "❌ Слабый пароль";
                    lblResult.ForeColor = Color.FromArgb(190, 40, 40);
                    progressStrength.Value = 30;
                    break;
                case PasswordStrength.Medium:
                    lblResult.Text = "⚠️ Средний пароль";
                    lblResult.ForeColor = Color.FromArgb(192, 142, 0);
                    progressStrength.Value = 65;
                    break;
                case PasswordStrength.Strong:
                    lblResult.Text = "✅ Сильный пароль";
                    lblResult.ForeColor = Color.FromArgb(20, 140, 75);
                    progressStrength.Value = 100;
                    break;
            }
        }

        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                string generated = _passwordService.GeneratePassword((int)numLength.Value, chkLetters.Checked, chkDigits.Checked, chkSymbols.Checked);
                txtGenerated.Text = generated;
                lstHistory?.Items.Insert(0, $"Генерация: {DateTime.Now:HH:mm:ss} | {generated}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PassGuard", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnCopy_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtGenerated.Text))
            {
                MessageBox.Show("Сначала сгенерируйте пароль.", "PassGuard", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Clipboard.SetText(txtGenerated.Text);
            MessageBox.Show("Пароль скопирован в буфер обмена.", "PassGuard", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        [System.Runtime.InteropServices.DllImport("gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);
    }
}
