namespace Desktop.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(243, 246, 250);
        ClientSize = new Size(1440, 820);
        Font = new Font("Segoe UI", 9F);
        MinimumSize = new Size(1100, 680);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "DepotPro - Gestion de dépôt";
        ResumeLayout(false);
    }
}
