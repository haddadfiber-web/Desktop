using System.Drawing;
using Desktop.Data;
using Desktop.Models;

namespace Desktop.Forms;

public partial class MainForm : Form
{
    private readonly Panel _sidebar = new();
    private readonly Panel _content = new();
    private readonly Label _pageTitle = new();
    private readonly Label _pageSubtitle = new();

    private static readonly Color Navy = Color.FromArgb(23, 43, 77);
    private static readonly Color Accent = Color.FromArgb(22, 119, 200);
    private static readonly Color Page = Color.FromArgb(243, 246, 250);
    private static readonly Color Ink = Color.FromArgb(32, 52, 79);

    public MainForm()
    {
        InitializeComponent();
        BuildShell();
        ShowDashboard();
    }

    private void BuildShell()
    {
        _sidebar.Dock = DockStyle.Left;
        _sidebar.Width = 250;
        _sidebar.BackColor = Navy;
        _sidebar.Padding = new Padding(10, 0, 10, 12);
        Controls.Add(_sidebar);

        var brand = new Panel { Dock = DockStyle.Top, Height = 105, Padding = new Padding(12, 24, 8, 8) };
        brand.Controls.Add(new Label { Text = "DEPOT PRO", ForeColor = Color.White, Font = new Font("Segoe UI", 21, FontStyle.Bold), AutoSize = true, Location = new Point(8, 8) });
        brand.Controls.Add(new Label { Text = "GESTION & LOGISTIQUE", ForeColor = Color.FromArgb(159, 180, 206), Font = new Font("Segoe UI", 8, FontStyle.Bold), AutoSize = true, Location = new Point(10, 48) });
        _sidebar.Controls.Add(brand);

        var footer = new Panel { Dock = DockStyle.Bottom, Height = 58, Padding = new Padding(10, 8, 5, 0) };
        footer.Controls.Add(new Label { Text = "Connecté : Administrateur\nVersion 1.0 • .NET 8 WinForms", ForeColor = Color.FromArgb(159, 180, 206), Font = new Font("Segoe UI", 8), AutoSize = true });
        _sidebar.Controls.Add(footer);

        var nav = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, Padding = new Padding(0, 8, 0, 0), BackColor = Navy };
        _sidebar.Controls.Add(nav);
        AddSection(nav, "ESPACE DE TRAVAIL");
        AddNav(nav, "▦   Tableau de bord", "Tableau de bord", true);
        AddSection(nav, "GESTION DU STOCK");
        AddNav(nav, "▤   Articles", "Articles");
        AddNav(nav, "⇩   Réceptions", "Réceptions");
        AddNav(nav, "⇧   Expéditions", "Expéditions");
        AddNav(nav, "▣   Mouvements de stock", "Mouvements de stock");
        AddNav(nav, "▧   Inventaires", "Inventaires");
        AddSection(nav, "PARTENAIRES");
        AddNav(nav, "♙   Fournisseurs", "Fournisseurs");
        AddNav(nav, "♧   Clients", "Clients");
        AddSection(nav, "PILOTAGE");
        AddNav(nav, "▥   Rapports", "Rapports");
        AddNav(nav, "⚙   Paramètres", "Paramètres");

        var main = new Panel { Dock = DockStyle.Fill, BackColor = Page };
        Controls.Add(main);
        main.BringToFront();

        var top = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = Color.White, Padding = new Padding(28, 12, 28, 8) };
        top.Controls.Add(new Label { Text = "GESTION DE DÉPÔT\nEspace de travail", ForeColor = Ink, Font = new Font("Segoe UI", 11, FontStyle.Bold), AutoSize = true, Location = new Point(28, 12) });
        var status = new Label { Text = "●  Système opérationnel", ForeColor = Color.FromArgb(80, 112, 134), AutoSize = true, Anchor = AnchorStyles.Top | AnchorStyles.Right, Location = new Point(Math.Max(400, Width - 470), 27) };
        top.Controls.Add(status);
        main.Controls.Add(top);

        var pageHeader = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = Page, Padding = new Padding(30, 15, 20, 5) };
        _pageTitle.AutoSize = true;
        _pageTitle.Font = new Font("Segoe UI", 24, FontStyle.Bold);
        _pageTitle.ForeColor = Ink;
        _pageTitle.Location = new Point(30, 12);
        _pageSubtitle.AutoSize = true;
        _pageSubtitle.ForeColor = Color.FromArgb(120, 135, 154);
        _pageSubtitle.Location = new Point(32, 61);
        pageHeader.Controls.Add(_pageTitle);
        pageHeader.Controls.Add(_pageSubtitle);
        main.Controls.Add(pageHeader);

        _content.Dock = DockStyle.Fill;
        _content.Padding = new Padding(30, 5, 30, 30);
        _content.AutoScroll = true;
        main.Controls.Add(_content);
        _content.BringToFront();
        _sidebar.BringToFront();
    }

    private void AddSection(FlowLayoutPanel nav, string title)
    {
        nav.Controls.Add(new Label { Text = title, ForeColor = Color.FromArgb(120, 145, 176), Font = new Font("Segoe UI", 8, FontStyle.Bold), Width = 215, Height = 27, Padding = new Padding(10, 10, 0, 0), Margin = new Padding(5, 12, 0, 0) });
    }

    private void AddNav(FlowLayoutPanel nav, string caption, string section, bool active = false)
    {
        var button = new Button
        {
            Text = caption, Tag = section, Width = 218, Height = 43, TextAlign = ContentAlignment.MiddleLeft,
            FlatStyle = FlatStyle.Flat, ForeColor = Color.FromArgb(220, 230, 242),
            BackColor = active ? Color.FromArgb(36, 85, 138) : Navy,
            Font = new Font("Segoe UI", 9.5F), Padding = new Padding(12, 0, 0, 0),
            Margin = new Padding(2, 2, 2, 2), Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(41, 70, 108);
        button.Click += (_, _) => Navigate(section);
        nav.Controls.Add(button);
    }

    private void Navigate(string section)
    {
        if (section == "Tableau de bord") { ShowDashboard(); return; }
        _pageTitle.Text = section;
        _pageSubtitle.Text = section switch
        {
            "Clients" => "Gestion de la fiche client et du portefeuille clients",
            "Articles" => "Gestion du catalogue des articles et des stocks",
            _ => $"Espace de gestion : {section.ToLowerInvariant()}"
        };
        _content.Controls.Clear();
        if (section == "Articles")
        {
            var articlesView = new ArticlesForm { TopLevel = false, FormBorderStyle = FormBorderStyle.None, Dock = DockStyle.Fill };
            _content.Controls.Add(articlesView);
            articlesView.Show();
            return;
        }
        if (section == "Clients")
        {
            var view = new ClientsForm { TopLevel = false, FormBorderStyle = FormBorderStyle.None, Dock = DockStyle.Fill };
            _content.Controls.Add(view);
            view.Show();
            return;
        }

        var card = CreateCard(new Point(0, 0), new Size(Math.Max(600, _content.ClientSize.Width - 65), 150));
        card.Controls.Add(new Label { Text = $"Bienvenue dans le module « {section} ».\n\nCe module sera développé dans les prochaines étapes.", ForeColor = Ink, Font = new Font("Segoe UI", 11), AutoSize = true, Location = new Point(24, 25) });
        _content.Controls.Add(card);
    }

    private void ShowDashboard()
    {
        _pageTitle.Text = "Tableau de bord";
        _pageSubtitle.Text = "Vue d'ensemble de votre activité de dépôt";
        _content.Controls.Clear();

        var metrics = new FlowLayoutPanel { Location = new Point(0, 0), Size = new Size(Math.Max(700, _content.ClientSize.Width - 65), 125), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, WrapContents = false };
        AddMetric(metrics, "ARTICLES RÉFÉRENCÉS", "1 248", "Catalogue des articles", Color.FromArgb(34, 160, 107));
        AddMetric(metrics, "RÉCEPTIONS DU JOUR", "18", "Opérations enregistrées", Accent);
        AddMetric(metrics, "EXPÉDITIONS DU JOUR", "12", "Bons de sortie", Accent);
        AddMetric(metrics, "ALERTES DE STOCK", "5", "Articles à réapprovisionner", Color.FromArgb(199, 123, 25));
        _content.Controls.Add(metrics);

        var recent = CreateCard(new Point(0, 145), new Size(Math.Max(400, (_content.ClientSize.Width - 95) * 2 / 3), 280));
        recent.Controls.Add(new Label { Text = "Activité récente", Font = new Font("Segoe UI", 15, FontStyle.Bold), ForeColor = Ink, AutoSize = true, Location = new Point(22, 20) });
        recent.Controls.Add(new Label { Text = "Réception REC-2026-018     03/12/2026     Validée\n\nExpédition EXP-2026-011   03/12/2026     En cours\n\nInventaire INV-2026-004    02/12/2026     Brouillon", Font = new Font("Segoe UI", 10), ForeColor = Color.FromArgb(70, 88, 110), AutoSize = true, Location = new Point(24, 75) });
        _content.Controls.Add(recent);

        var quick = CreateCard(new Point(recent.Right + 16, 145), new Size(Math.Max(250, _content.ClientSize.Width - recent.Width - 110), 280));
        quick.Controls.Add(new Label { Text = "Accès rapides", Font = new Font("Segoe UI", 15, FontStyle.Bold), ForeColor = Ink, AutoSize = true, Location = new Point(20, 20) });
        var quickButton = new Button { Text = "♧  Gestion des clients", Location = new Point(20, 75), Size = new Size(210, 42), BackColor = Color.FromArgb(234, 243, 252), ForeColor = Accent, FlatStyle = FlatStyle.Flat };
        quickButton.FlatAppearance.BorderSize = 0;
        quickButton.Click += (_, _) => Navigate("Clients");
        quick.Controls.Add(quickButton);
        _content.Controls.Add(quick);
    }

    private static Panel CreateCard(Point location, Size size) =>
        new() { Location = location, Size = size, BackColor = Color.White, Padding = new Padding(20) };

    private static void AddMetric(FlowLayoutPanel host, string title, string value, string note, Color noteColor)
    {
        var card = new Panel { Width = Math.Max(150, (host.Width - 36) / 4), Height = 108, BackColor = Color.White, Margin = new Padding(0, 0, 12, 0), Padding = new Padding(15) };
        card.Controls.Add(new Label { Text = title, ForeColor = Color.FromArgb(120, 135, 154), Font = new Font("Segoe UI", 7.5F, FontStyle.Bold), AutoSize = true, Location = new Point(14, 12) });
        card.Controls.Add(new Label { Text = value, ForeColor = Ink, Font = new Font("Segoe UI", 24, FontStyle.Bold), AutoSize = true, Location = new Point(14, 34) });
        card.Controls.Add(new Label { Text = note, ForeColor = noteColor, Font = new Font("Segoe UI", 8), AutoSize = true, Location = new Point(14, 79) });
        host.Controls.Add(card);
    }
}
