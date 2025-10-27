public class LoginForm : Form
{
    TextBox txtAcc, txtPin;
    public LoginForm()
    {
        Text = "Login";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(720, 420);
        BackColor = Color.White;

        var lbl = new Label { Text = "Login", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.FromArgb(0, 153, 0), Dock = DockStyle.Top, Height = 90, TextAlign = ContentAlignment.MiddleCenter };

        var lblAcc = new Label { Text = "Account Number:", Left = 120, Top = 140, Width = 200, Font = new Font("Segoe UI", 12) };
        txtAcc = new TextBox { Left = 340, Top = 136, Width = 260, Font = new Font("Segoe UI", 12) };

        var lblPin = new Label { Text = "PIN:", Left = 120, Top = 190, Width = 200, Font = new Font("Segoe UI", 12) };
        txtPin = new TextBox { Left = 340, Top = 186, Width = 260, Font = new Font("Segoe UI", 12), UseSystemPasswordChar = true };

        var btnLogin = new Button { Text = "Login", Left = 340, Top = 240, Width = 140, Height = 48, BackColor = Color.FromArgb(0, 153, 0), ForeColor = Color.White, Font = new Font("Segoe UI", 12, FontStyle.Bold) };
        btnLogin.Click += (s, e) =>
        {
            var acc = BankStore.Login(txtAcc.Text.Trim(), txtPin.Text);
            if (acc == null) MessageBox.Show("Invalid account number or PIN.");
            else { Hide(); var dash = new DashboardForm(acc); dash.Show(); }
        };

        var btnBack = new Button { Text = "Back", Left = 520, Top = 240, Width = 80, Height = 48 };
        btnBack.Click += (s, e) => { Hide(); new WelcomeForm().Show(); };

        Controls.AddRange(new Control[] { lbl, lblAcc, txtAcc, lblPin, txtPin, btnLogin, btnBack });
        FormClosed += (s, e) => Application.Exit();
    }
}