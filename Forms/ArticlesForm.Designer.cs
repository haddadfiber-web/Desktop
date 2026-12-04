namespace Desktop.Forms;

partial class ArticlesForm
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
        ClientSize = new Size(1100, 650);
        Name = "ArticlesForm";
        Padding = new Padding(0, 0, 12, 12);
        Text = "Gestion des articles";
        ResumeLayout(false);
    }
}
