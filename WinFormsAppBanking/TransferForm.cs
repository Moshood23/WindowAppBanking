public class TransferForm : Form
{
    public TransferForm(Account account)
    {
        Text = "Transfer";
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(640, 320);
        BackColor = Color.White;

        var lbl = new Label { Text = $"Transfer from {account.Name} ({account.AccountNumber})", Font = new Font("Segoe UI", 12, FontStyle.Bold), Left = 12, Top = 12, AutoSize = true };
        var lblTo = new Label { Text = "To Account Number:", Left = 12, Top = 70, Font = new Font("Segoe UI", 12) };
        var txtTo = new TextBox { Left = 200, Top = 66, Width = 400, Font = new Font("Segoe UI", 14) };
        var lblAmt = new Label { Text = "Amount:", Left = 12, Top = 130, Font = new Font("Segoe UI", 12) };
        var txtAmt = new TextBox { Left = 200, Top = 126, Width = 400, Font = new Font("Segoe UI", 14) };

        var btn = new Button { Text = "Transfer", Left = 460, Top = 190, Width = 140, Height = 44, BackColor = Color.FromArgb(0, 153, 0), ForeColor = Color.White };
        btn.Click += (s, e) =>
        {
            var to = txtTo.Text.Trim();
            if (string.IsNullOrWhiteSpace(to)) { MessageBox.Show("Enter receiver account number."); return; }
            var recv = BankStore.FindByNumber(to);
            if (recv == null) { MessageBox.Show("Receiver not found."); return; }
            if (!decimal.TryParse(txtAmt.Text, out var amt) || amt <= 0) { MessageBox.Show("Enter valid amount."); return; }
            if (!account.TransferTo(recv, amt)) { MessageBox.Show("Insufficient funds."); return; }
            BankStore.Save();
            MessageBox.Show("Transfer completed.");
            Close();
        };

        Controls.AddRange(new Control[] { lbl, lblTo, txtTo, lblAmt, txtAmt, btn });
    }
}
