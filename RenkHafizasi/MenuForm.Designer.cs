using System.Drawing;
using System.Windows.Forms;

namespace RenkHafizasi;

partial class MenuForm
{
    private Label lblBaslik;
    private Label lblKullanici;
    private Label lblRekor;
    private Button btnSeviye1;
    private Button btnSeviye2;
    private Button btnSkorlar;
    private Button btnCikis;
    private MenuStrip menuStrip1;
    private ToolStripMenuItem mnuOyun;
    private ToolStripMenuItem mnuSeviye1;
    private ToolStripMenuItem mnuSeviye2;
    private ToolStripMenuItem mnuSkorlar;
    private ToolStripMenuItem mnuOturum;

    private void InitializeComponent()
    {
        lblBaslik = new Label();
        lblKullanici = new Label();
        lblRekor = new Label();
        btnSeviye1 = new Button();
        btnSeviye2 = new Button();
        btnSkorlar = new Button();
        btnCikis = new Button();
        menuStrip1 = new MenuStrip();
        SuspendLayout();

        lblBaslik.Location = new Point(20, 41);
        lblBaslik.Size = new Size(410, 40);
        lblBaslik.Text = "Renk Hafızası";
        lblBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblBaslik.TextAlign = ContentAlignment.MiddleCenter;

        lblKullanici.Location = new Point(20, 86);
        lblKullanici.Size = new Size(410, 27);
        lblKullanici.Text = "Hoş geldin";
        lblKullanici.TextAlign = ContentAlignment.MiddleCenter;

        lblRekor.Location = new Point(20, 122);
        lblRekor.Size = new Size(410, 27);
        lblRekor.Text = "Seviye 1 rekoru: 0  |  Seviye 2 rekoru: 0";
        lblRekor.TextAlign = ContentAlignment.MiddleCenter;

        btnSeviye1.Location = new Point(28, 160);
        btnSeviye1.Size = new Size(394, 47);
        btnSeviye1.Text = "Seviye 1 — Normal · 10 puan/tur";
        btnSeviye1.TabIndex = 0;
        btnSeviye1.BackColor = Color.RoyalBlue;
        btnSeviye1.ForeColor = Color.White;
        btnSeviye1.FlatStyle = FlatStyle.Flat;
        btnSeviye1.UseVisualStyleBackColor = false;
        btnSeviye1.Click += Seviye1_Click;

        btnSeviye2.Location = new Point(28, 218);
        btnSeviye2.Size = new Size(394, 47);
        btnSeviye2.Text = "Seviye 2 — Zor · 20 puan/tur";
        btnSeviye2.TabIndex = 1;
        btnSeviye2.Click += Seviye2_Click;

        btnSkorlar.Location = new Point(28, 280);
        btnSkorlar.Size = new Size(394, 39);
        btnSkorlar.Text = "Skor geçmişi ve grafik";
        btnSkorlar.TabIndex = 2;
        btnSkorlar.Click += Skorlar_Click;

        btnCikis.Location = new Point(28, 327);
        btnCikis.Size = new Size(394, 33);
        btnCikis.Text = "Çıkış yap";
        btnCikis.TabIndex = 3;
        btnCikis.Click += Cikis_Click;


        mnuOyun = new ToolStripMenuItem();
        mnuSeviye1 = new ToolStripMenuItem();
        mnuSeviye2 = new ToolStripMenuItem();
        mnuSkorlar = new ToolStripMenuItem();
        mnuOturum = new ToolStripMenuItem();
        mnuOyun.Text = "Oyun";
        mnuSeviye1.Text = "Seviye 1";
        mnuSeviye2.Text = "Seviye 2";
        mnuOyun.DropDownItems.AddRange(new ToolStripItem[] { mnuSeviye1, mnuSeviye2 });
        mnuSkorlar.Text = "Skor geçmişi";
        mnuOturum.Text = "Çıkış yap";
        mnuSeviye1.Click += Seviye1_Click;
        mnuSeviye2.Click += Seviye2_Click;
        mnuSkorlar.Click += Skorlar_Click;
        mnuOturum.Click += Cikis_Click;
        menuStrip1.Dock = DockStyle.Top;
        menuStrip1.Items.AddRange(new ToolStripItem[] { mnuOyun, mnuSkorlar, mnuOturum });

        ClientSize = new Size(450, 373);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 245, 245);
        Font = new Font("Segoe UI", 11F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Renk Hafızası — Ana Menü";
        MainMenuStrip = menuStrip1;
        Controls.Add(lblBaslik);
        Controls.Add(lblKullanici);
        Controls.Add(lblRekor);
        Controls.Add(btnSeviye1);
        Controls.Add(btnSeviye2);
        Controls.Add(btnSkorlar);
        Controls.Add(btnCikis);
        Controls.Add(menuStrip1);
        ResumeLayout(false);
    }
}
