using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace RenkHafizasi;

public partial class IstatistikForm : Form
{
    private List<SkorKaydi> skorlar = new List<SkorKaydi>();

    public IstatistikForm()
    {
        InitializeComponent();
    }

    public IstatistikForm(Kullanici kullanici) : this()
    {
        lblBaslik.Text = kullanici.Ad + " • Skor geçmişi";
        skorlar = Veritabani.SkorlariGetir(kullanici.Id);
        lblDurum.Text = skorlar.Count == 0
            ? "Henüz skor yok. Bir oyun oynadığında burada görünecek."
            : "Toplam oyun: " + skorlar.Count + "  |  Grafik: son 20 oyun";
        tablo.DataSource = skorlar;
        GrafigiDoldur();
        btnAktar.Enabled = skorlar.Count > 0;
    }

    private void GrafigiDoldur()
    {
        Series seri = grafik.Series["Puan"];
        // Her sütun kayıtlı bir oyunun puanını gösterir.
        int baslangic = Math.Max(0, skorlar.Count - 20);
        for (int i = baslangic; i < skorlar.Count; i++)
        {
            SkorKaydi skor = skorlar[i];
            int nokta = seri.Points.AddXY((i + 1) + ". S" + skor.Seviye, skor.Puan);
            seri.Points[nokta].Color = skor.Seviye == 1 ? Color.SeaGreen : Color.RoyalBlue;
            seri.Points[nokta].ToolTip = $"Seviye {skor.Seviye}: {skor.Puan} puan";
        }
    }

    private void btnAktar_Click(object sender, EventArgs e)
    {
        using var secim = new SaveFileDialog();
        secim.Filter = "CSV dosyası (*.csv)|*.csv";
        secim.FileName = "skor_gecmisi.csv";
        if (secim.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            SkorDosyasi.DisariAktar(secim.FileName, skorlar);
            MessageBox.Show("Skorlar dosyaya kaydedildi.");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Dosya yazılamadı: " + ex.Message);
        }
    }
}
