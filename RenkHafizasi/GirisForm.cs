using System;
using System.Windows.Forms;

namespace RenkHafizasi;

public partial class GirisForm : Form
{
    public GirisForm()
    {
        InitializeComponent();
    }

    private void btnGiris_Click(object sender, EventArgs e)
    {
        try
        {
            Kullanici kullanici = Veritabani.GirisYap(txtAd.Text, txtParola.Text);
            if (kullanici == null)
            {
                lblDurum.Text = "Kullanıcı adı veya parola yanlış.";
                return;
            }

            // Giriş yapan kullanıcı nesnesi ana menüye gönderilir.
            txtParola.Clear();
            lblDurum.Text = "";
            Hide();
            try
            {
                using var menu = new MenuForm(kullanici);
                menu.ShowDialog();
            }
            finally
            {
                Show();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Giriş işlemi başarısız: " + ex.Message);
        }
    }

    private void btnKayit_Click(object sender, EventArgs e)
    {
        using var kayit = new KayitForm();
        if (kayit.ShowDialog(this) == DialogResult.OK)
        {
            // Kayıt formundan yeni kullanıcı adı alınır.
            txtAd.Text = kayit.KayitliAd;
            txtParola.Clear();
            txtParola.Focus();
            lblDurum.Text = "Kayıt tamamlandı. Şimdi giriş yap.";
        }
    }
}
