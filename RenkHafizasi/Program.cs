using System;
using System.Windows.Forms;

namespace RenkHafizasi;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        try
        {
            Veritabani.Baslat();
            Application.Run(new GirisForm());
        }
        catch (Exception ex)
        {
            MessageBox.Show("Uygulama başlatılamadı: " + ex.Message);
        }
    }
}
