using System;
using System.Windows.Forms;

namespace RenkHafizasi;

public partial class KayitForm : Form
{
    public string KayitliAd { get; private set; }

    public KayitForm()
    {
        InitializeComponent();
    }

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        string ad = txtAd.Text.Trim();
        string parola = txtParola.Text;
        if (ad.Length < 3 || ad.Length > 24)
        {
            lblDurum.Text = "Kullanıcı adı 3–24 karakter olmalı.";
            return;
        }
        if (parola.Length < 6 || parola.Length > 128)
        {
            lblDurum.Text = "Parola 6–128 karakter olmalı.";
            return;
        }
        if (parola != txtTekrar.Text)
        {
            lblDurum.Text = "Parolalar eşleşmiyor.";
            return;
        }

        try
        {
            if (!Veritabani.KayitOl(ad, parola))
            {
                lblDurum.Text = "Bu kullanıcı adı zaten kayıtlı.";
                return;
            }
            KayitliAd = ad;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Kayıt işlemi başarısız: " + ex.Message);
        }
    }
}
