public class DepositForm : Form
{
    public DepositForm(Account account)
    {
        Text = "Deposit";
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(520, 240);
        BackColor = Color.White;

        var lbl = new Label { Text = $"Deposit to {account.Name} ({account.AccountNumber})", Font = new Font("Segoe UI", 12, FontStyle.Bold), Left = 12, Top = 12, AutoSize = true };
        var lblAmt = new Label { Text = "Amount:", Left = 12, Top = 62, Font = new Font("Segoe UI", 12) };
        var txt = new TextBox { Left = 100, Top = 58, Width = 380, Font = new Font("Segoe UI", 14) };
        var btn = new Button { Text = "Deposit", Left = 340, Top = 112, Width = 140, Height = 44, BackColor = Color.FromArgb(0, 153, 0), ForeColor = Color.White };
        btn.Click += (s, e) =>
        {
            if (!decimal.TryParse(txt.Text, out var amt) || amt <= 0) { MessageBox.Show("Enter valid amount."); return; }
            account.Deposit(amt);
            BankStore.Save();
            MessageBox.Show("Deposit successful.");
            Close();
        };

        Controls.AddRange(new Control[] { lbl, lblAmt, txt, btn });
    }
}