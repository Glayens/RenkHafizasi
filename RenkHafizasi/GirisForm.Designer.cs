using System.Drawing;
using System.Windows.Forms;

namespace RenkHafizasi;

partial class GirisForm
{
    private Label lblBaslik;
    private Label lblAd;
    private TextBox txtAd;
    private Label lblParola;
    private TextBox txtParola;
    private Button btnGiris;
    private Button btnKayit;
    private Label lblDurum;

    private void InitializeComponent()
    {
        lblBaslik = new Label();
        lblAd = new Label();
        txtAd = new TextBox();
        lblParola = new Label();
        txtParola = new TextBox();
        btnGiris = new Button();
        btnKayit = new Button();
        lblDurum = new Label();
        SuspendLayout();

        lblBaslik.Location = new Point(20, 19);
        lblBaslik.Size = new Size(350, 40);
        lblBaslik.Text = "Renk Hafızası";
        lblBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblBaslik.TextAlign = ContentAlignment.MiddleCenter;

        lblAd.Location = new Point(28, 77);
        lblAd.Size = new Size(330, 25);
        lblAd.Text = "Kullanıcı adı";

        txtAd.Location = new Point(28, 104);
        txtAd.Size = new Size(334, 30);
        txtAd.TabIndex = 0;
        txtAd.MaxLength = 24;

        lblParola.Location = new Point(28, 145);
        lblParola.Size = new Size(330, 25);
        lblParola.Text = "Parola";

        txtParola.Location = new Point(28, 172);
        txtParola.Size = new Size(334, 30);
        txtParola.TabIndex = 1;
        txtParola.MaxLength = 128;
        txtParola.UseSystemPasswordChar = true;

        btnGiris.Location = new Point(28, 221);
        btnGiris.Size = new Size(334, 42);
        btnGiris.Text = "Giriş yap";
        btnGiris.TabIndex = 2;
        btnGiris.BackColor = Color.RoyalBlue;
        btnGiris.ForeColor = Color.White;
        btnGiris.FlatStyle = FlatStyle.Flat;
        btnGiris.UseVisualStyleBackColor = false;
        btnGiris.Click += btnGiris_Click;

        btnKayit.Location = new Point(28, 274);
        btnKayit.Size = new Size(334, 35);
        btnKayit.Text = "Hesap oluştur";
        btnKayit.TabIndex = 3;
        btnKayit.Click += btnKayit_Click;

        lblDurum.Location = new Point(28, 318);
        lblDurum.Size = new Size(334, 30);
        lblDurum.Text = "";
        lblDurum.TextAlign = ContentAlignment.MiddleCenter;


        ClientSize = new Size(390, 357);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 245, 245);
        Font = new Font("Segoe UI", 11F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Renk Hafızası — Giriş";
        AcceptButton = btnGiris;
        Controls.Add(lblBaslik);
        Controls.Add(lblAd);
        Controls.Add(txtAd);
        Controls.Add(lblParola);
        Controls.Add(txtParola);
        Controls.Add(btnGiris);
        Controls.Add(btnKayit);
        Controls.Add(lblDurum);
        ResumeLayout(false);
    }
}
