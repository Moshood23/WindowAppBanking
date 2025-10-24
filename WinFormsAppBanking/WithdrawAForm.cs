public class WithdrawForm : Form
{
    public WithdrawForm(Account account)
    {
        Text = "Withdraw";
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(520, 260);
        BackColor = Color.White;

        var lbl = new Label { Text = $"Withdraw from {account.Name} ({account.AccountNumber})", Font = new Font("Segoe UI", 12, FontStyle.Bold), Left = 12, Top = 12, AutoSize = true };
        var lblAmt = new Label { Text = "Amount:", Left = 12, Top = 70, Font = new Font("Segoe UI", 12) };
        var txt = new TextBox { Left = 100, Top = 66, Width = 380, Font = new Font("Segoe UI", 14) };
        var btn = new Button { Text = "Withdraw", Left = 340, Top = 120, Width = 140, Height = 44, BackColor = Color.FromArgb(0, 153, 0), ForeColor = Color.White };
        btn.Click += (s, e) =>
        {
            if (!decimal.TryParse(txt.Text, out var amt) || amt <= 0) { MessageBox.Show("Enter valid amount."); return; }
            if (!account.Withdraw(amt)) { MessageBox.Show("Insufficient funds."); return; }
            BankStore.Save();
            MessageBox.Show("Withdrawal successful.");
            Close();
        };

        Controls.AddRange(new Control[] { lbl, lblAmt, txt, btn });
    }
}