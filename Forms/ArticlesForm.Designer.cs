#nullable disable
namespace Desktop.Forms;

partial class ArticlesForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            components?.Dispose();
        base.Dispose(disposing);
    }

    private TableLayoutPanel layout;
    private Panel panelHeader;
    private Label lblTitre;
    private Label lblCount;
    private Button btnNouveau;
    private Panel panelEditor;
    private Label lblFiche;
    private Label lblCode;
    private TextBox txtCode;
    private Label lblDesignation;
    private TextBox txtDesignation;
    private Label lblDescription;
    private TextBox txtDescription;
    private Label lblUnite;
    private TextBox txtUnite;
    private Label lblPrixAchat;
    private TextBox txtPrixAchat;
    private Label lblPrixVente;
    private TextBox txtPrixVente;
    private Label lblQuantite;
    private TextBox txtQuantite;
    private Button btnEnregistrer;
    private Button btnVider;
    private Label lblStatus;
    private Panel panelListing;
    private Panel panelListingTop;
    private Label lblListe;
    private FlowLayoutPanel flowActions;
    private TextBox txtSearch;
    private Button btnSupprimer;
    private DataGridView grid;
    private DataGridViewCellStyle styleHeader;
    private DataGridViewCellStyle styleCell;
    private DataGridViewTextBoxColumn colCode;
    private DataGridViewTextBoxColumn colDesignation;
    private DataGridViewTextBoxColumn colUnite;
    private DataGridViewTextBoxColumn colPrixAchat;
    private DataGridViewTextBoxColumn colPrixVente;
    private DataGridViewTextBoxColumn colQuantite;

    private void InitializeComponent()
    {
        this.layout = new TableLayoutPanel();
        this.panelHeader = new Panel();
        this.lblTitre = new Label();
        this.lblCount = new Label();
        this.btnNouveau = new Button();
        this.panelEditor = new Panel();
        this.lblFiche = new Label();
        this.lblCode = new Label();
        this.txtCode = new TextBox();
        this.lblDesignation = new Label();
        this.txtDesignation = new TextBox();
        this.lblDescription = new Label();
        this.txtDescription = new TextBox();
        this.lblUnite = new Label();
        this.txtUnite = new TextBox();
        this.lblPrixAchat = new Label();
        this.txtPrixAchat = new TextBox();
        this.lblPrixVente = new Label();
        this.txtPrixVente = new TextBox();
        this.lblQuantite = new Label();
        this.txtQuantite = new TextBox();
        this.btnEnregistrer = new Button();
        this.btnVider = new Button();
        this.lblStatus = new Label();
        this.panelListing = new Panel();
        this.panelListingTop = new Panel();
        this.lblListe = new Label();
        this.flowActions = new FlowLayoutPanel();
        this.txtSearch = new TextBox();
        this.btnSupprimer = new Button();
        this.grid = new DataGridView();
        this.styleHeader = new DataGridViewCellStyle();
        this.styleCell = new DataGridViewCellStyle();
        this.colCode = new DataGridViewTextBoxColumn();
        this.colDesignation = new DataGridViewTextBoxColumn();
        this.colUnite = new DataGridViewTextBoxColumn();
        this.colPrixAchat = new DataGridViewTextBoxColumn();
        this.colPrixVente = new DataGridViewTextBoxColumn();
        this.colQuantite = new DataGridViewTextBoxColumn();
        ((System.ComponentModel.ISupportInitialize)this.grid).BeginInit();
        this.layout.SuspendLayout();
        this.panelHeader.SuspendLayout();
        this.panelEditor.SuspendLayout();
        this.panelListing.SuspendLayout();
        this.panelListingTop.SuspendLayout();
        this.flowActions.SuspendLayout();
        this.SuspendLayout();
        // layout
        this.layout.BackColor = System.Drawing.Color.FromArgb(243, 246, 250);
        this.layout.ColumnCount = 1;
        this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.layout.Controls.Add(this.panelHeader, 0, 0);
        this.layout.Controls.Add(this.panelEditor, 0, 1);
        this.layout.Controls.Add(this.panelListing, 0, 2);
        this.layout.Dock = System.Windows.Forms.DockStyle.Fill;
        this.layout.Location = new System.Drawing.Point(0, 0);
        this.layout.Name = "layout";
        this.layout.RowCount = 3;
        this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 75F));
        this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 205F));
        this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.layout.Size = new System.Drawing.Size(1088, 638);
        // panelHeader
        this.panelHeader.BackColor = System.Drawing.Color.White;
        this.panelHeader.Controls.Add(this.btnNouveau);
        this.panelHeader.Controls.Add(this.lblCount);
        this.panelHeader.Controls.Add(this.lblTitre);
        this.panelHeader.Dock = System.Windows.Forms.DockStyle.Fill;
        this.panelHeader.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
        this.panelHeader.Name = "panelHeader";
        this.panelHeader.Padding = new System.Windows.Forms.Padding(12);
        // lblTitre
        this.lblTitre.AutoSize = true;
        this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTitre.ForeColor = System.Drawing.Color.FromArgb(32, 52, 79);
        this.lblTitre.Location = new System.Drawing.Point(20, 13);
        this.lblTitre.Name = "lblTitre";
        this.lblTitre.Text = "Catalogue des articles";
        // lblCount
        this.lblCount.AutoSize = true;
        this.lblCount.ForeColor = System.Drawing.Color.FromArgb(135, 148, 165);
        this.lblCount.Location = new System.Drawing.Point(22, 43);
        this.lblCount.Name = "lblCount";
        this.lblCount.Text = "Chargement des articles...";
        // btnNouveau
        this.btnNouveau.BackColor = System.Drawing.Color.FromArgb(22, 119, 200);
        this.btnNouveau.ForeColor = System.Drawing.Color.White;
        this.btnNouveau.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnNouveau.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnNouveau.FlatAppearance.BorderSize = 0;
        this.btnNouveau.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnNouveau.Location = new System.Drawing.Point(0, 0);
        this.btnNouveau.Name = "btnNouveau";
        this.btnNouveau.Size = new System.Drawing.Size(145, 36);
        this.btnNouveau.Text = "+ Nouvel article";
        this.btnNouveau.UseVisualStyleBackColor = false;
        this.btnNouveau.Dock = System.Windows.Forms.DockStyle.Right;
        this.btnNouveau.Click += new System.EventHandler(this.btnNouveau_Click);
        // panelEditor
        this.panelEditor.BackColor = System.Drawing.Color.White;
        this.panelEditor.Controls.Add(this.lblCode);
        this.panelEditor.Controls.Add(this.txtCode);
        this.panelEditor.Controls.Add(this.lblDesignation);
        this.panelEditor.Controls.Add(this.txtDesignation);
        this.panelEditor.Controls.Add(this.lblDescription);
        this.panelEditor.Controls.Add(this.txtDescription);
        this.panelEditor.Controls.Add(this.lblUnite);
        this.panelEditor.Controls.Add(this.txtUnite);
        this.panelEditor.Controls.Add(this.lblPrixAchat);
        this.panelEditor.Controls.Add(this.txtPrixAchat);
        this.panelEditor.Controls.Add(this.lblPrixVente);
        this.panelEditor.Controls.Add(this.txtPrixVente);
        this.panelEditor.Controls.Add(this.lblQuantite);
        this.panelEditor.Controls.Add(this.txtQuantite);
        this.panelEditor.Controls.Add(this.btnEnregistrer);
        this.panelEditor.Controls.Add(this.btnVider);
        this.panelEditor.Controls.Add(this.lblStatus);
        this.panelEditor.Controls.Add(this.lblFiche);
        this.panelEditor.Dock = System.Windows.Forms.DockStyle.Fill;
        this.panelEditor.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
        this.panelEditor.Name = "panelEditor";
        this.panelEditor.Padding = new System.Windows.Forms.Padding(12);
        // lblFiche
        this.lblFiche.AutoSize = true;
        this.lblFiche.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblFiche.ForeColor = System.Drawing.Color.FromArgb(32, 52, 79);
        this.lblFiche.Location = new System.Drawing.Point(20, 12);
        this.lblFiche.Name = "lblFiche";
        this.lblFiche.Text = "Fiche article";
        // lblCode
        this.lblCode.AutoSize = true;
        this.lblCode.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblCode.ForeColor = System.Drawing.Color.FromArgb(96, 112, 134);
        this.lblCode.Location = new System.Drawing.Point(20, 48);
        this.lblCode.Name = "lblCode";
        this.lblCode.Text = "Code article *";
        // txtCode
        this.txtCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtCode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtCode.Location = new System.Drawing.Point(20, 68);
        this.txtCode.Name = "txtCode";
        this.txtCode.Size = new System.Drawing.Size(185, 27);
        // lblDesignation
        this.lblDesignation.AutoSize = true;
        this.lblDesignation.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblDesignation.ForeColor = System.Drawing.Color.FromArgb(96, 112, 134);
        this.lblDesignation.Location = new System.Drawing.Point(225, 48);
        this.lblDesignation.Name = "lblDesignation";
        this.lblDesignation.Text = "Désignation *";
        // txtDesignation
        this.txtDesignation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtDesignation.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtDesignation.Location = new System.Drawing.Point(225, 68);
        this.txtDesignation.Name = "txtDesignation";
        this.txtDesignation.Size = new System.Drawing.Size(185, 27);
        // lblDescription
        this.lblDescription.AutoSize = true;
        this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(96, 112, 134);
        this.lblDescription.Location = new System.Drawing.Point(430, 48);
        this.lblDescription.Name = "lblDescription";
        this.lblDescription.Text = "Description";
        // txtDescription
        this.txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtDescription.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtDescription.Location = new System.Drawing.Point(430, 68);
        this.txtDescription.Name = "txtDescription";
        this.txtDescription.Size = new System.Drawing.Size(185, 27);
        // lblUnite
        this.lblUnite.AutoSize = true;
        this.lblUnite.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblUnite.ForeColor = System.Drawing.Color.FromArgb(96, 112, 134);
        this.lblUnite.Location = new System.Drawing.Point(635, 48);
        this.lblUnite.Name = "lblUnite";
        this.lblUnite.Text = "Unité";
        // txtUnite
        this.txtUnite.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtUnite.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtUnite.Location = new System.Drawing.Point(635, 68);
        this.txtUnite.Name = "txtUnite";
        this.txtUnite.Size = new System.Drawing.Size(185, 27);
        // lblPrixAchat
        this.lblPrixAchat.AutoSize = true;
        this.lblPrixAchat.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblPrixAchat.ForeColor = System.Drawing.Color.FromArgb(96, 112, 134);
        this.lblPrixAchat.Location = new System.Drawing.Point(20, 115);
        this.lblPrixAchat.Name = "lblPrixAchat";
        this.lblPrixAchat.Text = "Prix d'achat";
        // txtPrixAchat
        this.txtPrixAchat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtPrixAchat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtPrixAchat.Location = new System.Drawing.Point(20, 135);
        this.txtPrixAchat.Name = "txtPrixAchat";
        this.txtPrixAchat.Size = new System.Drawing.Size(185, 27);
        // lblPrixVente
        this.lblPrixVente.AutoSize = true;
        this.lblPrixVente.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblPrixVente.ForeColor = System.Drawing.Color.FromArgb(96, 112, 134);
        this.lblPrixVente.Location = new System.Drawing.Point(225, 115);
        this.lblPrixVente.Name = "lblPrixVente";
        this.lblPrixVente.Text = "Prix de vente";
        // txtPrixVente
        this.txtPrixVente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtPrixVente.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtPrixVente.Location = new System.Drawing.Point(225, 135);
        this.txtPrixVente.Name = "txtPrixVente";
        this.txtPrixVente.Size = new System.Drawing.Size(185, 27);
        // lblQuantite
        this.lblQuantite.AutoSize = true;
        this.lblQuantite.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblQuantite.ForeColor = System.Drawing.Color.FromArgb(96, 112, 134);
        this.lblQuantite.Location = new System.Drawing.Point(430, 115);
        this.lblQuantite.Name = "lblQuantite";
        this.lblQuantite.Text = "Quantité en stock";
        // txtQuantite
        this.txtQuantite.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtQuantite.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtQuantite.Location = new System.Drawing.Point(430, 135);
        this.txtQuantite.Name = "txtQuantite";
        this.txtQuantite.Size = new System.Drawing.Size(185, 27);
        // btnEnregistrer
        this.btnEnregistrer.BackColor = System.Drawing.Color.FromArgb(22, 119, 200);
        this.btnEnregistrer.ForeColor = System.Drawing.Color.White;
        this.btnEnregistrer.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnEnregistrer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnEnregistrer.FlatAppearance.BorderSize = 0;
        this.btnEnregistrer.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnEnregistrer.Location = new System.Drawing.Point(840, 67);
        this.btnEnregistrer.Name = "btnEnregistrer";
        this.btnEnregistrer.Size = new System.Drawing.Size(115, 34);
        this.btnEnregistrer.Text = "Enregistrer";
        this.btnEnregistrer.UseVisualStyleBackColor = false;
        this.btnEnregistrer.Click += new System.EventHandler(this.btnEnregistrer_Click);
        // btnVider
        this.btnVider.BackColor = System.Drawing.Color.FromArgb(233, 238, 245);
        this.btnVider.ForeColor = System.Drawing.Color.FromArgb(32, 52, 79);
        this.btnVider.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnVider.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnVider.FlatAppearance.BorderSize = 0;
        this.btnVider.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnVider.Location = new System.Drawing.Point(840, 110);
        this.btnVider.Name = "btnVider";
        this.btnVider.Size = new System.Drawing.Size(115, 34);
        this.btnVider.Text = "Vider";
        this.btnVider.UseVisualStyleBackColor = false;
        this.btnVider.Click += new System.EventHandler(this.btnVider_Click);
        // lblStatus
        this.lblStatus.AutoSize = true;
        this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(96, 112, 134);
        this.lblStatus.Location = new System.Drawing.Point(20, 178);
        this.lblStatus.Name = "lblStatus";
        // panelListing
        this.panelListing.BackColor = System.Drawing.Color.White;
        this.panelListing.Controls.Add(this.grid);
        this.panelListing.Controls.Add(this.panelListingTop);
        this.panelListing.Dock = System.Windows.Forms.DockStyle.Fill;
        this.panelListing.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
        this.panelListing.Name = "panelListing";
        this.panelListing.Padding = new System.Windows.Forms.Padding(12);
        // panelListingTop
        this.panelListingTop.Controls.Add(this.flowActions);
        this.panelListingTop.Controls.Add(this.lblListe);
        this.panelListingTop.Dock = System.Windows.Forms.DockStyle.Top;
        this.panelListingTop.Name = "panelListingTop";
        this.panelListingTop.Size = new System.Drawing.Size(1064, 48);
        // lblListe
        this.lblListe.AutoSize = true;
        this.lblListe.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblListe.ForeColor = System.Drawing.Color.FromArgb(32, 52, 79);
        this.lblListe.Location = new System.Drawing.Point(8, 6);
        this.lblListe.Name = "lblListe";
        this.lblListe.Text = "Liste des articles";
        // flowActions
        this.flowActions.Controls.Add(this.btnSupprimer);
        this.flowActions.Controls.Add(this.txtSearch);
        this.flowActions.Dock = System.Windows.Forms.DockStyle.Right;
        this.flowActions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        this.flowActions.Name = "flowActions";
        this.flowActions.Size = new System.Drawing.Size(400, 48);
        this.flowActions.WrapContents = false;
        // txtSearch
        this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtSearch.Name = "txtSearch";
        this.txtSearch.PlaceholderText = "Rechercher un article...";
        this.txtSearch.Size = new System.Drawing.Size(260, 27);
        this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
        // btnSupprimer
        this.btnSupprimer.BackColor = System.Drawing.Color.FromArgb(252, 235, 236);
        this.btnSupprimer.ForeColor = System.Drawing.Color.FromArgb(180, 35, 47);
        this.btnSupprimer.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnSupprimer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSupprimer.FlatAppearance.BorderSize = 0;
        this.btnSupprimer.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnSupprimer.Location = new System.Drawing.Point(0, 0);
        this.btnSupprimer.Name = "btnSupprimer";
        this.btnSupprimer.Size = new System.Drawing.Size(100, 30);
        this.btnSupprimer.Text = "Supprimer";
        this.btnSupprimer.UseVisualStyleBackColor = false;
        this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);
        // grid
        this.grid.AllowUserToAddRows = false;
        this.grid.AllowUserToDeleteRows = false;
        this.grid.AutoGenerateColumns = false;
        this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.grid.BackgroundColor = System.Drawing.Color.White;
        this.grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.styleHeader.BackColor = System.Drawing.Color.FromArgb(242, 245, 249);
        this.styleHeader.ForeColor = System.Drawing.Color.FromArgb(32, 52, 79);
        this.styleHeader.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.grid.ColumnHeadersDefaultCellStyle = this.styleHeader;
        this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colCode, this.colDesignation, this.colUnite, this.colPrixAchat, this.colPrixVente, this.colQuantite });
        this.styleCell.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.styleCell.SelectionBackColor = System.Drawing.Color.FromArgb(220, 235, 249);
        this.styleCell.SelectionForeColor = System.Drawing.Color.FromArgb(32, 52, 79);
        this.grid.DefaultCellStyle = this.styleCell;
        this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grid.EnableHeadersVisualStyles = false;
        this.grid.MultiSelect = false;
        this.grid.Name = "grid";
        this.grid.ReadOnly = true;
        this.grid.RowHeadersVisible = false;
        this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.grid.SelectionChanged += new System.EventHandler(this.grid_SelectionChanged);
        // colCode
        this.colCode.DataPropertyName = "Code";
        this.colCode.FillWeight = 75F;
        this.colCode.HeaderText = "Code";
        this.colCode.MinimumWidth = 75;
        this.colCode.Name = "colCode";
        this.colCode.ReadOnly = true;
        // colDesignation
        this.colDesignation.DataPropertyName = "Designation";
        this.colDesignation.FillWeight = 150F;
        this.colDesignation.HeaderText = "Désignation";
        this.colDesignation.MinimumWidth = 150;
        this.colDesignation.Name = "colDesignation";
        this.colDesignation.ReadOnly = true;
        // colUnite
        this.colUnite.DataPropertyName = "Unite";
        this.colUnite.FillWeight = 60F;
        this.colUnite.HeaderText = "Unité";
        this.colUnite.MinimumWidth = 60;
        this.colUnite.Name = "colUnite";
        this.colUnite.ReadOnly = true;
        // colPrixAchat
        this.colPrixAchat.DataPropertyName = "PrixAchat";
        this.colPrixAchat.FillWeight = 80F;
        this.colPrixAchat.HeaderText = "Prix d'achat";
        this.colPrixAchat.MinimumWidth = 80;
        this.colPrixAchat.Name = "colPrixAchat";
        this.colPrixAchat.ReadOnly = true;
        // colPrixVente
        this.colPrixVente.DataPropertyName = "PrixVente";
        this.colPrixVente.FillWeight = 80F;
        this.colPrixVente.HeaderText = "Prix de vente";
        this.colPrixVente.MinimumWidth = 80;
        this.colPrixVente.Name = "colPrixVente";
        this.colPrixVente.ReadOnly = true;
        // colQuantite
        this.colQuantite.DataPropertyName = "Quantite";
        this.colQuantite.FillWeight = 60F;
        this.colQuantite.HeaderText = "Stock";
        this.colQuantite.MinimumWidth = 60;
        this.colQuantite.Name = "colQuantite";
        this.colQuantite.ReadOnly = true;
        // ArticlesForm
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(243, 246, 250);
        this.ClientSize = new System.Drawing.Size(1100, 650);
        this.Controls.Add(this.layout);
        this.Name = "ArticlesForm";
        this.Padding = new System.Windows.Forms.Padding(0, 0, 12, 12);
        this.Text = "Gestion des articles";
        ((System.ComponentModel.ISupportInitialize)this.grid).EndInit();
        this.flowActions.ResumeLayout(false);
        this.panelListingTop.ResumeLayout(false);
        this.panelListingTop.PerformLayout();
        this.panelListing.ResumeLayout(false);
        this.panelEditor.ResumeLayout(false);
        this.panelEditor.PerformLayout();
        this.panelHeader.ResumeLayout(false);
        this.panelHeader.PerformLayout();
        this.layout.ResumeLayout(false);
        this.ResumeLayout(false);
    }
}
