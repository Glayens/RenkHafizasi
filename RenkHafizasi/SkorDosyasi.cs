using System.Collections.Generic;
using System.IO;
using System.Text;

namespace RenkHafizasi;

public static class SkorDosyasi
{
    public static void DisariAktar(string yol, List<SkorKaydi> skorlar)
    {
        // CSV: Excel ve metin düzenleyicileriyle açılabilir.
        using var dosya = new StreamWriter(yol, false, new UTF8Encoding(true));
        dosya.WriteLine("Tarih;Seviye;Tur;Puan");
        foreach (SkorKaydi skor in skorlar)
            dosya.WriteLine($"{skor.Tarih};{skor.Seviye};{skor.Tur};{skor.Puan}");
    }
}
