using Desktop.Data;
using Desktop.Models;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace Desktop.Forms;

[System.ComponentModel.DesignerCategory("Form")]
public partial class ArticlesForm : Form
{
    private int? _selectedId;
    private List<Article> _allArticles = new();

    public ArticlesForm()
    {
        InitializeComponent();
        if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)
            Load += async (_, _) => await LoadArticlesAsync();
    }

    private void btnNouveau_Click(object? sender, EventArgs e) => ClearForm();
    private async void btnEnregistrer_Click(object? sender, EventArgs e) => await SaveAsync();
    private void btnVider_Click(object? sender, EventArgs e) => ClearForm();
    private async void btnSupprimer_Click(object? sender, EventArgs e) => await DeleteAsync();
    private void txtSearch_TextChanged(object? sender, EventArgs e) => ApplySearch();
    private void grid_SelectionChanged(object? sender, EventArgs e) => SelectCurrent();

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
            grid.DataSource = rows;
            lblCount.Text = $"{rows.Count} article(s) enregistré(s)";
            lblStatus.Text = "Base de données SQLite connectée.";
            ApplySearch();
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Erreur de chargement : " + ex.Message;
            MessageBox.Show(ex.Message, "Erreur SQLite", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ApplySearch()
    {
        var q = txtSearch.Text.Trim();
        var filtered = string.IsNullOrEmpty(q) ? _allArticles.ToList() : _allArticles.Where(a =>
            a.Code.Contains(q, StringComparison.OrdinalIgnoreCase) ||
            a.Designation.Contains(q, StringComparison.OrdinalIgnoreCase) ||
            a.Description.Contains(q, StringComparison.OrdinalIgnoreCase) ||
            a.Unite.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
        grid.DataSource = filtered;
    }

    private void SelectCurrent()
    {
        if (grid.CurrentRow?.DataBoundItem is not Article a) return;
        _selectedId = a.Id;
        txtCode.Text = a.Code; txtDesignation.Text = a.Designation; txtDescription.Text = a.Description; txtUnite.Text = a.Unite;
        txtPrixAchat.Text = FormatDecimal(a.PrixAchat); txtPrixVente.Text = FormatDecimal(a.PrixVente); txtQuantite.Text = a.Quantite.ToString();
        lblStatus.Text = $"Modification de la fiche article {a.Code}.";
    }

    private void ClearForm()
    {
        _selectedId = null;
        grid.ClearSelection();
        foreach (var box in new[] { txtCode, txtDesignation, txtDescription, txtUnite, txtPrixAchat, txtPrixVente, txtQuantite }) box.Clear();
        lblStatus.Text = "Nouvelle fiche article.";
        txtCode.Focus();
    }

    private async Task SaveAsync()
    {
        var code = txtCode.Text.Trim();
        var designation = txtDesignation.Text.Trim();
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(designation))
        {
            MessageBox.Show("Le code article et la désignation sont obligatoires.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (!TryParseDecimal(txtPrixAchat.Text, out var prixAchat) || !TryParseDecimal(txtPrixVente.Text, out var prixVente))
        {
            MessageBox.Show("Les prix doivent être des nombres positifs.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var quantiteText = txtQuantite.Text.Trim();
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

            article.Code = code; article.Designation = designation; article.Description = txtDescription.Text.Trim();
            article.Unite = txtUnite.Text.Trim(); article.PrixAchat = prixAchat; article.PrixVente = prixVente; article.Quantite = quantite;
            await db.SaveChangesAsync();
            await LoadArticlesAsync();
            ClearForm();
            lblStatus.Text = "Article enregistré avec succès.";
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
            lblStatus.Text = "Article supprimé.";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Erreur de suppression", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
