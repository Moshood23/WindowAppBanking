public class SignupForm : Form
{
    TextBox txtName, txtPin;
    ComboBox cmbType;
    public SignupForm()
    {
        Text = "Sign Up";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(820, 480);
        BackColor = Color.White;
        FormClosed += (s, e) => Application.Exit();

        var lbl = new Label { Text = "Create Account", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.FromArgb(0, 153, 0), Dock = DockStyle.Top, Height = 100, TextAlign = ContentAlignment.MiddleCenter };

        var lblName = new Label { Text = "Full name (letters & spaces only):", Left = 80, Top = 140, Width = 340, Font = new Font("Segoe UI", 12) };
        txtName = new TextBox { Left = 440, Top = 136, Width = 280, Font = new Font("Segoe UI", 12) };

        var lblPin = new Label { Text = "PIN (4-8 chars):", Left = 80, Top = 190, Width = 340, Font = new Font("Segoe UI", 12) };
        txtPin = new TextBox { Left = 440, Top = 186, Width = 280, Font = new Font("Segoe UI", 12), UseSystemPasswordChar = true };

        var lblType = new Label { Text = "Account Type:", Left = 80, Top = 240, Width = 340, Font = new Font("Segoe UI", 12) };
        cmbType = new ComboBox { Left = 440, Top = 236, Width = 280, Font = new Font("Segoe UI", 12), DropDownStyle = ComboBoxStyle.DropDownList };
        cmbType.Items.AddRange(new object[] { "Savings", "Current" });

        var btnCreate = new Button { Text = "Create Account", Left = 440, Top = 300, Width = 180, Height = 50, BackColor = Color.FromArgb(0, 153, 0), ForeColor = Color.White, Font = new Font("Segoe UI", 12, FontStyle.Bold) };
        btnCreate.Click += (s, e) =>
        {
            var name = txtName.Text.Trim();
            var pin = txtPin.Text;
            var type = cmbType.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(pin) || string.IsNullOrWhiteSpace(type))
            {
                MessageBox.Show("Provide name, PIN and account type.");
                return;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(name, @"^[A-Za-z ]+$"))
            {
                MessageBox.Show("Name: letters and spaces only.");
                return;
            }
            if (pin.Length < 4 || pin.Length > 8)
            {
                MessageBox.Show("PIN must be 4-8 characters.");
                return;
            }
            var acc = BankStore.Create(name, pin, type);
            MessageBox.Show($"Created: {acc.AccountNumber}", "Success");
            Hide(); new LoginForm().Show();
        };

        var btnBack = new Button { Text = "Back", Left = 640, Top = 300, Width = 80, Height = 50 };
        btnBack.Click += (s, e) => { Hide(); new WelcomeForm().Show(); };

        Controls.AddRange(new Control[] { lbl, lblName, txtName, lblPin, txtPin, lblType, cmbType, btnCreate, btnBack });
    }
}