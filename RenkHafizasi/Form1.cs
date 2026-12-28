using System;
using System.Drawing;
using System.Windows.Forms;

namespace RenkHafizasi;

public partial class Form1 : Form
{
    private readonly HafizaOyunu oyun = new HafizaOyunu();
    private readonly Button[] renkButonlari;
    private readonly Color[] normalRenkler =
        { Color.Firebrick, Color.SeaGreen, Color.RoyalBlue, Color.Goldenrod };
    private readonly Color[] parlakRenkler =
        { Color.Tomato, Color.LightGreen, Color.DeepSkyBlue, Color.Yellow };
    private readonly Kullanici kullanici;
    private bool kayitBekliyor;
    private int gosterilenIndex;
    private bool renkYaniyor, oyuncuSirasi;

    public Form1()
    {
        InitializeComponent();
        renkButonlari = new[] { btnKirmizi, btnYesil, btnMavi, btnSari };

        for (int i = 0; i < renkButonlari.Length; i++)
        {
            renkButonlari[i].Tag = i;
            renkButonlari[i].BackColor = normalRenkler[i];
        }
    }

    public Form1(Kullanici kullanici, int seviye) : this()
    {
        this.kullanici = kullanici;
        oyun = new HafizaOyunu(seviye, Veritabani.RekorGetir(kullanici.Id, seviye));
        Text = "Renk Hafızası — Seviye " + seviye;
        lblBaslik.Text = "Renk Hafızası • S" + seviye;
        lblDurum.Text = kullanici.Ad + " | Seviye " + seviye + " | Başlat";
        SkorGuncelle();
    }

    private bool SkoruKaydet()
    {
        if (!kayitBekliyor || kullanici == null) return true;
        try
        {
            Veritabani.SkorKaydet(kullanici.Id, oyun.Seviye, oyun.Skor, oyun.Puan);
            kayitBekliyor = false;
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Skor kaydedilemedi: " + ex.Message);
            return false;
        }
    }

    private void Form1_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (!SkoruKaydet()) e.Cancel = true;
        else oyunZamani.Stop();
    }

    private void btnBaslat_Click(object sender, EventArgs e)
    {
        if (!SkoruKaydet()) return;
        oyunZamani.Stop();
        oyun.Baslat();
        kayitBekliyor = true;
        SkorGuncelle();
        btnBaslat.Text = "Yeniden başlat";
        SirayiGoster();
    }

    private void SirayiGoster()
    {
        oyuncuSirasi = false;
        gosterilenIndex = 0;
        renkYaniyor = false;
        for (int i = 0; i < 4; i++)
            RengiAyarla(i, false);

        lblDurum.Text = "Tur " + (oyun.Skor + 1) + " • " + oyun.Renkler.Count + " renk • Sırayı izle";
        oyunZamani.Interval = 650;
        oyunZamani.Start();
    }

    private void oyunZamani_Tick(object sender, EventArgs e)
    {
        if (renkYaniyor)
        {
            RengiAyarla(oyun.Renkler[gosterilenIndex], false);
            gosterilenIndex++;
            renkYaniyor = false;
            oyunZamani.Interval = oyun.AraSuresi;
        }
        else if (gosterilenIndex < oyun.Renkler.Count)
        {
            RengiAyarla(oyun.Renkler[gosterilenIndex], true);
            renkYaniyor = true;
            // İlerledikçe renkler biraz daha hızlı gösterilir.
            oyunZamani.Interval = oyun.GosterimSuresi;
        }
        else
        {
            oyunZamani.Stop();
            oyuncuSirasi = true;
            lblDurum.Text = "Şimdi sıra sende!";
        }
    }

    private void RenkTikla(object sender, EventArgs e)
    {
        if (!oyuncuSirasi) return;

        int renk = (int)((Button)sender).Tag;
        TahminSonucu sonuc = oyun.TahminEt(renk);

        if (sonuc == TahminSonucu.Yanlis)
        {
            oyuncuSirasi = false;
            lblDurum.Text = SkoruKaydet() ? "Oyun bitti! Puan kaydedildi." : "Skor kaydedilemedi.";
        }
        else if (sonuc == TahminSonucu.TurTamam)
        {
            SkorGuncelle();
            oyun.YeniTur();
            SirayiGoster();
        }
    }

    private void SkorGuncelle()
    {
        lblSkor.Text = "Puan: " + oyun.Puan;
        lblRekor.Text = "Rekor: " + oyun.Rekor;
    }

    private void RengiAyarla(int renk, bool parlak)
    {
        Button buton = renkButonlari[renk];
        buton.BackColor = parlak ? parlakRenkler[renk] : normalRenkler[renk];
        buton.FlatAppearance.BorderSize = parlak ? 4 : 0;
        buton.FlatAppearance.BorderColor = Color.White;
        buton.ForeColor = parlak || renk == 3 ? Color.Black : Color.White;
    }
}
