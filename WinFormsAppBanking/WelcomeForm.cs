public class WelcomeForm : Form
{
    public WelcomeForm()
    {
        Text = "Agricultural Bank of Nigeria";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(800, 560);
        BackColor = Color.White;
        FormClosed += (s, e) => Application.Exit();

        var title = new Label
        {
            Text = "Welcome to Agricultural Bank of Nigeria",
            Font = new Font("Segoe UI", 22, FontStyle.Bold),
            ForeColor = Color.FromArgb(0, 153, 0),
            Dock = DockStyle.Top,
            Height = 140,
            TextAlign = ContentAlignment.MiddleCenter
        };
        var subtitle = new Label
        {
            Text = "How can we help you today?",
            Font = new Font("Segoe UI", 16, FontStyle.Regular),
            ForeColor = Color.FromArgb(0, 153, 0),
            Dock = DockStyle.Top,
            Height = 60,
            TextAlign = ContentAlignment.MiddleCenter
        };

        var btnLogin = new Button
        {
            Text = "Login",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            BackColor = Color.FromArgb(0, 153, 0),
            ForeColor = Color.White,
            Width = 260,
            Height = 70
        };
        var btnSignup = new Button
        {
            Text = "Sign Up",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(0, 153, 0),
            Width = 260,
            Height = 70
        };

        btnLogin.Click += (s, e) => { Hide(); new LoginForm().Show(); };
        btnSignup.Click += (s, e) => { Hide(); new SignupForm().Show(); };

        Controls.AddRange(new Control[] { title, subtitle, btnLogin, btnSignup });

        Load += (s, e) =>
        {
            btnLogin.Left = (ClientSize.Width - btnLogin.Width) / 2;
            btnLogin.Top = 240;
            btnSignup.Left = (ClientSize.Width - btnSignup.Width) / 2;
            btnSignup.Top = 330;
        };
    }
}
