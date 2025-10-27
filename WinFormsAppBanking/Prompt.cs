public static class Prompt
{
    public static string Show(string text, string title, bool password = false)
    {
        using var f = new Form()
        {
            Width = 480,
            Height = 160,
            Text = title,
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false
        };
        var lbl = new Label { Left = 10, Top = 8, Width = 440, Text = text };
        var txt = new TextBox { Left = 10, Top = 36, Width = 440 };
        if (password) txt.UseSystemPasswordChar = true;
        var ok = new Button { Text = "OK", Left = 272, Top = 68, Width = 80, DialogResult = DialogResult.OK };
        var cancel = new Button { Text = "Cancel", Left = 364, Top = 68, Width = 80, DialogResult = DialogResult.Cancel };
        f.Controls.AddRange(new Control[] { lbl, txt, ok, cancel });
        f.AcceptButton = ok; f.CancelButton = cancel;
        return f.ShowDialog() == DialogResult.OK ? txt.Text : null;
    }
}