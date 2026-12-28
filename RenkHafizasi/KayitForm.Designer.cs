using System.Drawing;
using System.Windows.Forms;

namespace RenkHafizasi;

partial class KayitForm
{
    private Label lblBaslik;
    private Label lblAd;
    private TextBox txtAd;
    private Label lblParola;
    private TextBox txtParola;
    private Label lblTekrar;
    private TextBox txtTekrar;
    private Button btnKaydet;
    private Button btnVazgec;
    private Label lblDurum;

    private void InitializeComponent()
    {
        lblBaslik = new Label();
        lblAd = new Label();
        txtAd = new TextBox();
        lblParola = new Label();
        txtParola = new TextBox();
        lblTekrar = new Label();
        txtTekrar = new TextBox();
        btnKaydet = new Button();
        btnVazgec = new Button();
        lblDurum = new Label();
        SuspendLayout();

        lblBaslik.Location = new Point(20, 15);
        lblBaslik.Size = new Size(350, 40);
        lblBaslik.Text = "Yeni hesap";
        lblBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblBaslik.TextAlign = ContentAlignment.MiddleCenter;

        lblAd.Location = new Point(28, 67);
        lblAd.Size = new Size(334, 25);
        lblAd.Text = "Kullanıcı adı (en az 3 karakter)";

        txtAd.Location = new Point(28, 94);
        txtAd.Size = new Size(334, 30);
        txtAd.TabIndex = 0;
        txtAd.MaxLength = 24;

        lblParola.Location = new Point(28, 137);
        lblParola.Size = new Size(334, 25);
        lblParola.Text = "Parola (en az 6 karakter)";

        txtParola.Location = new Point(28, 164);
        txtParola.Size = new Size(334, 30);
        txtParola.TabIndex = 1;
        txtParola.MaxLength = 128;
        txtParola.UseSystemPasswordChar = true;

        lblTekrar.Location = new Point(28, 207);
        lblTekrar.Size = new Size(334, 25);
        lblTekrar.Text = "Parolayı tekrar yaz";

        txtTekrar.Location = new Point(28, 234);
        txtTekrar.Size = new Size(334, 30);
        txtTekrar.TabIndex = 2;
        txtTekrar.MaxLength = 128;
        txtTekrar.UseSystemPasswordChar = true;

        btnKaydet.Location = new Point(28, 280);
        btnKaydet.Size = new Size(334, 42);
        btnKaydet.Text = "Kaydol";
        btnKaydet.TabIndex = 3;
        btnKaydet.BackColor = Color.RoyalBlue;
        btnKaydet.ForeColor = Color.White;
        btnKaydet.FlatStyle = FlatStyle.Flat;
        btnKaydet.UseVisualStyleBackColor = false;
        btnKaydet.Click += btnKaydet_Click;

        btnVazgec.Location = new Point(28, 333);
        btnVazgec.Size = new Size(334, 34);
        btnVazgec.Text = "Vazgeç";
        btnVazgec.TabIndex = 4;
        btnVazgec.DialogResult = DialogResult.Cancel;

        lblDurum.Location = new Point(28, 371);
        lblDurum.Size = new Size(334, 29);
        lblDurum.Text = "";
        lblDurum.TextAlign = ContentAlignment.MiddleCenter;


        ClientSize = new Size(390, 405);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 245, 245);
        Font = new Font("Segoe UI", 11F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Renk Hafızası — Kayıt";
        AcceptButton = btnKaydet;
        CancelButton = btnVazgec;
        Controls.Add(lblBaslik);
        Controls.Add(lblAd);
        Controls.Add(txtAd);
        Controls.Add(lblParola);
        Controls.Add(txtParola);
        Controls.Add(lblTekrar);
        Controls.Add(txtTekrar);
        Controls.Add(btnKaydet);
        Controls.Add(btnVazgec);
        Controls.Add(lblDurum);
        ResumeLayout(false);
    }
}
