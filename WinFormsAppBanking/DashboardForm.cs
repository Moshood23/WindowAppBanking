using AgriculturalBankOfNigeria;

public class DashboardForm : Form
{
    private Account current;
    private Label lblBalance;
    public DashboardForm(Account acc)
    {
        current = acc;
        Text = $"Dashboard - {current.Name}";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(1000, 700);
        BackColor = Color.White;
        FormClosing += (s, e) => BankStore.Save();

        var lblWelcome = new Label { Text = $"Welcome, {current.Name}", Left = 20, Top = 20, Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = Color.FromArgb(0, 153, 0), AutoSize = true };
        lblBalance = new Label { Text = $"Account: {current.AccountNumber}    Balance: ₦{current.Balance:n2}", Left = 20, Top = 70, Font = new Font("Segoe UI", 14), AutoSize = true };

        var btnDeposit = new Button { Text = "Deposit", Left = 20, Top = 130, Width = 240, Height = 70, Font = new Font("Segoe UI", 14), BackColor = Color.FromArgb(0, 153, 0), ForeColor = Color.White };
        var btnWithdraw = new Button { Text = "Withdraw", Left = 280, Top = 130, Width = 240, Height = 70, Font = new Font("Segoe UI", 14), BackColor = Color.FromArgb(0, 153, 0), ForeColor = Color.White };
        var btnTransfer = new Button { Text = "Transfer", Left = 540, Top = 130, Width = 240, Height = 70, Font = new Font("Segoe UI", 14), BackColor = Color.FromArgb(0, 153, 0), ForeColor = Color.White };
        var btnInterest = new Button { Text = "Apply Monthly Interest", Left = 20, Top = 220, Width = 360, Height = 56, Font = new Font("Segoe UI", 12), BackColor = Color.White, ForeColor = Color.FromArgb(0, 153, 0) };
        var btnHistory = new Button { Text = "Last 10 Transactions", Left = 400, Top = 220, Width = 260, Height = 56, Font = new Font("Segoe UI", 12), BackColor = Color.White, ForeColor = Color.FromArgb(0, 153, 0) };
        var btnViewAccounts = new Button { Text = "View All Accounts", Left = 680, Top = 220, Width = 260, Height = 56, Font = new Font("Segoe UI", 12), BackColor = Color.White, ForeColor = Color.FromArgb(0, 153, 0) };
        var btnLogout = new Button { Text = "Logout", Left = 860, Top = 20, Width = 100, Height = 44, BackColor = Color.FromArgb(0, 153, 0), ForeColor = Color.White };

        btnDeposit.Click += (s, e) => { using var f = new DepositForm(current); f.ShowDialog(); RefreshBalance(); };
        btnWithdraw.Click += (s, e) => { using var f = new WithdrawForm(current); f.ShowDialog(); RefreshBalance(); };
        btnTransfer.Click += (s, e) => { using var f = new TransferForm(current); f.ShowDialog(); RefreshBalance(); };
        btnInterest.Click += (s, e) => { var interest = current.ApplyMonthlyInterest(); BankStore.Save(); MessageBox.Show(interest > 0 ? $"Interest credited ₦{interest:n2}" : "No interest credited."); RefreshBalance(); };
        btnHistory.Click += (s, e) => MessageBox.Show(current.Transactions.Any() ? string.Join("\n", current.Transactions) : "No transactions yet.", "Last 10 Transactions");
        btnViewAccounts.Click += (s, e) => { using var v = new ViewAccountsForm(); v.ShowDialog(); RefreshBalance(); };
        btnLogout.Click += (s, e) => { Hide(); new WelcomeForm().Show(); };

        Controls.AddRange(new Control[] { lblWelcome, lblBalance, btnDeposit, btnWithdraw, btnTransfer, btnInterest, btnHistory, btnViewAccounts, btnLogout });
    }

    private void RefreshBalance()
    {
        lblBalance.Text = $"Account: {current.AccountNumber}    Balance: ₦{current.Balance:n2}";
        BankStore.Save();
    }
}