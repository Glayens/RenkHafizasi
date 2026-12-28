using System;
using System.Windows.Forms;

namespace RenkHafizasi;

public partial class MenuForm : Form
{
    private readonly Kullanici kullanici;

    public MenuForm()
    {
        InitializeComponent();
    }

    public MenuForm(Kullanici kullanici) : this()
    {
        this.kullanici = kullanici;
        lblKullanici.Text = "Hoş geldin, " + kullanici.Ad;
        RekorlariGuncelle();
    }

    private void RekorlariGuncelle()
    {
        lblRekor.Text = "Seviye 1 rekoru: " + Veritabani.RekorGetir(kullanici.Id, 1)
            + "    |    Seviye 2 rekoru: " + Veritabani.RekorGetir(kullanici.Id, 2);
    }

    private void OyunAc(int seviye)
    {
        try
        {
            using var oyun = new Form1(kullanici, seviye);
            oyun.ShowDialog(this);
            RekorlariGuncelle();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Oyun açılamadı: " + ex.Message);
        }
    }

    private void Seviye1_Click(object sender, EventArgs e) => OyunAc(1);
    private void Seviye2_Click(object sender, EventArgs e) => OyunAc(2);

    private void Skorlar_Click(object sender, EventArgs e)
    {
        try
        {
            using var istatistik = new IstatistikForm(kullanici);
            istatistik.ShowDialog(this);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Skorlar açılamadı: " + ex.Message);
        }
    }

    private void Cikis_Click(object sender, EventArgs e) => Close();
}
