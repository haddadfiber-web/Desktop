using Desktop.Data;
using Desktop.Models;
using Microsoft.EntityFrameworkCore;
using System.Drawing;
using System.Globalization;

namespace Desktop.Forms;

public partial class ArticlesForm : Form
{
    private readonly TextBox _code = Field();
    private readonly TextBox _designation = Field();
    private readonly TextBox _description = Field();
    private readonly TextBox _unite = Field();
    private readonly TextBox _prixAchat = Field();
    private readonly TextBox _prixVente = Field();
    private readonly TextBox _quantite = Field();
    private readonly TextBox _search = Field();
    private readonly DataGridView _grid = new();
    private readonly Label _count = new();
    private readonly Label _status = new();
    private int? _selectedId;
    private List<Article> _allArticles = new();

    private static readonly Color Ink = Color.FromArgb(32, 52, 79);
    private static readonly Color Accent = Color.FromArgb(22, 119, 200);

    public ArticlesForm()
    {
        InitializeComponent();
        BuildUi();
        if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)
            Load += async (_, _) => await LoadArticlesAsync();
    }

    private static TextBox Field() => new() { BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 9), Height = 29, Dock = DockStyle.Fill };

    private void BuildUi()
    {
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = BackColor };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 75));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 205));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(layout);

        var header = Card();
        header.Dock = DockStyle.Fill;
        header.Controls.Add(new Label { Text = "Catalogue des articles", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Ink, AutoSize = true, Location = new Point(20, 13) });
        _count.Text = "Chargement des articles...";
        _count.ForeColor = Color.FromArgb(135, 148, 165);
        _count.AutoSize = true;
        _count.Location = new Point(22, 43);
        header.Controls.Add(_count);
        var add = ActionButton("+ Nouvel article", Accent, Color.White);
        add.Size = new Size(145, 36);
        add.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        add.Location = new Point(Math.Max(350, ClientSize.Width - 190), 18);
        add.Click += (_, _) => ClearForm();
        header.Controls.Add(add);
        layout.Controls.Add(header, 0, 0);

        var editor = Card();
        editor.Dock = DockStyle.Fill;
        editor.Controls.Add(new Label { Text = "Fiche article", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Ink, AutoSize = true, Location = new Point(20, 12) });
        var fields = new (string Label, TextBox Box)[]
        {
            ("Code article *", _code), ("Désignation *", _designation), ("Description", _description), ("Unité", _unite),
            ("Prix d'achat", _prixAchat), ("Prix de vente", _prixVente), ("Quantité en stock", _quantite)
        };
        for (int i = 0; i < fields.Length; i++)
        {
            int col = i % 4, row = i / 4;
            int x = 20 + col * 205, y = 48 + row * 67;
            editor.Controls.Add(new Label { Text = fields[i].Label, ForeColor = Color.FromArgb(96, 112, 134), Font = new Font("Segoe UI", 8), AutoSize = true, Location = new Point(x, y) });
            fields[i].Box.Location = new Point(x, y + 20);
            fields[i].Box.Size = new Size(185, 28);
            fields[i].Box.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            editor.Controls.Add(fields[i].Box);
        }
        var save = ActionButton("Enregistrer", Accent, Color.White);
        save.Location = new Point(840, 67);
        save.Size = new Size(115, 34);
        save.Click += async (_, _) => await SaveAsync();
        editor.Controls.Add(save);
        var clear = ActionButton("Vider", Color.FromArgb(233, 238, 245), Ink);
        clear.Location = new Point(840, 110);
        clear.Size = new Size(115, 34);
        clear.Click += (_, _) => ClearForm();
        editor.Controls.Add(clear);
        _status.AutoSize = true;
        _status.ForeColor = Color.FromArgb(96, 112, 134);
        _status.Location = new Point(20, 178);
        editor.Controls.Add(_status);
        layout.Controls.Add(editor, 0, 1);

        var listing = Card();
        listing.Dock = DockStyle.Fill;
        listing.Controls.Add(new Label { Text = "Liste des articles", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Ink, AutoSize = true, Location = new Point(20, 14) });
        _search.Size = new Size(260, 30);
        _search.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _search.Location = new Point(600, 13);
        _search.PlaceholderText = "Rechercher un article...";
        _search.TextChanged += (_, _) => ApplySearch();
        listing.Controls.Add(_search);

        var delete = ActionButton("Supprimer", Color.FromArgb(252, 235, 236), Color.FromArgb(180, 35, 47));
        delete.Size = new Size(100, 32);
        delete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        delete.Location = new Point(875, 12);
        delete.Click += async (_, _) => await DeleteAsync();
        listing.Controls.Add(delete);

        _grid.Dock = DockStyle.Fill;
        _grid.Location = new Point(20, 55);
        _grid.Size = new Size(900, 400);
        _grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.MultiSelect = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.AutoGenerateColumns = false;
        _grid.RowHeadersVisible = false;
        _grid.BackgroundColor = Color.White;
        _grid.BorderStyle = BorderStyle.None;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.EnableHeadersVisualStyles = false;
        _grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(242, 245, 249);
        _grid.ColumnHeadersDefaultCellStyle.ForeColor = Ink;
        _grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8, FontStyle.Bold);
        _grid.DefaultCellStyle.Font = new Font("Segoe UI", 9);
        _grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 235, 249);
        _grid.DefaultCellStyle.SelectionForeColor = Ink;
        AddColumn("Code", "Code", 75);
        AddColumn("Désignation", "Designation", 150);
        AddColumn("Unité", "Unite", 60);
        AddColumn("Prix d'achat", "PrixAchat", 80);
        AddColumn("Prix de vente", "PrixVente", 80);
        AddColumn("Stock", "Quantite", 60);
        _grid.SelectionChanged += (_, _) => SelectCurrent();
        listing.Controls.Add(_grid);
        layout.Controls.Add(listing, 0, 2);
    }

    private void AddColumn(string title, string property, int minWidth) =>
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = title, DataPropertyName = property, MinimumWidth = minWidth, FillWeight = minWidth });

    private static Panel Card() => new() { BackColor = Color.White, Margin = new Padding(0, 0, 0, 10), Padding = new Padding(12) };

    private static Button ActionButton(string text, Color back, Color fore)
    {
        var button = new Button { Text = text, BackColor = back, ForeColor = fore, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8, FontStyle.Bold), Cursor = Cursors.Hand };
        button.FlatAppearance.BorderSize = 0;
        return button;
    }

    private static bool TryParseDecimal(string text, out decimal value)
    {
        text = text.Trim().Replace(',', '.');
        if (text.Length == 0) { value = 0; return true; }
        return decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value) && value >= 0;
    }

    private static string FormatDecimal(decimal value) => value.ToString("0.##", CultureInfo.CurrentCulture);

    // La base peut déjà exister sans la table Articles : EnsureCreated ne la crée pas dans ce cas.
    private static async Task EnsureArticlesTableAsync(DepotDbContext db)
    {
        await db.Database.EnsureCreatedAsync();
        await db.Database.ExecuteSqlRawAsync(@"CREATE TABLE IF NOT EXISTS ""Articles"" (
            ""Id"" INTEGER NOT NULL CONSTRAINT ""PK_Articles"" PRIMARY KEY AUTOINCREMENT,
            ""Code"" TEXT NOT NULL,
            ""Designation"" TEXT NOT NULL,
            ""Description"" TEXT NOT NULL,
            ""Unite"" TEXT NOT NULL,
            ""PrixAchat"" TEXT NOT NULL,
            ""PrixVente"" TEXT NOT NULL,
            ""Quantite"" INTEGER NOT NULL,
            ""DateCreation"" TEXT NOT NULL)");
        await db.Database.ExecuteSqlRawAsync(@"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_Articles_Code"" ON ""Articles"" (""Code"")");
    }

    private async Task LoadArticlesAsync()
    {
        try
        {
            await using var db = new DepotDbContext();
            await EnsureArticlesTableAsync(db);
            var rows = await db.Articles.AsNoTracking().OrderBy(a => a.Designation).ToListAsync();
            _allArticles = rows;
            _grid.DataSource = rows;
            _count.Text = $"{rows.Count} article(s) enregistré(s)";
            _status.Text = "Base de données SQLite connectée.";
            ApplySearch();
        }
        catch (Exception ex)
        {
            _status.Text = "Erreur de chargement : " + ex.Message;
            MessageBox.Show(ex.Message, "Erreur SQLite", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ApplySearch()
    {
        var q = _search.Text.Trim();
        var filtered = string.IsNullOrEmpty(q) ? _allArticles.ToList() : _allArticles.Where(a =>
            a.Code.Contains(q, StringComparison.OrdinalIgnoreCase) ||
            a.Designation.Contains(q, StringComparison.OrdinalIgnoreCase) ||
            a.Description.Contains(q, StringComparison.OrdinalIgnoreCase) ||
            a.Unite.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
        _grid.DataSource = filtered;
    }

    private void SelectCurrent()
    {
        if (_grid.CurrentRow?.DataBoundItem is not Article a) return;
        _selectedId = a.Id;
        _code.Text = a.Code; _designation.Text = a.Designation; _description.Text = a.Description; _unite.Text = a.Unite;
        _prixAchat.Text = FormatDecimal(a.PrixAchat); _prixVente.Text = FormatDecimal(a.PrixVente); _quantite.Text = a.Quantite.ToString();
        _status.Text = $"Modification de la fiche article {a.Code}.";
    }

    private void ClearForm()
    {
        _selectedId = null;
        _grid.ClearSelection();
        foreach (var box in new[] { _code, _designation, _description, _unite, _prixAchat, _prixVente, _quantite }) box.Clear();
        _status.Text = "Nouvelle fiche article.";
        _code.Focus();
    }

    private async Task SaveAsync()
    {
        var code = _code.Text.Trim();
        var designation = _designation.Text.Trim();
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(designation))
        {
            MessageBox.Show("Le code article et la désignation sont obligatoires.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (!TryParseDecimal(_prixAchat.Text, out var prixAchat) || !TryParseDecimal(_prixVente.Text, out var prixVente))
        {
            MessageBox.Show("Les prix doivent être des nombres positifs.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var quantiteText = _quantite.Text.Trim();
        int quantite = 0;
        if (quantiteText.Length > 0 && (!int.TryParse(quantiteText, out quantite) || quantite < 0))
        {
            MessageBox.Show("La quantité doit être un nombre entier positif.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            await using var db = new DepotDbContext();
            await EnsureArticlesTableAsync(db);
            var duplicate = await db.Articles.AnyAsync(a => a.Code == code && a.Id != (_selectedId ?? 0));
            if (duplicate)
            {
                MessageBox.Show("Ce code article existe déjà. Veuillez choisir un autre code.", "Code déjà utilisé", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Article article;
            if (_selectedId.HasValue)
                article = await db.Articles.FirstAsync(a => a.Id == _selectedId.Value);
            else
            {
                article = new Article { DateCreation = DateTime.Now };
                db.Articles.Add(article);
            }

            article.Code = code; article.Designation = designation; article.Description = _description.Text.Trim();
            article.Unite = _unite.Text.Trim(); article.PrixAchat = prixAchat; article.PrixVente = prixVente; article.Quantite = quantite;
            await db.SaveChangesAsync();
            await LoadArticlesAsync();
            ClearForm();
            _status.Text = "Article enregistré avec succès.";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Erreur d'enregistrement", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task DeleteAsync()
    {
        if (!_selectedId.HasValue)
        {
            MessageBox.Show("Veuillez sélectionner un article dans la liste.", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (MessageBox.Show("Confirmez-vous la suppression de cet article ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        try
        {
            await using var db = new DepotDbContext();
            var article = await db.Articles.FirstOrDefaultAsync(a => a.Id == _selectedId.Value);
            if (article is not null) { db.Articles.Remove(article); await db.SaveChangesAsync(); }
            await LoadArticlesAsync();
            ClearForm();
            _status.Text = "Article supprimé.";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Erreur de suppression", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
