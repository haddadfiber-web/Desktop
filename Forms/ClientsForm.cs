using Desktop.Data;
using Desktop.Models;
using Microsoft.EntityFrameworkCore;
using System.Drawing;

namespace Desktop.Forms;

public partial class ClientsForm : Form
{
    private readonly TextBox _code = Field();
    private readonly TextBox _nom = Field();
    private readonly TextBox _prenom = Field();
    private readonly TextBox _societe = Field();
    private readonly TextBox _telephone = Field();
    private readonly TextBox _email = Field();
    private readonly TextBox _adresse = Field();
    private readonly TextBox _ville = Field();
    private readonly TextBox _search = Field();
    private readonly DataGridView _grid = new();
    private readonly Label _count = new();
    private readonly Label _status = new();
    private int? _selectedId;
    private List<Client> _allClients = new();

    private static readonly Color Ink = Color.FromArgb(32, 52, 79);
    private static readonly Color Accent = Color.FromArgb(22, 119, 200);

    public ClientsForm()
    {
        InitializeComponent();
        BuildUi();
        if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)
            Load += async (_, _) => await LoadClientsAsync();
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
        header.Controls.Add(new Label { Text = "Répertoire clients", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Ink, AutoSize = true, Location = new Point(20, 13) });
        _count.Text = "Chargement des clients...";
        _count.ForeColor = Color.FromArgb(135, 148, 165);
        _count.AutoSize = true;
        _count.Location = new Point(22, 43);
        header.Controls.Add(_count);
        var add = ActionButton("+ Nouveau client", Accent, Color.White);
        add.Size = new Size(145, 36);
        add.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        add.Location = new Point(Math.Max(350, ClientSize.Width - 190), 18);
        add.Click += (_, _) => ClearForm();
        header.Controls.Add(add);
        layout.Controls.Add(header, 0, 0);

        var editor = Card();
        editor.Dock = DockStyle.Fill;
        editor.Controls.Add(new Label { Text = "Fiche client", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Ink, AutoSize = true, Location = new Point(20, 12) });
        var fields = new (string Label, TextBox Box)[]
        {
            ("Code client *", _code), ("Nom *", _nom), ("Prénom", _prenom),
            ("Société", _societe), ("Téléphone", _telephone), ("E-mail", _email),
            ("Adresse", _adresse), ("Ville", _ville)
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
        listing.Controls.Add(new Label { Text = "Liste des clients", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Ink, AutoSize = true, Location = new Point(20, 14) });
        _search.Size = new Size(260, 30);
        _search.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _search.Location = new Point(600, 13);
        _search.PlaceholderText = "Rechercher un client...";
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
        AddColumn("Nom", "Nom", 100);
        AddColumn("Prénom", "Prenom", 100);
        AddColumn("Société", "Societe", 130);
        AddColumn("Téléphone", "Telephone", 100);
        AddColumn("E-mail", "Email", 130);
        AddColumn("Ville", "Ville", 90);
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

    private async Task LoadClientsAsync()
    {
        try
        {
            await using var db = new DepotDbContext();
            await db.Database.EnsureCreatedAsync();
            var rows = await db.Clients.AsNoTracking().OrderBy(c => c.Nom).ThenBy(c => c.Prenom).ToListAsync();
            _allClients = rows;
            _grid.DataSource = rows;
            _count.Text = $"{rows.Count} client(s) enregistré(s)";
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
        var filtered = string.IsNullOrEmpty(q) ? _allClients.ToList() : _allClients.Where(c =>
            c.Code.Contains(q, StringComparison.OrdinalIgnoreCase) ||
            c.Nom.Contains(q, StringComparison.OrdinalIgnoreCase) ||
            c.Prenom.Contains(q, StringComparison.OrdinalIgnoreCase) ||
            c.Societe.Contains(q, StringComparison.OrdinalIgnoreCase) ||
            c.Telephone.Contains(q, StringComparison.OrdinalIgnoreCase) ||
            c.Ville.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
        _grid.DataSource = filtered;
    }

    private void SelectCurrent()
    {
        if (_grid.CurrentRow?.DataBoundItem is not Client c) return;
        _selectedId = c.Id;
        _code.Text = c.Code; _nom.Text = c.Nom; _prenom.Text = c.Prenom; _societe.Text = c.Societe;
        _telephone.Text = c.Telephone; _email.Text = c.Email; _adresse.Text = c.Adresse; _ville.Text = c.Ville;
        _status.Text = $"Modification de la fiche client {c.Code}.";
    }

    private void ClearForm()
    {
        _selectedId = null;
        _grid.ClearSelection();
        foreach (var box in new[] { _code, _nom, _prenom, _societe, _telephone, _email, _adresse, _ville }) box.Clear();
        _status.Text = "Nouvelle fiche client.";
        _code.Focus();
    }

    private async Task SaveAsync()
    {
        var code = _code.Text.Trim();
        var nom = _nom.Text.Trim();
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(nom))
        {
            MessageBox.Show("Le code client et le nom sont obligatoires.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            await using var db = new DepotDbContext();
            var duplicate = await db.Clients.AnyAsync(c => c.Code == code && c.Id != (_selectedId ?? 0));
            if (duplicate)
            {
                MessageBox.Show("Ce code client existe déjà. Veuillez choisir un autre code.", "Code déjà utilisé", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Client client;
            if (_selectedId.HasValue)
                client = await db.Clients.FirstAsync(c => c.Id == _selectedId.Value);
            else
            {
                client = new Client { DateCreation = DateTime.Now };
                db.Clients.Add(client);
            }

            client.Code = code; client.Nom = nom; client.Prenom = _prenom.Text.Trim();
            client.Societe = _societe.Text.Trim(); client.Telephone = _telephone.Text.Trim();
            client.Email = _email.Text.Trim(); client.Adresse = _adresse.Text.Trim(); client.Ville = _ville.Text.Trim();
            await db.SaveChangesAsync();
            await LoadClientsAsync();
            ClearForm();
            _status.Text = "Client enregistré avec succès.";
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
            MessageBox.Show("Veuillez sélectionner un client dans la liste.", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (MessageBox.Show("Confirmez-vous la suppression de ce client ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        try
        {
            await using var db = new DepotDbContext();
            var client = await db.Clients.FirstOrDefaultAsync(c => c.Id == _selectedId.Value);
            if (client is not null) { db.Clients.Remove(client); await db.SaveChangesAsync(); }
            await LoadClientsAsync();
            ClearForm();
            _status.Text = "Client supprimé.";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Erreur de suppression", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
