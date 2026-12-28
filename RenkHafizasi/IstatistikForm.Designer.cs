using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace RenkHafizasi;

partial class IstatistikForm
{
    private Label lblBaslik;
    private Label lblDurum;
    private Chart grafik;
    private Label lblAciklama;
    private DataGridView tablo;
    private Button btnAktar;

    private void InitializeComponent()
    {
        lblBaslik = new Label();
        lblDurum = new Label();
        grafik = new Chart();
        lblAciklama = new Label();
        tablo = new DataGridView();
        btnAktar = new Button();
        SuspendLayout();

        lblBaslik.Location = new Point(20, 14);
        lblBaslik.Size = new Size(720, 40);
        lblBaslik.Text = "Skor geçmişi";
        lblBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblBaslik.TextAlign = ContentAlignment.MiddleCenter;

        lblDurum.Location = new Point(20, 60);
        lblDurum.Size = new Size(720, 26);
        lblDurum.Text = "";
        lblDurum.TextAlign = ContentAlignment.MiddleCenter;

        grafik.Location = new Point(20, 94);
        grafik.Size = new Size(720, 275);
        ChartArea alan = new ChartArea("Oyunlar");
        alan.AxisX.Interval = 1;
        alan.AxisX.LabelStyle.Angle = -45;
        alan.AxisX.MajorGrid.Enabled = false;
        alan.AxisY.Minimum = 0;
        alan.AxisY.Title = "Puan";
        alan.AxisY.MajorGrid.LineColor = Color.Gainsboro;
        grafik.ChartAreas.Add(alan);
        Series seri = new Series("Puan");
        seri.ChartArea = "Oyunlar";
        seri.ChartType = SeriesChartType.Column;
        seri.IsValueShownAsLabel = true;
        seri.IsXValueIndexed = true;
        grafik.Series.Add(seri);

        lblAciklama.Location = new Point(20, 374);
        lblAciklama.Size = new Size(720, 24);
        lblAciklama.Text = "Yeşil: Seviye 1   |   Mavi: Seviye 2";
        lblAciklama.TextAlign = ContentAlignment.MiddleCenter;

        tablo.Location = new Point(20, 406);
        tablo.Size = new Size(720, 156);
        tablo.ReadOnly = true;
        tablo.AllowUserToAddRows = false;
        tablo.AllowUserToDeleteRows = false;
        tablo.RowHeadersVisible = false;
        tablo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        tablo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        tablo.BackgroundColor = Color.White;

        btnAktar.Location = new Point(20, 575);
        btnAktar.Size = new Size(720, 38);
        btnAktar.Text = "Skorları CSV dosyasına aktar";
        btnAktar.TabIndex = 0;
        btnAktar.BackColor = Color.RoyalBlue;
        btnAktar.ForeColor = Color.White;
        btnAktar.FlatStyle = FlatStyle.Flat;
        btnAktar.UseVisualStyleBackColor = false;
        btnAktar.Click += btnAktar_Click;


        ClientSize = new Size(760, 630);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 245, 245);
        Font = new Font("Segoe UI", 11F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Renk Hafızası — Skor Geçmişi";
        Controls.Add(lblBaslik);
        Controls.Add(lblDurum);
        Controls.Add(grafik);
        Controls.Add(lblAciklama);
        Controls.Add(tablo);
        Controls.Add(btnAktar);
        ResumeLayout(false);
    }
}
