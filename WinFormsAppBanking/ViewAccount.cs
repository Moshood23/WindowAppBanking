public class ViewAccountsForm : Form
{
    private DataGridView dgv;
    private TextBox txtSearch;
    public ViewAccountsForm()
    {
        Text = "All Created Accounts";
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(1100, 600);
        BackColor = Color.White;

        var lbl = new Label { Text = "All Accounts", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.FromArgb(0, 153, 0), Left = 12, Top = 12, AutoSize = true };

        txtSearch = new TextBox { Left = 12, Top = 60, Width = 400, Font = new Font("Segoe UI", 12) };
        var btnSearch = new Button { Text = "Search (by acc no / name)", Left = 430, Top = 56, Width = 220, Height = 36, BackColor = Color.FromArgb(0, 153, 0), ForeColor = Color.White };
        btnSearch.Click += (s, e) => RefreshGrid(txtSearch.Text.Trim());

        var btnRefresh = new Button { Text = "Refresh", Left = 670, Top = 56, Width = 120, Height = 36 };
        btnRefresh.Click += (s, e) => RefreshGrid();

        dgv = new DataGridView { Left = 12, Top = 110, Width = 1060, Height = 420, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
        dgv.CellDoubleClick += Dgv_CellDoubleClick;

        Controls.AddRange(new Control[] { lbl, txtSearch, btnSearch, btnRefresh, dgv });

        Load += (s, e) => RefreshGrid();
    }

    private void Dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var accNo = dgv.Rows[e.RowIndex].Cells["AccountNumber"].Value?.ToString();
        if (accNo == null) return;
        var acc = BankStore.FindByNumber(accNo);
        if (acc == null) return;
        // show transactions for selected account
        MessageBox.Show(acc.Transactions.Any() ? string.Join("\n", acc.Transactions) : "No transactions", $"Transactions for {acc.AccountNumber}");
    }

    private void RefreshGrid(string filter = "")
    {
        var list = BankStore.Accounts.Select(a => new
        {
            a.AccountNumber,
            a.Name,
            Type = a is SavingsAccount ? "Savings" : "Current",
            Balance = a.Balance,
            Created = a.Created.ToString("yyyy-MM-dd HH:mm:ss"),
            Recent = a.Transactions.FirstOrDefault() ?? ""
        }).ToList();

        if (!string.IsNullOrWhiteSpace(filter))
        {
            filter = filter.ToLower();
            list = list.Where(x => (x.AccountNumber?.ToLower().Contains(filter) ?? false) || (x.Name?.ToLower().Contains(filter) ?? false)).ToList();
        }

        dgv.DataSource = list;
        // ensure columns have appropriate names
        if (dgv.Columns["AccountNumber"] != null) dgv.Columns["AccountNumber"].HeaderText = "Account Number";
        if (dgv.Columns["Name"] != null) dgv.Columns["Name"].HeaderText = "Account Holder";
        if (dgv.Columns["Type"] != null) dgv.Columns["Type"].HeaderText = "Type";
        if (dgv.Columns["Balance"] != null) { dgv.Columns["Balance"].DefaultCellStyle.Format = "C2"; dgv.Columns["Balance"].HeaderText = "Balance"; }
        if (dgv.Columns["Created"] != null) dgv.Columns["Created"].HeaderText = "Created";
        if (dgv.Columns["Recent"] != null) dgv.Columns["Recent"].HeaderText = "Most Recent Transaction (double-click row for full history)";
    }
}