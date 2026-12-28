using System.Drawing;
using System.Windows.Forms;

namespace RenkHafizasi;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    private Button btnKirmizi, btnYesil, btnMavi, btnSari, btnBaslat;
    private Label lblBaslik, lblSkor, lblRekor, lblDurum;
    private Timer oyunZamani;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lblBaslik = new Label();
        lblSkor = new Label();
        lblRekor = new Label();
        lblDurum = new Label();
        btnKirmizi = new Button();
        btnYesil = new Button();
        btnMavi = new Button();
        btnSari = new Button();
        btnBaslat = new Button();
        oyunZamani = new Timer(components);
        SuspendLayout();

        lblBaslik.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
        lblBaslik.Location = new Point(20, 15);
        lblBaslik.Size = new Size(350, 38);
        lblBaslik.Text = "Renk Hafızası";
        lblBaslik.TextAlign = ContentAlignment.MiddleCenter;

        lblSkor.Location = new Point(20, 64);
        lblSkor.Size = new Size(170, 27);
        lblSkor.Text = "Puan: 0";
        lblSkor.TextAlign = ContentAlignment.MiddleLeft;

        lblRekor.Location = new Point(200, 64);
        lblRekor.Size = new Size(170, 27);
        lblRekor.Text = "Rekor: 0";
        lblRekor.TextAlign = ContentAlignment.MiddleRight;

        lblDurum.Location = new Point(20, 100);
        lblDurum.Size = new Size(350, 32);
        lblDurum.Text = "Başlamak için butona tıkla.";
        lblDurum.TextAlign = ContentAlignment.MiddleCenter;

        btnKirmizi.Location = new Point(20, 146);
        btnKirmizi.Size = new Size(169, 112);
        btnKirmizi.Text = "Kırmızı";
        btnKirmizi.BackColor = Color.Firebrick;
        btnKirmizi.ForeColor = Color.White;
        btnKirmizi.FlatStyle = FlatStyle.Flat;
        btnKirmizi.FlatAppearance.BorderSize = 0;
        btnKirmizi.UseVisualStyleBackColor = false;
        btnKirmizi.TabStop = false;
        btnKirmizi.Click += RenkTikla;

        btnYesil.Location = new Point(201, 146);
        btnYesil.Size = new Size(169, 112);
        btnYesil.Text = "Yeşil";
        btnYesil.BackColor = Color.SeaGreen;
        btnYesil.ForeColor = Color.White;
        btnYesil.FlatStyle = FlatStyle.Flat;
        btnYesil.FlatAppearance.BorderSize = 0;
        btnYesil.UseVisualStyleBackColor = false;
        btnYesil.TabStop = false;
        btnYesil.Click += RenkTikla;

        btnMavi.Location = new Point(20, 270);
        btnMavi.Size = new Size(169, 112);
        btnMavi.Text = "Mavi";
        btnMavi.BackColor = Color.RoyalBlue;
        btnMavi.ForeColor = Color.White;
        btnMavi.FlatStyle = FlatStyle.Flat;
        btnMavi.FlatAppearance.BorderSize = 0;
        btnMavi.UseVisualStyleBackColor = false;
        btnMavi.TabStop = false;
        btnMavi.Click += RenkTikla;

        btnSari.Location = new Point(201, 270);
        btnSari.Size = new Size(169, 112);
        btnSari.Text = "Sarı";
        btnSari.BackColor = Color.Goldenrod;
        btnSari.ForeColor = Color.Black;
        btnSari.FlatStyle = FlatStyle.Flat;
        btnSari.FlatAppearance.BorderSize = 0;
        btnSari.UseVisualStyleBackColor = false;
        btnSari.TabStop = false;
        btnSari.Click += RenkTikla;

        btnBaslat.Location = new Point(20, 401);
        btnBaslat.Size = new Size(350, 43);
        btnBaslat.Text = "Başlat";
        btnBaslat.Click += btnBaslat_Click;

        oyunZamani.Tick += oyunZamani_Tick;

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(390, 465);
        BackColor = Color.FromArgb(245, 245, 245);
        Font = new Font("Segoe UI", 11F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Renk Hafızası";
        Controls.Add(lblBaslik);
        Controls.Add(lblSkor);
        Controls.Add(lblRekor);
        Controls.Add(lblDurum);
        Controls.Add(btnKirmizi);
        Controls.Add(btnYesil);
        Controls.Add(btnMavi);
        Controls.Add(btnSari);
        Controls.Add(btnBaslat);
        FormClosing += Form1_FormClosing;
        ResumeLayout(false);
    }
}
